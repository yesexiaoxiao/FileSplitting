using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace FileSplitting.Core;

/// <summary>嵌入在每个分片文件头部的元数据（重命名文件不影响校验）。</summary>
public sealed class PartMetadata
{
    public Guid FileId { get; init; }
    public string OriginalFileName { get; init; } = "";
    public long OriginalSize { get; init; }
    public long PartSize { get; init; }
    public int TotalParts { get; init; }
    public int PartIndex { get; init; }
    /// <summary>原文件整体 SHA-256（32 字节）；未生成时为全 0。</summary>
    public byte[] OriginalFileSha256 { get; init; } = new byte[32];
    /// <summary>本分片数据载荷的 SHA-256（32 字节）。</summary>
    public byte[] PayloadSha256 { get; init; } = new byte[32];

    public bool HasOriginalHash => OriginalFileSha256.Any(b => b != 0);
}

public sealed record ProgressInfo(
    long ProcessedBytes,
    long TotalBytes,
    int CurrentItem,
    int TotalItems,
    string? Message);

/// <summary>分片头部二进制读写。</summary>
public static class PartHeader
{
    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("FSPLIT01");
    private const int Version = 1;
    private const int FixedSize = 88;      // Magic..NameLength
    private const int HashSize = 32;
    private const int MaxNameBytes = 4096;
    private const int MinHeaderSize = FixedSize + HashSize * 2;

    public static long PayloadOffset(PartMetadata meta)
        => FixedSize + Encoding.UTF8.GetByteCount(meta.OriginalFileName) + HashSize * 2;

    public static long ExpectedPayloadSize(PartMetadata meta)
        => meta.PartIndex == meta.TotalParts
            ? meta.OriginalSize - meta.PartSize * (meta.TotalParts - 1)
            : meta.PartSize;

    private static byte[] BuildHeader(PartMetadata meta, byte[] payloadHash)
    {
        byte[] nameBytes = Encoding.UTF8.GetBytes(meta.OriginalFileName);
        var buf = new byte[FixedSize + nameBytes.Length + HashSize * 2];
        int pos = 0;

        Magic.CopyTo(buf, pos); pos += Magic.Length;
        BinaryPrimitives.WriteInt32LittleEndian(buf.AsSpan(pos), Version); pos += 4;
        meta.FileId.TryWriteBytes(buf.AsSpan(pos, 16)); pos += 16;
        BinaryPrimitives.WriteInt64LittleEndian(buf.AsSpan(pos), meta.OriginalSize); pos += 8;
        BinaryPrimitives.WriteInt64LittleEndian(buf.AsSpan(pos), meta.PartSize); pos += 8;
        BinaryPrimitives.WriteInt32LittleEndian(buf.AsSpan(pos), meta.TotalParts); pos += 4;
        BinaryPrimitives.WriteInt32LittleEndian(buf.AsSpan(pos), meta.PartIndex); pos += 4;
        meta.OriginalFileSha256.AsSpan(0, 32).CopyTo(buf.AsSpan(pos)); pos += 32;
        BinaryPrimitives.WriteInt32LittleEndian(buf.AsSpan(pos), nameBytes.Length); pos += 4;
        nameBytes.CopyTo(buf, pos); pos += nameBytes.Length;
        payloadHash.AsSpan(0, 32).CopyTo(buf.AsSpan(pos)); pos += 32;

        // 头部自身校验：对前面所有字节求 SHA-256
        SHA256.HashData(buf.AsSpan(0, pos), buf.AsSpan(pos, HashSize));
        return buf;
    }

    public static void Write(Stream stream, PartMetadata meta, byte[] payloadHash)
    {
        var header = BuildHeader(meta, payloadHash);
        stream.Position = 0;
        stream.Write(header, 0, header.Length);
    }

    /// <summary>尝试从文件头部读取并校验元数据；失败返回 null 并给出原因。</summary>
    public static PartMetadata? TryRead(string path, out string error)
    {
        error = "";
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (fs.Length < MinHeaderSize)
            {
                error = "文件过小，不是有效的分片文件。";
                return null;
            }

            var fixedBuf = new byte[FixedSize];
            if (!ReadExactly(fs, fixedBuf))
            {
                error = "无法读取文件头。";
                return null;
            }
            if (!fixedBuf.AsSpan(0, Magic.Length).SequenceEqual(Magic))
            {
                error = "文件头标识不匹配，不是本工具生成的分片文件。";
                return null;
            }

            int pos = Magic.Length;
            int version = BinaryPrimitives.ReadInt32LittleEndian(fixedBuf.AsSpan(pos)); pos += 4;
            if (version != Version)
            {
                error = $"不支持的分片版本：{version}。";
                return null;
            }
            var fileId = new Guid(fixedBuf.AsSpan(pos, 16)); pos += 16;
            long originalSize = BinaryPrimitives.ReadInt64LittleEndian(fixedBuf.AsSpan(pos)); pos += 8;
            long partSize = BinaryPrimitives.ReadInt64LittleEndian(fixedBuf.AsSpan(pos)); pos += 8;
            int totalParts = BinaryPrimitives.ReadInt32LittleEndian(fixedBuf.AsSpan(pos)); pos += 4;
            int partIndex = BinaryPrimitives.ReadInt32LittleEndian(fixedBuf.AsSpan(pos)); pos += 4;
            byte[] originalHash = fixedBuf.AsSpan(pos, 32).ToArray(); pos += 32;
            int nameLen = BinaryPrimitives.ReadInt32LittleEndian(fixedBuf.AsSpan(pos)); pos += 4;

            if (nameLen < 0 || nameLen > MaxNameBytes)
            {
                error = "文件头中的文件名长度非法。";
                return null;
            }
            if (partSize <= 0 || originalSize < 0 || totalParts < 1 || partIndex < 1 || partIndex > totalParts)
            {
                error = "文件头元数据取值非法。";
                return null;
            }
            long headerSize = FixedSize + nameLen + HashSize * 2;
            if (fs.Length < headerSize)
            {
                error = "文件头不完整。";
                return null;
            }

            var rest = new byte[nameLen + HashSize * 2];
            if (!ReadExactly(fs, rest))
            {
                error = "无法读取文件头剩余部分。";
                return null;
            }

            var full = new byte[FixedSize + rest.Length];
            fixedBuf.CopyTo(full, 0);
            rest.CopyTo(full, FixedSize);

            // 校验头部哈希
            byte[] expectedHeaderHash = SHA256.HashData(full.AsSpan(0, full.Length - HashSize));
            if (!full.AsSpan(full.Length - HashSize, HashSize).SequenceEqual(expectedHeaderHash))
            {
                error = "文件头校验失败，文件可能已损坏。";
                return null;
            }

            string originalName = Encoding.UTF8.GetString(rest, 0, nameLen);
            if (string.IsNullOrWhiteSpace(originalName))
            {
                error = "文件头中的原文件名为空。";
                return null;
            }
            byte[] payloadHash = rest.AsSpan(nameLen, HashSize).ToArray();

            return new PartMetadata
            {
                FileId = fileId,
                OriginalFileName = originalName,
                OriginalSize = originalSize,
                PartSize = partSize,
                TotalParts = totalParts,
                PartIndex = partIndex,
                OriginalFileSha256 = originalHash,
                PayloadSha256 = payloadHash,
            };
        }
        catch (Exception ex)
        {
            error = "读取文件失败：" + ex.Message;
            return null;
        }
    }

    private static bool ReadExactly(Stream s, byte[] buffer)
    {
        int offset = 0;
        while (offset < buffer.Length)
        {
            int read = s.Read(buffer, offset, buffer.Length - offset);
            if (read <= 0) return false;
            offset += read;
        }
        return true;
    }
}
