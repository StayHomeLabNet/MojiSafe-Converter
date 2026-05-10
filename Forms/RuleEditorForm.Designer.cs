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
    private Button btnRuleTests = null!;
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
        btnRuleTests = new Button();
        btnRestoreBackup = new Button();
        btnSave = new Button();
        btnClose = new Button();
        lblSearch = new Label();
        lblCategory = new Label();
        ((System.ComponentModel.ISupportInitialize)gridRules).BeginInit();
        SuspendLayout();
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 16);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(43, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Search";
        // 
        // txtSearch
        // 
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Location = new Point(54, 12);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(620, 23);
        txtSearch.TabIndex = 1;
        txtSearch.TextChanged += TxtSearch_TextChanged;
        // 
        // lblCategory
        // 
        lblCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(688, 16);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(55, 15);
        lblCategory.TabIndex = 2;
        lblCategory.Text = "Category";
        // 
        // cmbCategoryFilter
        // 
        cmbCategoryFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategoryFilter.FormattingEnabled = true;
        cmbCategoryFilter.Location = new Point(748, 12);
        cmbCategoryFilter.Name = "cmbCategoryFilter";
        cmbCategoryFilter.Size = new Size(180, 23);
        cmbCategoryFilter.TabIndex = 3;
        cmbCategoryFilter.SelectedIndexChanged += CmbCategoryFilter_SelectedIndexChanged;
        // 
        // btnClearFilters
        // 
        btnClearFilters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClearFilters.Location = new Point(938, 10);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Size = new Size(90, 27);
        btnClearFilters.TabIndex = 4;
        btnClearFilters.Text = "Clear";
        btnClearFilters.UseVisualStyleBackColor = true;
        btnClearFilters.Click += BtnClearFilters_Click;
        // 
        // btnEnableCategory
        // 
        btnEnableCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEnableCategory.Location = new Point(748, 43);
        btnEnableCategory.Name = "btnEnableCategory";
        btnEnableCategory.Size = new Size(132, 27);
        btnEnableCategory.TabIndex = 5;
        btnEnableCategory.Text = "Enable category";
        btnEnableCategory.UseVisualStyleBackColor = true;
        btnEnableCategory.Click += BtnEnableCategory_Click;
        // 
        // btnDisableCategory
        // 
        btnDisableCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDisableCategory.Location = new Point(886, 43);
        btnDisableCategory.Name = "btnDisableCategory";
        btnDisableCategory.Size = new Size(132, 27);
        btnDisableCategory.TabIndex = 6;
        btnDisableCategory.Text = "Disable category";
        btnDisableCategory.UseVisualStyleBackColor = true;
        btnDisableCategory.Click += BtnDisableCategory_Click;
        // 
        // lblFilterStatus
        // 
        lblFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFilterStatus.Location = new Point(1038, 14);
        lblFilterStatus.Name = "lblFilterStatus";
        lblFilterStatus.Size = new Size(230, 20);
        lblFilterStatus.TabIndex = 7;
        lblFilterStatus.Text = "Showing: 0 / Total: 0";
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
        gridRules.Size = new Size(1256, 418);
        gridRules.TabIndex = 8;
        // 
        // btnAdd
        // 
        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAdd.Location = new Point(12, 512);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 32);
        btnAdd.TabIndex = 9;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += BtnAdd_Click;
        // 
        // btnEdit
        // 
        btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEdit.Location = new Point(108, 512);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(90, 32);
        btnEdit.TabIndex = 10;
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = true;
        btnEdit.Click += BtnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDelete.Location = new Point(204, 512);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 32);
        btnDelete.TabIndex = 11;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += BtnDelete_Click;
        // 
        // btnImportCsv
        // 
        btnImportCsv.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnImportCsv.Location = new Point(314, 512);
        btnImportCsv.Name = "btnImportCsv";
        btnImportCsv.Size = new Size(120, 32);
        btnImportCsv.TabIndex = 12;
        btnImportCsv.Text = "Import CSV";
        btnImportCsv.UseVisualStyleBackColor = true;
        btnImportCsv.Click += BtnImportCsv_Click;
        // 
        // btnExportCsv
        // 
        btnExportCsv.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnExportCsv.Location = new Point(440, 512);
        btnExportCsv.Name = "btnExportCsv";
        btnExportCsv.Size = new Size(120, 32);
        btnExportCsv.TabIndex = 13;
        btnExportCsv.Text = "Export CSV";
        btnExportCsv.UseVisualStyleBackColor = true;
        btnExportCsv.Click += BtnExportCsv_Click;
        // 
        // btnCheckConflicts
        // 
        btnCheckConflicts.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCheckConflicts.Location = new Point(566, 512);
        btnCheckConflicts.Name = "btnCheckConflicts";
        btnCheckConflicts.Size = new Size(120, 32);
        btnCheckConflicts.TabIndex = 14;
        btnCheckConflicts.Text = "Check conflicts";
        btnCheckConflicts.UseVisualStyleBackColor = true;
        btnCheckConflicts.Click += BtnCheckConflicts_Click;
        // 
        // btnSimulate
        // 
        btnSimulate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSimulate.Location = new Point(692, 512);
        btnSimulate.Name = "btnSimulate";
        btnSimulate.Size = new Size(120, 32);
        btnSimulate.TabIndex = 15;
        btnSimulate.Text = "Simulator";
        btnSimulate.UseVisualStyleBackColor = true;
        btnSimulate.Click += BtnSimulate_Click;
        // 
        // btnRuleTests
        // 
        btnRuleTests.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRuleTests.Location = new Point(818, 512);
        btnRuleTests.Name = "btnRuleTests";
        btnRuleTests.Size = new Size(120, 32);
        btnRuleTests.TabIndex = 16;
        btnRuleTests.Text = "Rule tests";
        btnRuleTests.UseVisualStyleBackColor = true;
        btnRuleTests.Click += BtnRuleTests_Click;
        // 
        // btnRestoreBackup
        // 
        btnRestoreBackup.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRestoreBackup.Location = new Point(944, 512);
        btnRestoreBackup.Name = "btnRestoreBackup";
        btnRestoreBackup.Size = new Size(130, 32);
        btnRestoreBackup.TabIndex = 17;
        btnRestoreBackup.Text = "Restore backup";
        btnRestoreBackup.UseVisualStyleBackColor = true;
        btnRestoreBackup.Click += BtnRestoreBackup_Click;
        // 
        // btnSave
        // 
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSave.Location = new Point(1082, 512);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(90, 32);
        btnSave.TabIndex = 18;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += BtnSave_Click;
        // 
        // btnClose
        // 
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.Location = new Point(1178, 512);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(90, 32);
        btnClose.TabIndex = 19;
        btnClose.Text = "Close";
        btnClose.UseVisualStyleBackColor = true;
        btnClose.Click += BtnClose_Click;
        // 
        // RuleEditorForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 561);
        Controls.Add(btnClose);
        Controls.Add(btnSave);
        Controls.Add(btnRestoreBackup);
        Controls.Add(btnRuleTests);
        Controls.Add(btnSimulate);
        Controls.Add(btnCheckConflicts);
        Controls.Add(btnExportCsv);
        Controls.Add(btnImportCsv);
        Controls.Add(btnDelete);
        Controls.Add(btnEdit);
        Controls.Add(btnAdd);
        Controls.Add(gridRules);
        Controls.Add(lblFilterStatus);
        Controls.Add(btnDisableCategory);
        Controls.Add(btnEnableCategory);
        Controls.Add(btnClearFilters);
        Controls.Add(cmbCategoryFilter);
        Controls.Add(lblCategory);
        Controls.Add(txtSearch);
        Controls.Add(lblSearch);
        MinimumSize = new Size(960, 480);
        Name = "RuleEditorForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Edit rules";
        ((System.ComponentModel.ISupportInitialize)gridRules).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
