namespace FileSplitting.Core;

/// <summary>分片文件命名约定：原文件名.part0001of0023（仅用于生成友好文件名，校验不依赖文件名）。</summary>
public static class PartName
{
    public static string MakePartFileName(string originalFileName, int index, int total)
        => $"{originalFileName}.part{index.ToString("D4")}of{total.ToString("D4")}";
}
