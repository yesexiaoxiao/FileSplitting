using FileSplitting.Core;

namespace FileSplitting;

public partial class MainForm : Form
{
    private readonly List<string> _selectedPartFiles = new();
    private string? _lastAutoSplitOutDir;
    private CancellationTokenSource? _splitCts;
    private CancellationTokenSource? _mergeCts;
    private static readonly string[] SizeUnits = ["字节 (B)", "KB", "MB", "GB"];

    public MainForm()
    {
        InitializeComponent();
        _cmbUnit.Items.AddRange(SizeUnits);
        _cmbUnit.SelectedIndex = 2; // 默认 MB
        UpdateSplitEstimate();
    }

    // ============ 分割 ============

    private void PartSizeInput_Changed(object? sender, EventArgs e) => UpdateSplitEstimate();

    private void BtnCancelSplit_Click(object? sender, EventArgs e) => _splitCts?.Cancel();

    private bool TryGetPartSizeBytes(long? fileSize, out long bytes, out string warning)
    {
        bytes = 0;
        warning = "";
        if (!double.TryParse(_txtPartSize.Text.Trim(), out var value) || value <= 0)
        {
            warning = "请输入有效的分割大小（正数）。";
            return false;
        }
        double unitBytes = Math.Pow(1024, _cmbUnit.SelectedIndex);
        bytes = (long)Math.Round(value * unitBytes, MidpointRounding.AwayFromZero);
        if (bytes < 1)
        {
            warning = "分割大小至少为 1 字节。";
            return false;
        }
        if (fileSize.HasValue && fileSize.Value > 0 && bytes > fileSize.Value)
            warning = $"分割大小 ({FormatBytes(bytes)}) 大于文件大小 ({FormatBytes(fileSize.Value)})，将只生成 1 个分片。";
        return true;
    }

    private void UpdateSplitEstimate()
    {
        if (!File.Exists(_txtSourceFile.Text.Trim()))
        {
            _lblSplitEstimate.Text = "";
            return;
        }
        long size = new FileInfo(_txtSourceFile.Text.Trim()).Length;
        if (TryGetPartSizeBytes(size, out var bytes, out var warning) && bytes > 0)
        {
            long total = size / bytes;
            if (size % bytes != 0) total++;
            if (total == 0) total = 1;
            if (warning.Length > 0)
            {
                _lblSplitEstimate.Text = warning;
                _lblSplitEstimate.ForeColor = Color.DarkOrange;
            }
            else
            {
                _lblSplitEstimate.Text = $"共 {FormatBytes(size)} → {total} 个分片";
                _lblSplitEstimate.ForeColor = SystemColors.GrayText;
            }
        }
        else
        {
            _lblSplitEstimate.Text = "";
        }
    }

    private void BtnBrowseSource_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Title = "选择要分割的文件", Filter = "所有文件 (*.*)|*.*" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _txtSourceFile.Text = dlg.FileName;
        string defaultOutDir = GetDefaultSplitOutDir(dlg.FileName);
        if (string.IsNullOrWhiteSpace(_txtSplitOutDir.Text) ||
            string.Equals(_txtSplitOutDir.Text.Trim(), _lastAutoSplitOutDir, StringComparison.OrdinalIgnoreCase))
        {
            _txtSplitOutDir.Text = defaultOutDir;
            _lastAutoSplitOutDir = defaultOutDir;
        }
        UpdateSplitEstimate();
    }

    private void BtnBrowseSplitOut_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog { Description = "选择分片输出目录" };
        if (Directory.Exists(_txtSplitOutDir.Text)) dlg.SelectedPath = _txtSplitOutDir.Text;
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            _txtSplitOutDir.Text = dlg.SelectedPath;
            _lastAutoSplitOutDir = null;
        }
    }

    private async void BtnSplit_Click(object? sender, EventArgs e)
    {
        string source = _txtSourceFile.Text.Trim();
        if (!File.Exists(source))
        {
            MessageBox.Show(this, "请先选择要分割的文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        long size = new FileInfo(source).Length;
        if (!TryGetPartSizeBytes(size, out var partSize, out _))
        {
            MessageBox.Show(this, "请输入有效的分割大小。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        long total = Math.Max(1, size / partSize + (size % partSize == 0 ? 0 : 1));
        if (total > 1_000_000)
        {
            var go = MessageBox.Show(this, $"将生成 {total:N0} 个分片，数量非常多，确定继续吗？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (go != DialogResult.Yes) return;
        }

        string outDir = _txtSplitOutDir.Text.Trim();
        if (string.IsNullOrEmpty(outDir))
        {
            outDir = GetDefaultSplitOutDir(source);
            _lastAutoSplitOutDir = outDir;
        }

        bool computeHash = _chkSplitHash.Checked;
        SetSplitBusy(true);
        _splitCts = new CancellationTokenSource();
        var progress = new Progress<ProgressInfo>(UpdateSplitProgress);
        try
        {
            var parts = await Task.Run(() =>
                FileSplitter.Split(source, partSize, outDir, computeHash, progress, _splitCts.Token));
            _lblSplitStatus.Text = $"分割完成：共 {parts.Count} 个分片，输出目录：{outDir}";
            MessageBox.Show(this,
                $"分割完成！\n\n共 {parts.Count} 个分片（分片头部已内嵌原文件名、序号、总分片数等校验信息）\n输出目录：{outDir}",
                "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (OperationCanceledException)
        {
            _lblSplitStatus.Text = "分割已取消。";
        }
        catch (Exception ex)
        {
            _lblSplitStatus.Text = "分割失败：" + ex.Message;
            MessageBox.Show(this, "分割失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _splitCts.Dispose();
            _splitCts = null;
            SetSplitBusy(false);
        }
    }

    private void UpdateSplitProgress(ProgressInfo p)
    {
        int percent = p.TotalBytes > 0 ? (int)(p.ProcessedBytes * 100 / p.TotalBytes) : 0;
        _prgSplit.Value = Math.Clamp(percent, 0, 100);
        if (p.Message != null)
            _lblSplitStatus.Text = $"{p.Message}（{percent}%，{FormatBytes(p.ProcessedBytes)}/{FormatBytes(p.TotalBytes)}）";
    }

    private void SetSplitBusy(bool busy)
    {
        _btnSplit.Enabled = !busy;
        _btnBrowseSource.Enabled = !busy;
        _btnBrowseSplitOut.Enabled = !busy;
        _btnCancelSplit.Enabled = busy;
        if (!busy) _prgSplit.Value = 0;
    }

    // ============ 合并 ============

    private void BtnCancelMerge_Click(object? sender, EventArgs e) => _mergeCts?.Cancel();

    private void BtnBrowseParts_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "选择分割出来的分片文件（可多选，重命名后的分片同样可识别）",
            Filter = "所有文件 (*.*)|*.*|分片文件 (*.part*)|*.part*",
            Multiselect = true,
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        _selectedPartFiles.Clear();
        _selectedPartFiles.AddRange(dlg.FileNames);
        _txtSelectedParts.Lines = _selectedPartFiles.ToArray();
        _lblMergeStatus.Text = $"已选择 {_selectedPartFiles.Count} 个文件，点击“检查完整性”先校验。";
    }

    private void BtnAnalyze_Click(object? sender, EventArgs e) => RunAnalysis(showDialog: true);

    private sealed record AnalysisResult(List<MergeGroup> Groups, HashSet<string> Unrecognized, bool AllOk, string Summary);

    private AnalysisResult? RunAnalysis(bool showDialog)
    {
        if (_selectedPartFiles.Count == 0)
        {
            if (showDialog) MessageBox.Show(this, "请先选择分片文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        var unrecognized = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var groups = FileMerger.Analyze(_selectedPartFiles, unrecognized);
        var sb = new System.Text.StringBuilder();

        if (groups.Count == 0)
        {
            sb.AppendLine("没有识别到任何分片文件。请选择由本工具分割生成的分片文件（校验信息内嵌在文件数据中，重命名不影响识别）。");
        }

        foreach (var g in groups)
        {
            sb.AppendLine($"文件【{g.OriginalFileName}】 共需 {g.TotalParts} 个分片，已选 {g.SelectedParts.Count} 个：");
            if (g.MissingIndices.Count > 0)
                sb.AppendLine($"  ✗ 缺少 {g.MissingIndices.Count} 个分片：第 {JoinIndices(g.MissingIndices, g.TotalParts)} 个");
            else
                sb.AppendLine("  ✓ 分片个数完整");
            foreach (var err in g.BlockingErrors)
                sb.AppendLine("  ✗ " + err);
            sb.AppendLine();
        }
        if (unrecognized.Count > 0)
        {
            sb.AppendLine("以下文件不是有效的分片文件（请勿混选无关文件）：");
            foreach (var u in unrecognized) sb.AppendLine("  - " + u);
            sb.AppendLine();
        }

        bool allOk = groups.Count > 0 && unrecognized.Count == 0 &&
                     groups.All(g => g.MissingIndices.Count == 0 && g.BlockingErrors.Count == 0);
        string summary = sb.ToString().TrimEnd();
        _lblMergeStatus.Text = summary;
        if (showDialog)
        {
            MessageBox.Show(this, summary, allOk ? "完整性检查通过" : "完整性检查未通过",
                MessageBoxButtons.OK, allOk ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
        return new AnalysisResult(groups, unrecognized, allOk, summary);
    }

    private async void BtnMerge_Click(object? sender, EventArgs e)
    {
        var analysis = RunAnalysis(showDialog: false);
        if (analysis == null || analysis.Groups.Count == 0)
        {
            MessageBox.Show(this,
                string.IsNullOrEmpty(_lblMergeStatus.Text) ? "请先选择分片文件。" : _lblMergeStatus.Text,
                "无法合并", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!analysis.AllOk)
        {
            MessageBox.Show(this, analysis.Summary + "\n\n分片不完整或存在问题，已取消合并。", "分片不完整",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var groups = analysis.Groups;
        // 为每个组确定输出路径
        var outputs = new List<(MergeGroup Group, string Path)>();
        if (groups.Count == 1)
        {
            var g = groups[0];
            using var dlg = new SaveFileDialog
            {
                Title = "选择合并输出文件",
                FileName = g.OutputFileName,
                InitialDirectory = SafeDir(g.SelectedParts[0].Path),
                Filter = "所有文件 (*.*)|*.*",
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            outputs.Add((g, dlg.FileName));
        }
        else
        {
            using var dlg = new FolderBrowserDialog { Description = $"选择了 {groups.Count} 组分片，选择输出目录（每组各自还原为原文件名）" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            foreach (var g in groups)
                outputs.Add((g, Path.Combine(dlg.SelectedPath, g.OutputFileName)));
        }

        var overwrite = outputs.Where(o => File.Exists(o.Path)).ToList();
        if (overwrite.Count > 0)
        {
            var go = MessageBox.Show(this,
                "以下输出文件已存在，将被覆盖：\n" + string.Join("\n", overwrite.Select(o => o.Path)) + "\n\n继续吗？",
                "确认覆盖", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (go != DialogResult.Yes) return;
        }

        bool verifyHash = _chkVerifyHash.Checked;
        SetMergeBusy(true);
        _mergeCts = new CancellationTokenSource();
        var progress = new Progress<ProgressInfo>(UpdateMergeProgress);
        int done = 0;
        try
        {
            foreach (var (group, path) in outputs)
            {
                done++;
                _lblMergeStatus.Text = $"[{done}/{outputs.Count}] 正在合并【{group.OriginalFileName}】…";
                var result = await Task.Run(() => FileMerger.Merge(group, path, verifyHash, progress, _mergeCts.Token));
                _lblMergeStatus.Text = $"[{done}/{outputs.Count}] ✓ {result.OutputPath}";
            }
            MessageBox.Show(this, $"合并完成！共还原 {outputs.Count} 个文件。", "完成",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (OperationCanceledException)
        {
            _lblMergeStatus.Text = "合并已取消。";
        }
        catch (Exception ex)
        {
            _lblMergeStatus.Text = "合并失败：" + ex.Message;
            MessageBox.Show(this, "合并失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _mergeCts.Dispose();
            _mergeCts = null;
            SetMergeBusy(false);
        }
    }

    private void UpdateMergeProgress(ProgressInfo p)
    {
        int percent = p.TotalBytes > 0 ? (int)(p.ProcessedBytes * 100 / p.TotalBytes) : 0;
        _prgMerge.Value = Math.Clamp(percent, 0, 100);
        if (p.Message != null)
            _lblMergeStatus.Text = $"{p.Message}（{percent}%，{FormatBytes(p.ProcessedBytes)}/{FormatBytes(p.TotalBytes)}）";
    }

    private void SetMergeBusy(bool busy)
    {
        _btnMerge.Enabled = !busy;
        _btnAnalyze.Enabled = !busy;
        _btnBrowseParts.Enabled = !busy;
        _btnCancelMerge.Enabled = busy;
        if (!busy) _prgMerge.Value = 0;
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_splitCts is { IsCancellationRequested: false } || _mergeCts is { IsCancellationRequested: false })
        {
            var go = MessageBox.Show(this, "有任务正在进行，关闭将取消任务。确定退出吗？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (go != DialogResult.Yes) { e.Cancel = true; return; }
            _splitCts?.Cancel();
            _mergeCts?.Cancel();
        }
    }

    private static string JoinIndices(List<int> indices, int total)
    {
        var shown = indices.Take(20).Select(i => i.ToString("D" + Math.Max(1, total.ToString().Length)));
        var text = string.Join("、", shown);
        if (indices.Count > 20) text += $" … 等共 {indices.Count} 个";
        return text;
    }

    /// <summary>默认分割输出目录：在源文件所在目录下，以源文件名（不含扩展名）建子文件夹。</summary>
    private static string GetDefaultSplitOutDir(string sourcePath)
    {
        string dir = Path.GetDirectoryName(sourcePath) ?? "";
        string name = Path.GetFileNameWithoutExtension(sourcePath);
        if (string.IsNullOrWhiteSpace(name)) name = Path.GetFileName(sourcePath);
        return string.IsNullOrEmpty(dir) ? name : Path.Combine(dir, name);
    }

    private static string SafeDir(string path)
    {
        var dir = Path.GetDirectoryName(path);
        return Directory.Exists(dir) ? dir! : Environment.CurrentDirectory;
    }

    private static string FormatBytes(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double v = bytes;
        int i = 0;
        while (v >= 1024 && i < units.Length - 1) { v /= 1024; i++; }
        return $"{v:0.##} {units[i]}";
    }
}
