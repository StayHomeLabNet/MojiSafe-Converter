namespace MojiSafe_Converter.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private TextBox txtInput = null!;
    private TextBox txtOutput = null!;
    private ComboBox cmbProfile = null!;
    private ComboBox cmbLanguage = null!;
    private ComboBox cmbInputEncoding = null!;
    private ComboBox cmbOutputEncoding = null!;
    private ComboBox cmbFallback = null!;
    private Button btnBrowseInput = null!;
    private Button btnSelectExcelSheet = null!;
    private Button btnBrowseOutput = null!;
    private Button btnDetectInputEncoding = null!;
    private Button btnChangeOutputName = null!;
    private Button btnRun = null!;
    private Button btnCheck = null!;
    private Button btnPreview = null!;
    private Button btnBatchRun = null!;
    private Button btnSaveProfile = null!;
    private Button btnCloneProfile = null!;
    private Button btnEditCsvColumns = null!;
    private Button btnReloadRules = null!;
    private Button btnEditRules = null!;
    private Button btnExportSettings = null!;
    private Button btnImportSettings = null!;
    private Button btnBackupHistory = null!;
    private Button btnCheckUpdate = null!;
    private Button btnOpenProfileLocation = null!;
    private Button btnCancelProcessing = null!;
    private Button btnAddFromSummary = null!;
    private Button btnBatchAddFromSummary = null!;
    private CheckBox chkConfirmBeforeRun = null!;
    private Label lblInput = null!;
    private Label lblOutput = null!;
    private Label lblInputEncoding = null!;
    private Label lblOutputEncoding = null!;
    private Label lblFallback = null!;
    private Label lblProfile = null!;
    private Label lblLanguage = null!;
    private Label lblLogSearch = null!;
    private Label lblLogStatus = null!;
    private Label lblLogRuleType = null!;
    private Label lblLogCategory = null!;
    private Label lblRuleStatus = null!;
    private Label lblResult = null!;
    private ProgressBar progressProcessing = null!;
    private TabControl tabControl = null!;
    private TabPage tabLogs = null!;
    private TabPage tabSummary = null!;
    private TabPage tabDiff = null!;
    private TabPage tabBatchSummary = null!;
    private DataGridView gridLogs = null!;
    private DataGridView gridSummary = null!;
    private DataGridView gridBatchSummary = null!;
    private TextBox txtLogSearch = null!;
    private ComboBox cmbLogStatusFilter = null!;
    private ComboBox cmbLogRuleTypeFilter = null!;
    private ComboBox cmbLogCategoryFilter = null!;
    private Button btnClearLogFilters = null!;
    private Button btnExportLogsCsv = null!;
    private Button btnExportReport = null!;
    private Button btnExportSummaryCsv = null!;
    private Label lblLogFilterStatus = null!;
    private SplitContainer splitDiff = null!;
    private RichTextBox rtbDiffOriginal = null!;
    private RichTextBox rtbDiffReplaced = null!;
    private Label lblDiffOriginal = null!;
    private Label lblDiffReplaced = null!;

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
        components = new System.ComponentModel.Container();
        txtInput = new TextBox();
        txtOutput = new TextBox();
        cmbProfile = new ComboBox();
        cmbLanguage = new ComboBox();
        cmbInputEncoding = new ComboBox();
        cmbOutputEncoding = new ComboBox();
        cmbFallback = new ComboBox();
        btnBrowseInput = new Button();
        btnSelectExcelSheet = new Button();
        btnBrowseOutput = new Button();
        btnDetectInputEncoding = new Button();
        btnChangeOutputName = new Button();
        btnRun = new Button();
        btnCheck = new Button();
        btnPreview = new Button();
        btnBatchRun = new Button();
        btnSaveProfile = new Button();
        btnCloneProfile = new Button();
        btnEditCsvColumns = new Button();
        btnReloadRules = new Button();
        btnEditRules = new Button();
        btnExportSettings = new Button();
        btnImportSettings = new Button();
        btnBackupHistory = new Button();
        btnCheckUpdate = new Button();
        btnOpenProfileLocation = new Button();
        btnCancelProcessing = new Button();
        btnAddFromSummary = new Button();
        btnBatchAddFromSummary = new Button();
        chkConfirmBeforeRun = new CheckBox();
        lblInput = new Label();
        lblOutput = new Label();
        lblInputEncoding = new Label();
        lblOutputEncoding = new Label();
        lblFallback = new Label();
        lblProfile = new Label();
        lblLanguage = new Label();
        lblLogSearch = new Label();
        lblLogStatus = new Label();
        lblLogRuleType = new Label();
        lblLogCategory = new Label();
        lblRuleStatus = new Label();
        lblResult = new Label();
        progressProcessing = new ProgressBar();
        tabControl = new TabControl();
        tabLogs = new TabPage();
        tabSummary = new TabPage();
        tabDiff = new TabPage();
        tabBatchSummary = new TabPage();
        gridLogs = new DataGridView();
        gridSummary = new DataGridView();
        gridBatchSummary = new DataGridView();
        txtLogSearch = new TextBox();
        cmbLogStatusFilter = new ComboBox();
        cmbLogRuleTypeFilter = new ComboBox();
        cmbLogCategoryFilter = new ComboBox();
        btnClearLogFilters = new Button();
        btnExportLogsCsv = new Button();
        btnExportReport = new Button();
        btnExportSummaryCsv = new Button();
        lblLogFilterStatus = new Label();
        splitDiff = new SplitContainer();
        rtbDiffOriginal = new RichTextBox();
        rtbDiffReplaced = new RichTextBox();
        lblDiffOriginal = new Label();
        lblDiffReplaced = new Label();
        tabControl.SuspendLayout();
        tabLogs.SuspendLayout();
        tabSummary.SuspendLayout();
        tabDiff.SuspendLayout();
        tabBatchSummary.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitDiff).BeginInit();
        splitDiff.Panel1.SuspendLayout();
        splitDiff.Panel2.SuspendLayout();
        splitDiff.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridLogs).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridSummary).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridBatchSummary).BeginInit();
        SuspendLayout();
        // 
        // labels
        // 
        lblInput.AutoSize = true;
        lblInput.Location = new Point(12, 18);
        lblInput.Text = "入力ファイル";
        lblOutput.AutoSize = true;
        lblOutput.Location = new Point(12, 54);
        lblOutput.Text = "出力ファイル";
        lblInputEncoding.AutoSize = true;
        lblInputEncoding.Location = new Point(12, 92);
        lblInputEncoding.Text = "入力文字コード";
        lblOutputEncoding.AutoSize = true;
        lblOutputEncoding.Location = new Point(340, 92);
        lblOutputEncoding.Text = "出力文字コード";
        lblFallback.AutoSize = true;
        lblFallback.Location = new Point(575, 92);
        lblFallback.Text = "未対応文字処理";
        lblProfile.AutoSize = true;
        lblProfile.Location = new Point(12, 130);
        lblProfile.Text = "プロファイル";
        lblLanguage.AutoSize = true;
        lblLanguage.Location = new Point(650, 166);
        lblLanguage.Text = "言語";
        // 
        // txtInput
        // 
        txtInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtInput.AllowDrop = true;
        txtInput.Location = new Point(112, 14);
        txtInput.Name = "txtInput";
        txtInput.Size = new Size(670, 23);
        txtInput.DragDrop += TxtInput_DragDrop;
        txtInput.DragEnter += TxtInput_DragEnter;
        // 
        // txtOutput
        // 
        txtOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtOutput.Location = new Point(112, 50);
        txtOutput.Name = "txtOutput";
        txtOutput.Size = new Size(690, 23);
        // 
        // browse buttons
        // 
        btnBrowseInput.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseInput.Location = new Point(898, 12);
        btnBrowseInput.Size = new Size(84, 27);
        btnBrowseInput.Text = "選択";
        btnBrowseInput.Click += BtnBrowseInput_Click;
        btnSelectExcelSheet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSelectExcelSheet.Enabled = false;
        btnSelectExcelSheet.Location = new Point(788, 12);
        btnSelectExcelSheet.Size = new Size(104, 27);
        btnSelectExcelSheet.Text = "シート";
        btnSelectExcelSheet.Click += BtnSelectExcelSheet_Click;
        btnBrowseOutput.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseOutput.Location = new Point(898, 48);
        btnBrowseOutput.Size = new Size(84, 27);
        btnBrowseOutput.Text = "選択";
        btnBrowseOutput.Click += BtnBrowseOutput_Click;
        btnDetectInputEncoding.Location = new Point(238, 86);
        btnDetectInputEncoding.Size = new Size(86, 27);
        btnDetectInputEncoding.Text = "自動判定";
        btnDetectInputEncoding.Click += BtnDetectInputEncoding_Click;
        btnChangeOutputName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnChangeOutputName.Location = new Point(808, 48);
        btnChangeOutputName.Size = new Size(84, 27);
        btnChangeOutputName.Text = "名前変更";
        btnChangeOutputName.Click += BtnChangeOutputName_Click;
        // 
        // combo boxes
        // 
        cmbInputEncoding.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbInputEncoding.Items.AddRange(new object[] { "UTF-8", "cp932", "shift_jis" });
        cmbInputEncoding.Location = new Point(112, 88);
        cmbInputEncoding.Size = new Size(115, 23);
        cmbInputEncoding.SelectedIndex = 0;
        cmbInputEncoding.SelectedIndexChanged += CmbInputEncoding_SelectedIndexChanged;
        cmbOutputEncoding.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbOutputEncoding.Items.AddRange(new object[] { "cp932", "shift_jis" });
        cmbOutputEncoding.Location = new Point(450, 88);
        cmbOutputEncoding.Size = new Size(115, 23);
        cmbOutputEncoding.SelectedIndex = 1;
        cmbFallback.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFallback.Items.AddRange(new object[] { "[U+XXXX]", "?", "〓", "Drop" });
        cmbFallback.Location = new Point(650, 88);
        cmbFallback.Size = new Size(110, 23);
        cmbFallback.SelectedIndex = 0;
        cmbProfile.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProfile.Location = new Point(112, 126);
        cmbProfile.Size = new Size(150, 23);
        cmbProfile.SelectedIndexChanged += CmbProfile_SelectedIndexChanged;
        cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLanguage.Location = new Point(712, 162);
        cmbLanguage.Size = new Size(72, 23);
        cmbLanguage.SelectedIndexChanged += CmbLanguage_SelectedIndexChanged;
        // 
        // action buttons
        // 
        btnCheck.Location = new Point(766, 84);
        btnCheck.Size = new Size(62, 31);
        btnCheck.Text = "診断";
        btnCheck.Click += BtnCheck_Click;
        btnRun.Location = new Point(912, 84);
        btnRun.Size = new Size(72, 31);
        btnRun.Text = "実行";
        btnRun.Click += BtnRun_Click;
        btnPreview.Location = new Point(834, 84);
        btnPreview.Size = new Size(72, 31);
        btnPreview.Text = "プレビュー";
        btnPreview.Click += BtnPreview_Click;
        btnBatchRun.Location = new Point(500, 122);
        btnBatchRun.Size = new Size(110, 30);
        btnBatchRun.Text = "フォルダ一括処理";
        btnBatchRun.Click += BtnBatchRun_Click;
        btnSaveProfile.Location = new Point(268, 122);
        btnSaveProfile.Size = new Size(110, 30);
        btnSaveProfile.Text = "プロファイル保存";
        btnSaveProfile.Click += BtnSaveProfile_Click;
        btnCloneProfile.Location = new Point(384, 122);
        btnCloneProfile.Size = new Size(110, 30);
        btnCloneProfile.Text = "プロファイル複製";
        btnCloneProfile.Click += BtnCloneProfile_Click;
        btnEditCsvColumns.Location = new Point(616, 122);
        btnEditCsvColumns.Size = new Size(94, 30);
        btnEditCsvColumns.Text = "CSV列設定";
        btnEditCsvColumns.Click += BtnEditCsvColumns_Click;
        btnReloadRules.Location = new Point(12, 160);
        btnReloadRules.Size = new Size(110, 30);
        btnReloadRules.Text = "辞書再読込";
        btnReloadRules.Click += BtnReloadRules_Click;
        btnEditRules.Location = new Point(130, 160);
        btnEditRules.Size = new Size(130, 30);
        btnEditRules.Text = "辞書一覧編集";
        btnEditRules.Click += BtnEditRules_Click;
        btnExportSettings.Location = new Point(268, 160);
        btnExportSettings.Size = new Size(120, 30);
        btnExportSettings.Text = "設定エクスポート";
        btnExportSettings.Click += BtnExportSettings_Click;
        btnImportSettings.Location = new Point(394, 160);
        btnImportSettings.Size = new Size(120, 30);
        btnImportSettings.Text = "設定インポート";
        btnImportSettings.Click += BtnImportSettings_Click;
        btnBackupHistory.Location = new Point(520, 160);
        btnBackupHistory.Size = new Size(120, 30);
        btnBackupHistory.Text = "バックアップ履歴";
        btnBackupHistory.Click += BtnBackupHistory_Click;
        btnCheckUpdate.Location = new Point(648, 160);
        btnCheckUpdate.Size = new Size(92, 30);
        btnCheckUpdate.Text = "更新確認";
        btnCheckUpdate.Click += BtnCheckUpdate_Click;
        btnOpenProfileLocation.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnOpenProfileLocation.Location = new Point(812, 160);
        btnOpenProfileLocation.Size = new Size(170, 30);
        btnOpenProfileLocation.Text = "プロファイルの場所を開く";
        btnOpenProfileLocation.Click += BtnOpenProfileLocation_Click;
        btnCancelProcessing.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancelProcessing.Enabled = false;
        btnCancelProcessing.Location = new Point(854, 686);
        btnCancelProcessing.Size = new Size(128, 27);
        btnCancelProcessing.Text = "キャンセル";
        btnCancelProcessing.Visible = false;
        btnCancelProcessing.Click += BtnCancelProcessing_Click;
        chkConfirmBeforeRun.AutoSize = true;
        chkConfirmBeforeRun.Location = new Point(718, 130);
        chkConfirmBeforeRun.Name = "chkConfirmBeforeRun";
        chkConfirmBeforeRun.Size = new Size(122, 19);
        chkConfirmBeforeRun.Text = "実行前に確認する";
        chkConfirmBeforeRun.CheckedChanged += ChkConfirmBeforeRun_CheckedChanged;
        btnAddFromSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAddFromSummary.Location = new Point(8, 396);
        btnAddFromSummary.Size = new Size(190, 30);
        btnAddFromSummary.Text = "選択文字から辞書追加";
        btnAddFromSummary.Click += BtnAddFromSummary_Click;
        btnBatchAddFromSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnBatchAddFromSummary.Location = new Point(206, 396);
        btnBatchAddFromSummary.Size = new Size(210, 30);
        btnBatchAddFromSummary.Text = "選択文字を一括辞書追加";
        btnBatchAddFromSummary.Click += BtnBatchAddFromSummary_Click;
        btnExportSummaryCsv.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnExportSummaryCsv.Location = new Point(424, 396);
        btnExportSummaryCsv.Size = new Size(130, 30);
        btnExportSummaryCsv.Text = "CSV出力";
        btnExportSummaryCsv.Click += BtnExportSummaryCsv_Click;
        // 
        // status labels
        // 
        lblRuleStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblRuleStatus.Location = new Point(12, 198);
        lblRuleStatus.Size = new Size(970, 20);
        lblRuleStatus.Text = "辞書: 0 件";
        lblResult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblResult.Location = new Point(12, 660);
        lblResult.Size = new Size(970, 24);
        lblResult.Text = "待機中";
        progressProcessing.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        progressProcessing.Location = new Point(12, 689);
        progressProcessing.Name = "progressProcessing";
        progressProcessing.Size = new Size(836, 21);
        progressProcessing.Visible = false;
        // 
        // tabControl
        // 
        tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabControl.Controls.Add(tabLogs);
        tabControl.Controls.Add(tabSummary);
        tabControl.Controls.Add(tabDiff);
        tabControl.Controls.Add(tabBatchSummary);
        tabControl.Location = new Point(12, 224);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(970, 430);
        // 
        // tabLogs
        // 
        tabLogs.Controls.Add(lblLogSearch);
        tabLogs.Controls.Add(txtLogSearch);
        tabLogs.Controls.Add(lblLogStatus);
        tabLogs.Controls.Add(cmbLogStatusFilter);
        tabLogs.Controls.Add(lblLogRuleType);
        tabLogs.Controls.Add(cmbLogRuleTypeFilter);
        tabLogs.Controls.Add(lblLogCategory);
        tabLogs.Controls.Add(cmbLogCategoryFilter);
        tabLogs.Controls.Add(btnClearLogFilters);
        tabLogs.Controls.Add(btnExportLogsCsv);
        tabLogs.Controls.Add(btnExportReport);
        tabLogs.Controls.Add(lblLogFilterStatus);
        tabLogs.Controls.Add(gridLogs);
        tabLogs.Location = new Point(4, 24);
        tabLogs.Name = "tabLogs";
        tabLogs.Padding = new Padding(8);
        tabLogs.Size = new Size(962, 428);
        tabLogs.Text = "変換ログ";
        tabLogs.UseVisualStyleBackColor = true;
        lblLogSearch.AutoSize = true;
        lblLogSearch.Location = new Point(8, 13);
        lblLogSearch.Text = "Original";
        txtLogSearch.Location = new Point(66, 9);
        txtLogSearch.Name = "txtLogSearch";
        txtLogSearch.Size = new Size(130, 23);
        txtLogSearch.TextChanged += TxtLogSearch_TextChanged;
        lblLogStatus.AutoSize = true;
        lblLogStatus.Location = new Point(208, 13);
        lblLogStatus.Text = "Status";
        cmbLogStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLogStatusFilter.Location = new Point(258, 9);
        cmbLogStatusFilter.Name = "cmbLogStatusFilter";
        cmbLogStatusFilter.Size = new Size(130, 23);
        cmbLogStatusFilter.SelectedIndexChanged += CmbLogFilter_SelectedIndexChanged;
        lblLogRuleType.AutoSize = true;
        lblLogRuleType.Location = new Point(400, 13);
        lblLogRuleType.Text = "RuleType";
        cmbLogRuleTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLogRuleTypeFilter.Location = new Point(464, 9);
        cmbLogRuleTypeFilter.Name = "cmbLogRuleTypeFilter";
        cmbLogRuleTypeFilter.Size = new Size(120, 23);
        cmbLogRuleTypeFilter.SelectedIndexChanged += CmbLogFilter_SelectedIndexChanged;
        lblLogCategory.AutoSize = true;
        lblLogCategory.Location = new Point(596, 13);
        lblLogCategory.Text = "RuleCategory";
        cmbLogCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLogCategoryFilter.Location = new Point(690, 9);
        cmbLogCategoryFilter.Name = "cmbLogCategoryFilter";
        cmbLogCategoryFilter.Size = new Size(120, 23);
        cmbLogCategoryFilter.SelectedIndexChanged += CmbLogFilter_SelectedIndexChanged;
        btnClearLogFilters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClearLogFilters.Location = new Point(866, 7);
        btnClearLogFilters.Name = "btnClearLogFilters";
        btnClearLogFilters.Size = new Size(88, 27);
        btnClearLogFilters.Text = "クリア";
        btnClearLogFilters.Click += BtnClearLogFilters_Click;
        btnExportLogsCsv.Location = new Point(8, 35);
        btnExportLogsCsv.Name = "btnExportLogsCsv";
        btnExportLogsCsv.Size = new Size(145, 25);
        btnExportLogsCsv.Text = "CSV出力";
        btnExportLogsCsv.Click += BtnExportLogsCsv_Click;
        btnExportReport.Location = new Point(159, 35);
        btnExportReport.Name = "btnExportReport";
        btnExportReport.Size = new Size(145, 25);
        btnExportReport.Text = "レポート出力";
        btnExportReport.Click += BtnExportReport_Click;
        lblLogFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblLogFilterStatus.Location = new Point(780, 38);
        lblLogFilterStatus.Name = "lblLogFilterStatus";
        lblLogFilterStatus.Size = new Size(174, 18);
        lblLogFilterStatus.Text = "表示: 0 / 全体: 0";
        lblLogFilterStatus.TextAlign = ContentAlignment.MiddleRight;
        // 
        // tabSummary
        // 
        tabSummary.Controls.Add(btnAddFromSummary);
        tabSummary.Controls.Add(btnBatchAddFromSummary);
        tabSummary.Controls.Add(btnExportSummaryCsv);
        tabSummary.Controls.Add(gridSummary);
        tabSummary.Location = new Point(4, 24);
        tabSummary.Name = "tabSummary";
        tabSummary.Padding = new Padding(8);
        tabSummary.Size = new Size(962, 428);
        tabSummary.Text = "未対応文字一覧";
        tabSummary.UseVisualStyleBackColor = true;
        // 
        // tabDiff
        // 
        tabDiff.Controls.Add(splitDiff);
        tabDiff.Location = new Point(4, 24);
        tabDiff.Name = "tabDiff";
        tabDiff.Padding = new Padding(8);
        tabDiff.Size = new Size(962, 428);
        tabDiff.Text = "差分ビュー";
        tabDiff.UseVisualStyleBackColor = true;
        // 
        // tabBatchSummary
        // 
        tabBatchSummary.Controls.Add(gridBatchSummary);
        tabBatchSummary.Location = new Point(4, 24);
        tabBatchSummary.Name = "tabBatchSummary";
        tabBatchSummary.Padding = new Padding(8);
        tabBatchSummary.Size = new Size(962, 428);
        tabBatchSummary.Text = "一括処理結果";
        tabBatchSummary.UseVisualStyleBackColor = true;
        // 
        // gridLogs
        // 
        gridLogs.AllowUserToAddRows = false;
        gridLogs.AllowUserToDeleteRows = false;
        gridLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        gridLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridLogs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridLogs.Location = new Point(8, 62);
        gridLogs.ReadOnly = true;
        gridLogs.RowHeadersWidth = 24;
        gridLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridLogs.Size = new Size(946, 358);
        // 
        // gridSummary
        // 
        gridSummary.AllowUserToAddRows = false;
        gridSummary.AllowUserToDeleteRows = false;
        gridSummary.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        gridSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSummary.Location = new Point(8, 8);
        gridSummary.MultiSelect = true;
        gridSummary.ReadOnly = true;
        gridSummary.RowHeadersWidth = 24;
        gridSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridSummary.Size = new Size(946, 380);
        // 
        // gridBatchSummary
        // 
        gridBatchSummary.AllowUserToAddRows = false;
        gridBatchSummary.AllowUserToDeleteRows = false;
        gridBatchSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        gridBatchSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridBatchSummary.Dock = DockStyle.Fill;
        gridBatchSummary.Location = new Point(8, 8);
        gridBatchSummary.ReadOnly = true;
        gridBatchSummary.RowHeadersWidth = 24;
        gridBatchSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // 
        // splitDiff
        // 
        splitDiff.Dock = DockStyle.Fill;
        splitDiff.Location = new Point(8, 8);
        splitDiff.Name = "splitDiff";
        splitDiff.Size = new Size(946, 412);
        splitDiff.SplitterDistance = 473;
        splitDiff.TabIndex = 0;
        // 
        // splitDiff.Panel1
        // 
        splitDiff.Panel1.Controls.Add(rtbDiffOriginal);
        splitDiff.Panel1.Controls.Add(lblDiffOriginal);
        // 
        // splitDiff.Panel2
        // 
        splitDiff.Panel2.Controls.Add(rtbDiffReplaced);
        splitDiff.Panel2.Controls.Add(lblDiffReplaced);
        // 
        // labels
        // 
        lblDiffOriginal.Dock = DockStyle.Top;
        lblDiffOriginal.Location = new Point(0, 0);
        lblDiffOriginal.Name = "lblDiffOriginal";
        lblDiffOriginal.Size = new Size(473, 24);
        lblDiffOriginal.Text = "元テキスト";
        lblDiffOriginal.TextAlign = ContentAlignment.MiddleLeft;
        lblDiffReplaced.Dock = DockStyle.Top;
        lblDiffReplaced.Location = new Point(0, 0);
        lblDiffReplaced.Name = "lblDiffReplaced";
        lblDiffReplaced.Size = new Size(469, 24);
        lblDiffReplaced.Text = "変換後テキスト";
        lblDiffReplaced.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // rich text boxes
        // 
        rtbDiffOriginal.Dock = DockStyle.Fill;
        rtbDiffOriginal.Font = new Font("Consolas", 10F);
        rtbDiffOriginal.Location = new Point(0, 24);
        rtbDiffOriginal.Name = "rtbDiffOriginal";
        rtbDiffOriginal.ReadOnly = true;
        rtbDiffOriginal.Size = new Size(473, 418);
        rtbDiffOriginal.WordWrap = false;
        rtbDiffReplaced.Dock = DockStyle.Fill;
        rtbDiffReplaced.Font = new Font("Consolas", 10F);
        rtbDiffReplaced.Location = new Point(0, 24);
        rtbDiffReplaced.Name = "rtbDiffReplaced";
        rtbDiffReplaced.ReadOnly = true;
        rtbDiffReplaced.Size = new Size(469, 418);
        rtbDiffReplaced.WordWrap = false;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1260, 820);
        Controls.AddRange(new Control[] { lblInput, txtInput, btnSelectExcelSheet, btnBrowseInput, lblOutput, txtOutput, btnChangeOutputName, btnBrowseOutput, lblInputEncoding, cmbInputEncoding, btnDetectInputEncoding, lblOutputEncoding, cmbOutputEncoding, lblFallback, cmbFallback, btnRun, btnCheck, btnPreview, lblProfile, cmbProfile, btnSaveProfile, btnCloneProfile, btnEditCsvColumns, btnBatchRun, lblLanguage, cmbLanguage, chkConfirmBeforeRun, btnReloadRules, btnEditRules, btnExportSettings, btnImportSettings, btnBackupHistory, btnCheckUpdate, btnOpenProfileLocation, lblRuleStatus, tabControl, lblResult, progressProcessing, btnCancelProcessing });
        MinimumSize = new Size(1180, 760);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "MojiSafe Converter";
        tabControl.ResumeLayout(false);
        tabLogs.ResumeLayout(false);
        tabSummary.ResumeLayout(false);
        tabDiff.ResumeLayout(false);
        tabBatchSummary.ResumeLayout(false);
        splitDiff.Panel1.ResumeLayout(false);
        splitDiff.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitDiff).EndInit();
        splitDiff.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridLogs).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridSummary).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridBatchSummary).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
