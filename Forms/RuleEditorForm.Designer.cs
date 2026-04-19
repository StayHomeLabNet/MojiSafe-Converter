namespace MojiSafe_Converter.Forms;

partial class RuleEditorForm
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView gridRules = null!;
    private TextBox txtSearch = null!;
    private ComboBox cmbCategoryFilter = null!;
    private Button btnClearFilters = null!;
    private Button btnEnableCategory = null!;
    private Button btnDisableCategory = null!;
    private Label lblFilterStatus = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnDelete = null!;
    private Button btnImportCsv = null!;
    private Button btnExportCsv = null!;
    private Button btnCheckConflicts = null!;
    private Button btnSimulate = null!;
    private Button btnRestoreBackup = null!;
    private Button btnSave = null!;
    private Button btnClose = null!;
    private Label lblSearch = null!;
    private Label lblCategory = null!;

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
        gridRules = new DataGridView();
        txtSearch = new TextBox();
        cmbCategoryFilter = new ComboBox();
        btnClearFilters = new Button();
        btnEnableCategory = new Button();
        btnDisableCategory = new Button();
        lblFilterStatus = new Label();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnImportCsv = new Button();
        btnExportCsv = new Button();
        btnCheckConflicts = new Button();
        btnSimulate = new Button();
        btnRestoreBackup = new Button();
        btnSave = new Button();
        btnClose = new Button();
        lblSearch = new Label();
        lblCategory = new Label();
        ((System.ComponentModel.ISupportInitialize)gridRules).BeginInit();
        SuspendLayout();
        // 
        // filter controls
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 16);
        lblSearch.Text = "検索";
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Location = new Point(54, 12);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(620, 23);
        txtSearch.TextChanged += TxtSearch_TextChanged;
        lblCategory.AutoSize = true;
        lblCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblCategory.Location = new Point(688, 16);
        lblCategory.Text = "カテゴリ";
        cmbCategoryFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategoryFilter.Location = new Point(748, 12);
        cmbCategoryFilter.Name = "cmbCategoryFilter";
        cmbCategoryFilter.Size = new Size(180, 23);
        cmbCategoryFilter.SelectedIndexChanged += CmbCategoryFilter_SelectedIndexChanged;
        btnClearFilters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClearFilters.Location = new Point(938, 10);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Size = new Size(90, 27);
        btnClearFilters.Text = "クリア";
        btnClearFilters.Click += BtnClearFilters_Click;
        btnEnableCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEnableCategory.Location = new Point(748, 43);
        btnEnableCategory.Name = "btnEnableCategory";
        btnEnableCategory.Size = new Size(132, 27);
        btnEnableCategory.Text = "カテゴリ有効化";
        btnEnableCategory.Click += BtnEnableCategory_Click;
        btnDisableCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDisableCategory.Location = new Point(886, 43);
        btnDisableCategory.Name = "btnDisableCategory";
        btnDisableCategory.Size = new Size(132, 27);
        btnDisableCategory.Text = "カテゴリ無効化";
        btnDisableCategory.Click += BtnDisableCategory_Click;
        lblFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFilterStatus.Location = new Point(1038, 14);
        lblFilterStatus.Name = "lblFilterStatus";
        lblFilterStatus.Size = new Size(134, 20);
        lblFilterStatus.Text = "表示: 0 / 全体: 0";
        lblFilterStatus.TextAlign = ContentAlignment.MiddleRight;
        // 
        // gridRules
        // 
        gridRules.AllowUserToAddRows = false;
        gridRules.AllowUserToDeleteRows = false;
        gridRules.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridRules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRules.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewCheckBoxColumn { DataPropertyName = "Enabled", HeaderText = "Enabled", Width = 70 },
            new DataGridViewTextBoxColumn { DataPropertyName = "RuleType", HeaderText = "RuleType", Width = 90 },
            new DataGridViewTextBoxColumn { DataPropertyName = "MatchType", HeaderText = "MatchType", Width = 90 },
            new DataGridViewTextBoxColumn { DataPropertyName = "Priority", HeaderText = "Priority", Width = 70 },
            new DataGridViewTextBoxColumn { DataPropertyName = "Source", HeaderText = "Source", Width = 160 },
            new DataGridViewTextBoxColumn { DataPropertyName = "Target", HeaderText = "Target", Width = 160 },
            new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Category", Width = 120 },
            new DataGridViewTextBoxColumn { DataPropertyName = "Note", HeaderText = "Note", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill }
        });
        gridRules.Location = new Point(12, 80);
        gridRules.MultiSelect = false;
        gridRules.Name = "gridRules";
        gridRules.RowHeadersWidth = 24;
        gridRules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridRules.Size = new Size(1160, 418);
        // 
        // buttons
        // 
        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAdd.Location = new Point(12, 512);
        btnAdd.Size = new Size(90, 32);
        btnAdd.Text = "追加";
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEdit.Location = new Point(108, 512);
        btnEdit.Size = new Size(90, 32);
        btnEdit.Text = "編集";
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDelete.Location = new Point(204, 512);
        btnDelete.Size = new Size(90, 32);
        btnDelete.Text = "削除";
        btnDelete.Click += BtnDelete_Click;
        btnImportCsv.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnImportCsv.Location = new Point(314, 512);
        btnImportCsv.Size = new Size(120, 32);
        btnImportCsv.Text = "CSVインポート";
        btnImportCsv.Click += BtnImportCsv_Click;
        btnExportCsv.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnExportCsv.Location = new Point(440, 512);
        btnExportCsv.Size = new Size(120, 32);
        btnExportCsv.Text = "CSVエクスポート";
        btnExportCsv.Click += BtnExportCsv_Click;
        btnCheckConflicts.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCheckConflicts.Location = new Point(566, 512);
        btnCheckConflicts.Size = new Size(120, 32);
        btnCheckConflicts.Text = "衝突チェック";
        btnCheckConflicts.Click += BtnCheckConflicts_Click;
        btnSimulate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSimulate.Location = new Point(692, 512);
        btnSimulate.Size = new Size(120, 32);
        btnSimulate.Text = "シミュレーター";
        btnSimulate.Click += BtnSimulate_Click;
        btnRestoreBackup.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRestoreBackup.Location = new Point(818, 512);
        btnRestoreBackup.Size = new Size(130, 32);
        btnRestoreBackup.Text = "バックアップ復元";
        btnRestoreBackup.Click += BtnRestoreBackup_Click;
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSave.Location = new Point(986, 512);
        btnSave.Size = new Size(90, 32);
        btnSave.Text = "保存";
        btnSave.Click += BtnSave_Click;
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.Location = new Point(1082, 512);
        btnClose.Size = new Size(90, 32);
        btnClose.Text = "閉じる";
        btnClose.Click += BtnClose_Click;
        // 
        // RuleEditorForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1184, 561);
        Controls.AddRange(new Control[] { lblSearch, txtSearch, lblCategory, cmbCategoryFilter, btnClearFilters, btnEnableCategory, btnDisableCategory, lblFilterStatus, gridRules, btnAdd, btnEdit, btnDelete, btnImportCsv, btnExportCsv, btnCheckConflicts, btnSimulate, btnRestoreBackup, btnSave, btnClose });
        MinimumSize = new Size(860, 480);
        Name = "RuleEditorForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "辞書一覧編集";
        ((System.ComponentModel.ISupportInitialize)gridRules).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
