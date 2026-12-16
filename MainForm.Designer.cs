#nullable enable

namespace FileSplitting;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    // ===== 分割页控件 =====
    private TabControl _tabs = null!;
    private TabPage _tabSplit = null!;
    private TableLayoutPanel _splitLayout = null!;
    private GroupBox _grpSplitSettings = null!;
    private TableLayoutPanel _splitSettingsLayout = null!;
    private Label _lblSourceTitle = null!;
    private TextBox _txtSourceFile = null!;
    private Button _btnBrowseSource = null!;
    private Label _lblOutDirTitle = null!;
    private TextBox _txtSplitOutDir = null!;
    private Button _btnBrowseSplitOut = null!;
    private Label _lblPartSizeTitle = null!;
    private FlowLayoutPanel _pnlPartSize = null!;
    private TextBox _txtPartSize = null!;
    private ComboBox _cmbUnit = null!;
    private Label _lblSplitEstimate = null!;
    private FlowLayoutPanel _pnlSplitHash = null!;
    private CheckBox _chkSplitHash = null!;
    private FlowLayoutPanel _pnlSplitButtons = null!;
    private Button _btnSplit = null!;
    private Button _btnCancelSplit = null!;
    private GroupBox _grpSplitProgress = null!;
    private TableLayoutPanel _splitProgressLayout = null!;
    private ProgressBar _prgSplit = null!;
    private Label _lblSplitStatus = null!;

    // ===== 合并页控件 =====
    private TabPage _tabMerge = null!;
    private TableLayoutPanel _mergeLayout = null!;
    private Label _lblPartsTitle = null!;
    private TextBox _txtSelectedParts = null!;
    private Button _btnBrowseParts = null!;
    private FlowLayoutPanel _pnlMergeHash = null!;
    private CheckBox _chkVerifyHash = null!;
    private FlowLayoutPanel _pnlMergeButtons = null!;
    private Button _btnAnalyze = null!;
    private Button _btnMerge = null!;
    private Button _btnCancelMerge = null!;
    private ProgressBar _prgMerge = null!;
    private Label _lblMergeStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _tabs = new TabControl();
        _tabSplit = new TabPage();
        _splitLayout = new TableLayoutPanel();
        _grpSplitSettings = new GroupBox();
        _splitSettingsLayout = new TableLayoutPanel();
        _lblSourceTitle = new Label();
        _txtSourceFile = new TextBox();
        _btnBrowseSource = new Button();
        _lblOutDirTitle = new Label();
        _txtSplitOutDir = new TextBox();
        _btnBrowseSplitOut = new Button();
        _lblPartSizeTitle = new Label();
        _pnlPartSize = new FlowLayoutPanel();
        _txtPartSize = new TextBox();
        _cmbUnit = new ComboBox();
        _lblSplitEstimate = new Label();
        _pnlSplitHash = new FlowLayoutPanel();
        _chkSplitHash = new CheckBox();
        _pnlSplitButtons = new FlowLayoutPanel();
        _btnSplit = new Button();
        _btnCancelSplit = new Button();
        _grpSplitProgress = new GroupBox();
        _splitProgressLayout = new TableLayoutPanel();
        _prgSplit = new ProgressBar();
        _lblSplitStatus = new Label();
        _tabMerge = new TabPage();
        _mergeLayout = new TableLayoutPanel();
        _lblPartsTitle = new Label();
        _txtSelectedParts = new TextBox();
        _btnBrowseParts = new Button();
        _pnlMergeHash = new FlowLayoutPanel();
        _chkVerifyHash = new CheckBox();
        _pnlMergeButtons = new FlowLayoutPanel();
        _btnAnalyze = new Button();
        _btnMerge = new Button();
        _btnCancelMerge = new Button();
        _prgMerge = new ProgressBar();
        _lblMergeStatus = new Label();
        _tabs.SuspendLayout();
        _tabSplit.SuspendLayout();
        _splitLayout.SuspendLayout();
        _grpSplitSettings.SuspendLayout();
        _splitSettingsLayout.SuspendLayout();
        _pnlPartSize.SuspendLayout();
        _pnlSplitHash.SuspendLayout();
        _pnlSplitButtons.SuspendLayout();
        _grpSplitProgress.SuspendLayout();
        _splitProgressLayout.SuspendLayout();
        _tabMerge.SuspendLayout();
        _mergeLayout.SuspendLayout();
        _pnlMergeHash.SuspendLayout();
        _pnlMergeButtons.SuspendLayout();
        SuspendLayout();
        // 
        // _tabs
        // 
        _tabs.Controls.Add(_tabSplit);
        _tabs.Controls.Add(_tabMerge);
        _tabs.Dock = DockStyle.Fill;
        _tabs.Location = new Point(0, 0);
        _tabs.Name = "_tabs";
        _tabs.SelectedIndex = 0;
        _tabs.Size = new Size(800, 580);
        _tabs.TabIndex = 0;
        // 
        // _tabSplit
        // 
        _tabSplit.Controls.Add(_splitLayout);
        _tabSplit.Location = new Point(4, 26);
        _tabSplit.Name = "_tabSplit";
        _tabSplit.Padding = new Padding(3);
        _tabSplit.Size = new Size(792, 550);
        _tabSplit.TabIndex = 0;
        _tabSplit.Text = "分割";
        _tabSplit.UseVisualStyleBackColor = true;
        // 
        // _splitLayout
        // 
        _splitLayout.ColumnCount = 1;
        _splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _splitLayout.Controls.Add(_grpSplitSettings, 0, 0);
        _splitLayout.Controls.Add(_grpSplitProgress, 0, 2);
        _splitLayout.Dock = DockStyle.Fill;
        _splitLayout.Location = new Point(3, 3);
        _splitLayout.Name = "_splitLayout";
        _splitLayout.Padding = new Padding(16);
        _splitLayout.RowCount = 3;
        _splitLayout.RowStyles.Add(new RowStyle());
        _splitLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _splitLayout.RowStyles.Add(new RowStyle());
        _splitLayout.Size = new Size(786, 544);
        _splitLayout.TabIndex = 0;
        // 
        // _grpSplitSettings
        // 
        _grpSplitSettings.AutoSize = true;
        _grpSplitSettings.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _grpSplitSettings.Controls.Add(_splitSettingsLayout);
        _grpSplitSettings.Dock = DockStyle.Fill;
        _grpSplitSettings.Location = new Point(19, 19);
        _grpSplitSettings.Name = "_grpSplitSettings";
        _grpSplitSettings.Padding = new Padding(12, 8, 12, 12);
        _grpSplitSettings.Size = new Size(748, 262);
        _grpSplitSettings.TabIndex = 0;
        _grpSplitSettings.TabStop = false;
        _grpSplitSettings.Text = "分割设置";
        // 
        // _splitSettingsLayout
        // 
        _splitSettingsLayout.AutoSize = true;
        _splitSettingsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _splitSettingsLayout.ColumnCount = 3;
        _splitSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        _splitSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _splitSettingsLayout.ColumnStyles.Add(new ColumnStyle());
        _splitSettingsLayout.Controls.Add(_lblSourceTitle, 0, 0);
        _splitSettingsLayout.Controls.Add(_txtSourceFile, 1, 0);
        _splitSettingsLayout.Controls.Add(_btnBrowseSource, 2, 0);
        _splitSettingsLayout.Controls.Add(_lblOutDirTitle, 0, 1);
        _splitSettingsLayout.Controls.Add(_txtSplitOutDir, 1, 1);
        _splitSettingsLayout.Controls.Add(_btnBrowseSplitOut, 2, 1);
        _splitSettingsLayout.Controls.Add(_lblPartSizeTitle, 0, 2);
        _splitSettingsLayout.Controls.Add(_pnlPartSize, 1, 2);
        _splitSettingsLayout.Controls.Add(_lblSplitEstimate, 1, 3);
        _splitSettingsLayout.Controls.Add(_pnlSplitHash, 0, 4);
        _splitSettingsLayout.Controls.Add(_pnlSplitButtons, 0, 5);
        _splitSettingsLayout.Dock = DockStyle.Fill;
        _splitSettingsLayout.Location = new Point(12, 24);
        _splitSettingsLayout.Name = "_splitSettingsLayout";
        _splitSettingsLayout.Padding = new Padding(4);
        _splitSettingsLayout.RowCount = 6;
        _splitSettingsLayout.RowStyles.Add(new RowStyle());
        _splitSettingsLayout.RowStyles.Add(new RowStyle());
        _splitSettingsLayout.RowStyles.Add(new RowStyle());
        _splitSettingsLayout.RowStyles.Add(new RowStyle());
        _splitSettingsLayout.RowStyles.Add(new RowStyle());
        _splitSettingsLayout.RowStyles.Add(new RowStyle());
        _splitSettingsLayout.Size = new Size(724, 226);
        _splitSettingsLayout.TabIndex = 0;
        // 
        // _lblSourceTitle
        // 
        _lblSourceTitle.AutoSize = true;
        _lblSourceTitle.Location = new Point(4, 12);
        _lblSourceTitle.Margin = new Padding(0, 8, 8, 8);
        _lblSourceTitle.Name = "_lblSourceTitle";
        _lblSourceTitle.Size = new Size(56, 17);
        _lblSourceTitle.TabIndex = 0;
        _lblSourceTitle.Text = "源文件：";
        // 
        // _txtSourceFile
        // 
        _txtSourceFile.Dock = DockStyle.Fill;
        _txtSourceFile.Location = new Point(94, 8);
        _txtSourceFile.Margin = new Padding(0, 4, 4, 4);
        _txtSourceFile.Name = "_txtSourceFile";
        _txtSourceFile.PlaceholderText = "选择要分割的大文件…";
        _txtSourceFile.Size = new Size(553, 23);
        _txtSourceFile.TabIndex = 1;
        // 
        // _btnBrowseSource
        // 
        _btnBrowseSource.AutoSize = true;
        _btnBrowseSource.Location = new Point(655, 8);
        _btnBrowseSource.Margin = new Padding(4, 4, 0, 4);
        _btnBrowseSource.Name = "_btnBrowseSource";
        _btnBrowseSource.Size = new Size(65, 27);
        _btnBrowseSource.TabIndex = 2;
        _btnBrowseSource.Text = "浏览…";
        _btnBrowseSource.UseVisualStyleBackColor = true;
        _btnBrowseSource.Click += BtnBrowseSource_Click;
        // 
        // _lblOutDirTitle
        // 
        _lblOutDirTitle.AutoSize = true;
        _lblOutDirTitle.Location = new Point(4, 47);
        _lblOutDirTitle.Margin = new Padding(0, 8, 8, 8);
        _lblOutDirTitle.Name = "_lblOutDirTitle";
        _lblOutDirTitle.Size = new Size(68, 17);
        _lblOutDirTitle.TabIndex = 3;
        _lblOutDirTitle.Text = "输出目录：";
        // 
        // _txtSplitOutDir
        // 
        _txtSplitOutDir.Dock = DockStyle.Fill;
        _txtSplitOutDir.Location = new Point(94, 43);
        _txtSplitOutDir.Margin = new Padding(0, 4, 4, 4);
        _txtSplitOutDir.Name = "_txtSplitOutDir";
        _txtSplitOutDir.PlaceholderText = "默认在源文件目录下以文件名建文件夹";
        _txtSplitOutDir.Size = new Size(553, 23);
        _txtSplitOutDir.TabIndex = 4;
        // 
        // _btnBrowseSplitOut
        // 
        _btnBrowseSplitOut.AutoSize = true;
        _btnBrowseSplitOut.Location = new Point(655, 43);
        _btnBrowseSplitOut.Margin = new Padding(4, 4, 0, 4);
        _btnBrowseSplitOut.Name = "_btnBrowseSplitOut";
        _btnBrowseSplitOut.Size = new Size(65, 27);
        _btnBrowseSplitOut.TabIndex = 5;
        _btnBrowseSplitOut.Text = "浏览…";
        _btnBrowseSplitOut.UseVisualStyleBackColor = true;
        _btnBrowseSplitOut.Click += BtnBrowseSplitOut_Click;
        // 
        // _lblPartSizeTitle
        // 
        _lblPartSizeTitle.AutoSize = true;
        _lblPartSizeTitle.Location = new Point(4, 82);
        _lblPartSizeTitle.Margin = new Padding(0, 8, 8, 8);
        _lblPartSizeTitle.Name = "_lblPartSizeTitle";
        _lblPartSizeTitle.Size = new Size(68, 17);
        _lblPartSizeTitle.TabIndex = 6;
        _lblPartSizeTitle.Text = "分割大小：";
        // 
        // _pnlPartSize
        // 
        _pnlPartSize.AutoSize = true;
        _pnlPartSize.Controls.Add(_txtPartSize);
        _pnlPartSize.Controls.Add(_cmbUnit);
        _pnlPartSize.Dock = DockStyle.Fill;
        _pnlPartSize.Location = new Point(94, 78);
        _pnlPartSize.Margin = new Padding(0, 4, 4, 4);
        _pnlPartSize.Name = "_pnlPartSize";
        _pnlPartSize.Size = new Size(553, 31);
        _pnlPartSize.TabIndex = 7;
        _pnlPartSize.WrapContents = false;
        // 
        // _txtPartSize
        // 
        _txtPartSize.Location = new Point(3, 3);
        _txtPartSize.Margin = new Padding(3, 3, 8, 3);
        _txtPartSize.Name = "_txtPartSize";
        _txtPartSize.Size = new Size(120, 23);
        _txtPartSize.TabIndex = 0;
        _txtPartSize.Text = "100";
        _txtPartSize.TextChanged += PartSizeInput_Changed;
        // 
        // _cmbUnit
        // 
        _cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbUnit.Location = new Point(134, 3);
        _cmbUnit.Name = "_cmbUnit";
        _cmbUnit.Size = new Size(100, 25);
        _cmbUnit.TabIndex = 1;
        _cmbUnit.SelectedIndexChanged += PartSizeInput_Changed;
        // 
        // _lblSplitEstimate
        // 
        _lblSplitEstimate.AutoSize = true;
        _splitSettingsLayout.SetColumnSpan(_lblSplitEstimate, 2);
        _lblSplitEstimate.ForeColor = SystemColors.GrayText;
        _lblSplitEstimate.Location = new Point(94, 117);
        _lblSplitEstimate.Margin = new Padding(0, 4, 4, 8);
        _lblSplitEstimate.Name = "_lblSplitEstimate";
        _lblSplitEstimate.Size = new Size(0, 17);
        _lblSplitEstimate.TabIndex = 8;
        // 
        // _pnlSplitHash
        // 
        _pnlSplitHash.AutoSize = true;
        _splitSettingsLayout.SetColumnSpan(_pnlSplitHash, 3);
        _pnlSplitHash.Controls.Add(_chkSplitHash);
        _pnlSplitHash.Dock = DockStyle.Fill;
        _pnlSplitHash.Location = new Point(4, 146);
        _pnlSplitHash.Margin = new Padding(0, 4, 4, 4);
        _pnlSplitHash.Name = "_pnlSplitHash";
        _pnlSplitHash.Size = new Size(712, 27);
        _pnlSplitHash.TabIndex = 9;
        _pnlSplitHash.WrapContents = false;
        // 
        // _chkSplitHash
        // 
        _chkSplitHash.AutoSize = true;
        _chkSplitHash.CheckState = CheckState.Checked;
        _chkSplitHash.Checked = true;
        _chkSplitHash.Location = new Point(3, 3);
        _chkSplitHash.Name = "_chkSplitHash";
        _chkSplitHash.Size = new Size(445, 21);
        _chkSplitHash.TabIndex = 0;
        _chkSplitHash.Text = "在分片内嵌入 SHA-256 校验信息（不生成额外文件，重命名分片不影响校验）";
        _chkSplitHash.UseVisualStyleBackColor = true;
        // 
        // _pnlSplitButtons
        // 
        _pnlSplitButtons.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _pnlSplitButtons.AutoSize = true;
        _splitSettingsLayout.SetColumnSpan(_pnlSplitButtons, 3);
        _pnlSplitButtons.Controls.Add(_btnSplit);
        _pnlSplitButtons.Controls.Add(_btnCancelSplit);
        _pnlSplitButtons.Location = new Point(572, 189);
        _pnlSplitButtons.Margin = new Padding(0, 12, 0, 0);
        _pnlSplitButtons.Name = "_pnlSplitButtons";
        _pnlSplitButtons.Size = new Size(148, 33);
        _pnlSplitButtons.TabIndex = 10;
        _pnlSplitButtons.WrapContents = false;
        // 
        // _btnSplit
        // 
        _btnSplit.AutoSize = true;
        _btnSplit.Location = new Point(3, 3);
        _btnSplit.Name = "_btnSplit";
        _btnSplit.Size = new Size(81, 27);
        _btnSplit.TabIndex = 0;
        _btnSplit.Text = "开始分割";
        _btnSplit.UseVisualStyleBackColor = true;
        _btnSplit.Click += BtnSplit_Click;
        // 
        // _btnCancelSplit
        // 
        _btnCancelSplit.AutoSize = true;
        _btnCancelSplit.Enabled = false;
        _btnCancelSplit.Location = new Point(90, 3);
        _btnCancelSplit.Name = "_btnCancelSplit";
        _btnCancelSplit.Size = new Size(55, 27);
        _btnCancelSplit.TabIndex = 1;
        _btnCancelSplit.Text = "取消";
        _btnCancelSplit.UseVisualStyleBackColor = true;
        _btnCancelSplit.Click += BtnCancelSplit_Click;
        // 
        // _grpSplitProgress
        // 
        _grpSplitProgress.AutoSize = true;
        _grpSplitProgress.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _grpSplitProgress.Controls.Add(_splitProgressLayout);
        _grpSplitProgress.Dock = DockStyle.Fill;
        _grpSplitProgress.Location = new Point(19, 430);
        _grpSplitProgress.Name = "_grpSplitProgress";
        _grpSplitProgress.Padding = new Padding(12, 8, 12, 12);
        _grpSplitProgress.Size = new Size(748, 95);
        _grpSplitProgress.TabIndex = 2;
        _grpSplitProgress.TabStop = false;
        _grpSplitProgress.Text = "进度";
        // 
        // _splitProgressLayout
        // 
        _splitProgressLayout.AutoSize = true;
        _splitProgressLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _splitProgressLayout.ColumnCount = 1;
        _splitProgressLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _splitProgressLayout.Controls.Add(_prgSplit, 0, 0);
        _splitProgressLayout.Controls.Add(_lblSplitStatus, 0, 1);
        _splitProgressLayout.Dock = DockStyle.Fill;
        _splitProgressLayout.Location = new Point(12, 24);
        _splitProgressLayout.Name = "_splitProgressLayout";
        _splitProgressLayout.Padding = new Padding(4);
        _splitProgressLayout.RowCount = 2;
        _splitProgressLayout.RowStyles.Add(new RowStyle());
        _splitProgressLayout.RowStyles.Add(new RowStyle());
        _splitProgressLayout.Size = new Size(724, 59);
        _splitProgressLayout.TabIndex = 0;
        // 
        // _prgSplit
        // 
        _prgSplit.Dock = DockStyle.Fill;
        _prgSplit.Location = new Point(4, 8);
        _prgSplit.Margin = new Padding(0, 4, 0, 4);
        _prgSplit.Name = "_prgSplit";
        _prgSplit.Size = new Size(716, 22);
        _prgSplit.TabIndex = 0;
        // 
        // _lblSplitStatus
        // 
        _lblSplitStatus.AutoSize = true;
        _lblSplitStatus.Location = new Point(4, 38);
        _lblSplitStatus.Margin = new Padding(0, 4, 0, 0);
        _lblSplitStatus.MaximumSize = new Size(700, 0);
        _lblSplitStatus.Name = "_lblSplitStatus";
        _lblSplitStatus.Size = new Size(44, 17);
        _lblSplitStatus.TabIndex = 1;
        _lblSplitStatus.Text = "就绪。";
        // 
        // _tabMerge
        // 
        _tabMerge.Controls.Add(_mergeLayout);
        _tabMerge.Location = new Point(4, 26);
        _tabMerge.Name = "_tabMerge";
        _tabMerge.Padding = new Padding(3);
        _tabMerge.Size = new Size(792, 550);
        _tabMerge.TabIndex = 1;
        _tabMerge.Text = "合并";
        _tabMerge.UseVisualStyleBackColor = true;
        // 
        // _mergeLayout
        // 
        _mergeLayout.ColumnCount = 2;
        _mergeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        _mergeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _mergeLayout.Controls.Add(_lblPartsTitle, 0, 0);
        _mergeLayout.Controls.Add(_txtSelectedParts, 1, 0);
        _mergeLayout.Controls.Add(_btnBrowseParts, 1, 1);
        _mergeLayout.Controls.Add(_pnlMergeHash, 0, 2);
        _mergeLayout.Controls.Add(_pnlMergeButtons, 0, 3);
        _mergeLayout.Controls.Add(_prgMerge, 0, 4);
        _mergeLayout.Controls.Add(_lblMergeStatus, 0, 5);
        _mergeLayout.Dock = DockStyle.Fill;
        _mergeLayout.Location = new Point(3, 3);
        _mergeLayout.Name = "_mergeLayout";
        _mergeLayout.Padding = new Padding(16);
        _mergeLayout.RowCount = 6;
        _mergeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _mergeLayout.RowStyles.Add(new RowStyle());
        _mergeLayout.RowStyles.Add(new RowStyle());
        _mergeLayout.RowStyles.Add(new RowStyle());
        _mergeLayout.RowStyles.Add(new RowStyle());
        _mergeLayout.RowStyles.Add(new RowStyle());
        _mergeLayout.Size = new Size(786, 544);
        _mergeLayout.TabIndex = 0;
        // 
        // _lblPartsTitle
        // 
        _lblPartsTitle.AutoSize = true;
        _lblPartsTitle.Location = new Point(16, 24);
        _lblPartsTitle.Margin = new Padding(0, 8, 8, 0);
        _lblPartsTitle.Name = "_lblPartsTitle";
        _lblPartsTitle.Size = new Size(68, 17);
        _lblPartsTitle.TabIndex = 0;
        _lblPartsTitle.Text = "已选分片：";
        // 
        // _txtSelectedParts
        // 
        _txtSelectedParts.BackColor = SystemColors.Window;
        _txtSelectedParts.Dock = DockStyle.Fill;
        _txtSelectedParts.Location = new Point(106, 20);
        _txtSelectedParts.Margin = new Padding(0, 4, 4, 0);
        _txtSelectedParts.Multiline = true;
        _txtSelectedParts.Name = "_txtSelectedParts";
        _txtSelectedParts.ReadOnly = true;
        _txtSelectedParts.ScrollBars = ScrollBars.Both;
        _txtSelectedParts.Size = new Size(660, 350);
        _txtSelectedParts.TabIndex = 1;
        _txtSelectedParts.WordWrap = false;
        // 
        // _btnBrowseParts
        // 
        _btnBrowseParts.AutoSize = true;
        _btnBrowseParts.Location = new Point(106, 376);
        _btnBrowseParts.Margin = new Padding(0, 6, 0, 0);
        _btnBrowseParts.Name = "_btnBrowseParts";
        _btnBrowseParts.Size = new Size(165, 27);
        _btnBrowseParts.TabIndex = 2;
        _btnBrowseParts.Text = "选择分片文件（可多选）…";
        _btnBrowseParts.UseVisualStyleBackColor = true;
        _btnBrowseParts.Click += BtnBrowseParts_Click;
        // 
        // _pnlMergeHash
        // 
        _pnlMergeHash.AutoSize = true;
        _mergeLayout.SetColumnSpan(_pnlMergeHash, 2);
        _pnlMergeHash.Controls.Add(_chkVerifyHash);
        _pnlMergeHash.Dock = DockStyle.Fill;
        _pnlMergeHash.Location = new Point(16, 407);
        _pnlMergeHash.Margin = new Padding(0, 4, 4, 4);
        _pnlMergeHash.Name = "_pnlMergeHash";
        _pnlMergeHash.Size = new Size(750, 27);
        _pnlMergeHash.TabIndex = 3;
        _pnlMergeHash.WrapContents = false;
        // 
        // _chkVerifyHash
        // 
        _chkVerifyHash.AutoSize = true;
        _chkVerifyHash.CheckState = CheckState.Checked;
        _chkVerifyHash.Checked = true;
        _chkVerifyHash.Location = new Point(3, 3);
        _chkVerifyHash.Name = "_chkVerifyHash";
        _chkVerifyHash.Size = new Size(357, 21);
        _chkVerifyHash.TabIndex = 0;
        _chkVerifyHash.Text = "校验分片哈希与整体 SHA-256（需分割时勾选嵌入校验信息）";
        _chkVerifyHash.UseVisualStyleBackColor = true;
        // 
        // _pnlMergeButtons
        // 
        _pnlMergeButtons.AutoSize = true;
        _mergeLayout.SetColumnSpan(_pnlMergeButtons, 2);
        _pnlMergeButtons.Controls.Add(_btnAnalyze);
        _pnlMergeButtons.Controls.Add(_btnMerge);
        _pnlMergeButtons.Controls.Add(_btnCancelMerge);
        _pnlMergeButtons.Dock = DockStyle.Fill;
        _pnlMergeButtons.Location = new Point(16, 446);
        _pnlMergeButtons.Margin = new Padding(0, 8, 0, 0);
        _pnlMergeButtons.Name = "_pnlMergeButtons";
        _pnlMergeButtons.Size = new Size(754, 33);
        _pnlMergeButtons.TabIndex = 4;
        _pnlMergeButtons.WrapContents = false;
        // 
        // _btnAnalyze
        // 
        _btnAnalyze.AutoSize = true;
        _btnAnalyze.Location = new Point(3, 3);
        _btnAnalyze.Name = "_btnAnalyze";
        _btnAnalyze.Size = new Size(81, 27);
        _btnAnalyze.TabIndex = 0;
        _btnAnalyze.Text = "检查完整性";
        _btnAnalyze.UseVisualStyleBackColor = true;
        _btnAnalyze.Click += BtnAnalyze_Click;
        // 
        // _btnMerge
        // 
        _btnMerge.AutoSize = true;
        _btnMerge.Location = new Point(90, 3);
        _btnMerge.Name = "_btnMerge";
        _btnMerge.Size = new Size(81, 27);
        _btnMerge.TabIndex = 1;
        _btnMerge.Text = "开始合并";
        _btnMerge.UseVisualStyleBackColor = true;
        _btnMerge.Click += BtnMerge_Click;
        // 
        // _btnCancelMerge
        // 
        _btnCancelMerge.AutoSize = true;
        _btnCancelMerge.Enabled = false;
        _btnCancelMerge.Location = new Point(177, 3);
        _btnCancelMerge.Name = "_btnCancelMerge";
        _btnCancelMerge.Size = new Size(55, 27);
        _btnCancelMerge.TabIndex = 2;
        _btnCancelMerge.Text = "取消";
        _btnCancelMerge.UseVisualStyleBackColor = true;
        _btnCancelMerge.Click += BtnCancelMerge_Click;
        // 
        // _prgMerge
        // 
        _mergeLayout.SetColumnSpan(_prgMerge, 2);
        _prgMerge.Dock = DockStyle.Fill;
        _prgMerge.Location = new Point(16, 487);
        _prgMerge.Margin = new Padding(0, 8, 0, 2);
        _prgMerge.Name = "_prgMerge";
        _prgMerge.Size = new Size(754, 22);
        _prgMerge.TabIndex = 5;
        // 
        // _lblMergeStatus
        // 
        _lblMergeStatus.AutoSize = true;
        _mergeLayout.SetColumnSpan(_lblMergeStatus, 2);
        _lblMergeStatus.Location = new Point(19, 511);
        _lblMergeStatus.MaximumSize = new Size(640, 0);
        _lblMergeStatus.Name = "_lblMergeStatus";
        _lblMergeStatus.Size = new Size(44, 17);
        _lblMergeStatus.TabIndex = 6;
        _lblMergeStatus.Text = "就绪。";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 580);
        Controls.Add(_tabs);
        Font = new Font("Microsoft YaHei UI", 9F);
        MinimumSize = new Size(720, 560);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "文件分割与合并工具";
        FormClosing += MainForm_FormClosing;
        _tabs.ResumeLayout(false);
        _tabSplit.ResumeLayout(false);
        _splitLayout.ResumeLayout(false);
        _splitLayout.PerformLayout();
        _grpSplitSettings.ResumeLayout(false);
        _grpSplitSettings.PerformLayout();
        _splitSettingsLayout.ResumeLayout(false);
        _splitSettingsLayout.PerformLayout();
        _pnlPartSize.ResumeLayout(false);
        _pnlPartSize.PerformLayout();
        _pnlSplitHash.ResumeLayout(false);
        _pnlSplitHash.PerformLayout();
        _pnlSplitButtons.ResumeLayout(false);
        _pnlSplitButtons.PerformLayout();
        _grpSplitProgress.ResumeLayout(false);
        _grpSplitProgress.PerformLayout();
        _splitProgressLayout.ResumeLayout(false);
        _splitProgressLayout.PerformLayout();
        _tabMerge.ResumeLayout(false);
        _mergeLayout.ResumeLayout(false);
        _mergeLayout.PerformLayout();
        _pnlMergeHash.ResumeLayout(false);
        _pnlMergeHash.PerformLayout();
        _pnlMergeButtons.ResumeLayout(false);
        _pnlMergeButtons.PerformLayout();
        ResumeLayout(false);
    }
}
