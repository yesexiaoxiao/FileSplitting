using System.Security.Cryptography;

namespace FileSplitting.Core;

public static class FileSplitter
{
    private const int BufferSize = 1 << 20; // 1 MB

    /// <summary>
    /// 按 partSize（字节）把文件切分成多个分片。
    /// 每个分片文件头部嵌入完整元数据（文件ID、原文件名、序号、总分片数、哈希等），不生成额外清单文件。
    /// </summary>
    public static IReadOnlyList<PartMetadata> Split(
        string sourcePath,
        long partSize,
        string outputDir,
        bool computeHash,
        IProgress<ProgressInfo>? progress,
        CancellationToken ct)
    {
        if (!File.Exists(sourcePath))
            throw new FileNotFoundException("源文件不存在。", sourcePath);
        if (partSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(partSize), "分割大小必须大于 0。");

        var source = new FileInfo(sourcePath);
        long size = source.Length;
        long total = size / partSize;
        if (size % partSize != 0) total++;
        if (total == 0) total = 1; // 空文件也生成 1 个分片
        if (total > int.MaxValue)
            throw new InvalidOperationException("分片数量超出支持范围，请增大分割大小。");

        Directory.CreateDirectory(outputDir);
        string originalName = source.Name;

        byte[] originalHash = new byte[32];
        if (computeHash)
        {
            progress?.Report(new ProgressInfo(0, size, 1, (int)total, "正在计算原文件 SHA-256…"));
            originalHash = Convert.FromHexString(ComputeSha256(sourcePath, ct));
        }

        Guid fileId = Guid.NewGuid();
        var metas = new List<PartMetadata>((int)total);
        long processed = 0;
        var buffer = new byte[BufferSize];

        using (var src = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, FileOptions.SequentialScan))
        {
            for (int i = 1; i <= (int)total; i++)
            {
                ct.ThrowIfCancellationRequested();
                long currentPartSize = i == (int)total
                    ? size - partSize * ((int)total - 1)
                    : partSize;
                string partFileName = PartName.MakePartFileName(originalName, i, (int)total);
                string partPath = Path.Combine(outputDir, partFileName);

                var meta = new PartMetadata
                {
                    FileId = fileId,
                    OriginalFileName = originalName,
                    OriginalSize = size,
                    PartSize = partSize,
                    TotalParts = (int)total,
                    PartIndex = i,
                    OriginalFileSha256 = originalHash,
                    PayloadSha256 = new byte[32],
                };
                long headerSize = PartHeader.PayloadOffset(meta);

                byte[] partHash;
                using (var dst = new FileStream(partPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None, BufferSize))
                using (var hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
                {
                    // 先占位写入头部（载荷哈希稍后回填）
                    PartHeader.Write(dst, meta, new byte[32]);
                    dst.Position = headerSize;

                    long remaining = currentPartSize;
                    while (remaining > 0)
                    {
                        ct.ThrowIfCancellationRequested();
                        int toRead = (int)Math.Min(buffer.Length, remaining);
                        int read = src.Read(buffer, 0, toRead);
                        if (read <= 0)
                            throw new IOException("源文件读取长度异常，文件可能在分割过程中被修改。");
                        dst.Write(buffer, 0, read);
                        hasher.AppendData(buffer, 0, read);
                        remaining -= read;
                        processed += read;
                    }
                    dst.Flush(flushToDisk: false);
                    partHash = hasher.GetHashAndReset();

                    // 回填最终头部（含载荷哈希与头部校验）
                    PartHeader.Write(dst, meta, partHash);
                    dst.Flush(flushToDisk: false);
                }

                var finalMeta = new PartMetadata
                {
                    FileId = meta.FileId,
                    OriginalFileName = meta.OriginalFileName,
                    OriginalSize = meta.OriginalSize,
                    PartSize = meta.PartSize,
                    TotalParts = meta.TotalParts,
                    PartIndex = meta.PartIndex,
                    OriginalFileSha256 = meta.OriginalFileSha256,
                    PayloadSha256 = partHash,
                };
                metas.Add(finalMeta);

                progress?.Report(new ProgressInfo(processed, size, i, (int)total,
                    $"已写入第 {i}/{(int)total} 个分片"));
            }
        }

        return metas;
    }

    public static string ComputeSha256(string path, CancellationToken ct)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 20, FileOptions.SequentialScan);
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
