using System.Security.Cryptography;

namespace FileSplitting.Core;

public sealed class PartCandidate
{
    public required string Path { get; init; }
    public required PartMetadata Meta { get; init; }
    public long PayloadLength { get; init; }
}

public sealed class MergeGroup
{
    public required Guid FileId { get; init; }
    public required string OriginalFileName { get; init; }
    public required long OriginalSize { get; init; }
    public required int TotalParts { get; init; }
    public required bool HasOriginalHash { get; init; }
    public required List<PartCandidate> SelectedParts { get; init; }
    /// <summary>阻止合并的错误（重复/总数不一致/大小不符/头部损坏等）。</summary>
    public List<string> BlockingErrors { get; } = new();
    public List<int> MissingIndices { get; } = new();
    public string OutputFileName => OriginalFileName;
}

public sealed record MergeResult(string OutputPath, bool Success, string Message);

public static class FileMerger
{
    private const int BufferSize = 1 << 20; // 1 MB

    /// <summary>
    /// 解析所选文件头部，按内部 FileId 分组并做完整性校验。
    /// 不依赖文件名（重命名不影响校验），不修改/删除任何文件。
    /// </summary>
    public static List<MergeGroup> Analyze(IEnumerable<string> filePaths, ISet<string> unrecognized)
    {
        var candidates = new List<PartCandidate>();

        foreach (var path in filePaths)
        {
            if (!File.Exists(path))
            {
                unrecognized.Add(path + "（文件不存在）");
                continue;
            }
            var meta = PartHeader.TryRead(path, out var error);
            if (meta == null)
            {
                unrecognized.Add($"{Path.GetFileName(path)}：{error}");
                continue;
            }
            long payloadLen = new FileInfo(path).Length - PartHeader.PayloadOffset(meta);
            candidates.Add(new PartCandidate { Path = path, Meta = meta, PayloadLength = payloadLen });
        }

        var groups = new List<MergeGroup>();
        foreach (var g in candidates.GroupBy(c => c.Meta.FileId))
        {
            var parts = g.OrderBy(c => c.Meta.PartIndex).ToList();
            var first = parts[0].Meta;
            var totals = parts.Select(p => p.Meta.TotalParts).Distinct().ToList();

            var group = new MergeGroup
            {
                FileId = g.Key,
                OriginalFileName = first.OriginalFileName,
                OriginalSize = first.OriginalSize,
                TotalParts = first.TotalParts,
                HasOriginalHash = first.HasOriginalHash,
                SelectedParts = parts,
            };

            if (totals.Count > 1)
                group.BlockingErrors.Add($"同一文件的分片头部记录的总分片数不一致（{string.Join("/", totals)}），可能存在损坏分片。");

            if (parts.Select(p => p.Meta.OriginalSize).Distinct().Count() > 1 ||
                parts.Select(p => p.Meta.PartSize).Distinct().Count() > 1)
                group.BlockingErrors.Add("同一文件的分片头部记录的原文件大小/分片大小不一致，可能存在损坏分片。");

            var dup = parts.GroupBy(p => p.Meta.PartIndex).Where(x => x.Count() > 1).ToList();
            if (dup.Count > 0)
                group.BlockingErrors.Add($"分片序号重复：{string.Join("、", dup.Select(x => x.Key))}（存在多个同序号分片）。");

            var missing = Enumerable.Range(1, first.TotalParts)
                .Except(parts.Select(p => p.Meta.PartIndex)).ToList();
            group.MissingIndices.AddRange(missing);

            // 按元数据校验每个分片的数据长度
            foreach (var p in parts)
            {
                long expected = PartHeader.ExpectedPayloadSize(p.Meta);
                if (p.PayloadLength != expected)
                {
                    group.BlockingErrors.Add(
                        $"第 {p.Meta.PartIndex} 个分片（{Path.GetFileName(p.Path)}）数据长度不符：实际 {p.PayloadLength} 字节，应为 {expected} 字节，文件可能被截断或损坏。");
                }
            }

            groups.Add(group);
        }

        return groups;
    }

    /// <summary>合并一个组。哈希校验失败或取消时删除输出文件，不产出损坏结果。</summary>
    public static MergeResult Merge(
        MergeGroup group,
        string outputPath,
        bool verifyHash,
        IProgress<ProgressInfo>? progress,
        CancellationToken ct)
    {
        if (group.BlockingErrors.Count > 0 || group.MissingIndices.Count > 0)
            throw new InvalidOperationException("分片不完整，已拒绝合并。");

        var byIndex = group.SelectedParts.ToDictionary(p => p.Meta.PartIndex);
        long totalBytes = group.OriginalSize;

        long processed = 0;
        var buffer = new byte[BufferSize];

        string? outDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outDir)) Directory.CreateDirectory(outDir);

        bool anyOriginalHash = group.HasOriginalHash;
        byte[] expectedOriginalHash = group.SelectedParts[0].Meta.OriginalFileSha256;

        try
        {
            using var output = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize);
            for (int i = 1; i <= group.TotalParts; i++)
            {
                ct.ThrowIfCancellationRequested();
                var part = byIndex[i];
                var meta = part.Meta;
                string partName = Path.GetFileName(part.Path);
                long payloadOffset = PartHeader.PayloadOffset(meta);

                if (verifyHash)
                {
                    progress?.Report(new ProgressInfo(processed, totalBytes, i, group.TotalParts,
                        $"正在校验第 {i}/{group.TotalParts} 个分片哈希…"));
                    string actual = ComputePayloadSha256(part.Path, payloadOffset, ct);
                    if (!actual.Equals(Convert.ToHexString(meta.PayloadSha256), StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException($"分片哈希校验失败：{partName}（数据可能已损坏）。\n合并已中止。");
                }

                progress?.Report(new ProgressInfo(processed, totalBytes, i, group.TotalParts,
                    $"正在写入第 {i}/{group.TotalParts} 个分片：{partName}"));

                using var src = new FileStream(part.Path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, FileOptions.SequentialScan);
                src.Position = payloadOffset;
                long remaining = part.PayloadLength;
                while (remaining > 0)
                {
                    ct.ThrowIfCancellationRequested();
                    int read = src.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining));
                    if (read <= 0)
                        throw new IOException($"分片 {partName} 读取不完整，文件可能已被修改。");
                    output.Write(buffer, 0, read);
                    remaining -= read;
                    processed += read;
                    progress?.Report(new ProgressInfo(processed, totalBytes, i, group.TotalParts, null));
                }
            }
            output.Flush(flushToDisk: true);
        }
        catch
        {
            try { File.Delete(outputPath); } catch { /* 保留原异常 */ }
            throw;
        }

        string hashNote = "";
        if (verifyHash && anyOriginalHash)
        {
            progress?.Report(new ProgressInfo(totalBytes, totalBytes, group.TotalParts, group.TotalParts,
                "正在校验合并后文件的整体哈希…"));
            string actual = FileSplitter.ComputeSha256(outputPath, ct);
            if (!actual.Equals(Convert.ToHexString(expectedOriginalHash), StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(outputPath);
                throw new InvalidOperationException("合并后文件整体哈希校验失败，与原文件不一致。已删除输出文件。");
            }
            hashNote = "，整体 SHA-256 校验通过";
        }

        return new MergeResult(outputPath, true, $"合并完成{hashNote}。");
    }

    private static string ComputePayloadSha256(string path, long offset, CancellationToken ct)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, FileOptions.SequentialScan);
        stream.Position = offset;
        using var hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[BufferSize];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            ct.ThrowIfCancellationRequested();
            hasher.AppendData(buffer, 0, read);
        }
        return Convert.ToHexString(hasher.GetHashAndReset());
    }
}
