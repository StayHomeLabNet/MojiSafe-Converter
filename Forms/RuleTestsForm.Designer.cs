namespace MojiSafe_Converter.Forms;

partial class RuleTestsForm
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView gridCases = null!;
    private DataGridView gridResults = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnSimulate = null!;
    private Button btnDelete = null!;
    private Button btnRunAll = null!;
    private Button btnInspectFailure = null!;
    private Button btnSave = null!;
    private Button btnClose = null!;
    private Label lblCases = null!;
    private Label lblResults = null!;
    private Label lblStatus = null!;
    private CheckBox chkFailuresOnly = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        gridCases = new DataGridView();
        gridResults = new DataGridView();
        btnAdd = new Button();
        btnEdit = new Button();
        btnSimulate = new Button();
        btnDelete = new Button();
        btnRunAll = new Button();
        btnInspectFailure = new Button();
        btnSave = new Button();
        btnClose = new Button();
        lblCases = new Label();
        lblResults = new Label();
        lblStatus = new Label();
        chkFailuresOnly = new CheckBox();
        ((System.ComponentModel.ISupportInitialize)gridCases).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        SuspendLayout();
        // 
        // labels
        // 
        lblCases.AutoSize = true;
        lblCases.Location = new Point(12, 14);
        lblCases.Name = "lblCases";
        lblCases.Size = new Size(64, 15);
        lblCases.TabIndex = 0;
        lblCases.Text = "Test cases";
        lblResults.AutoSize = true;
        lblResults.Location = new Point(12, 298);
        lblResults.Name = "lblResults";
        lblResults.Size = new Size(43, 15);
        lblResults.TabIndex = 7;
        lblResults.Text = "Results";
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.Location = new Point(12, 600);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(860, 20);
        lblStatus.TabIndex = 12;
        lblStatus.Text = "Tests: 0 / PASS 0 / FAIL 0";
        // 
        // chkFailuresOnly
        // 
        chkFailuresOnly.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        chkFailuresOnly.AutoSize = true;
        chkFailuresOnly.Location = new Point(733, 298);
        chkFailuresOnly.Name = "chkFailuresOnly";
        chkFailuresOnly.Size = new Size(139, 19);
        chkFailuresOnly.TabIndex = 8;
        chkFailuresOnly.Text = "Show failed results only";
        chkFailuresOnly.UseVisualStyleBackColor = true;
        chkFailuresOnly.CheckedChanged += ChkFailuresOnly_CheckedChanged;
        // 
        // gridCases
        // 
        gridCases.AllowUserToAddRows = false;
        gridCases.AllowUserToDeleteRows = false;
        gridCases.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        gridCases.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        gridCases.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridCases.Location = new Point(12, 36);
        gridCases.MultiSelect = false;
        gridCases.Name = "gridCases";
        gridCases.RowHeadersWidth = 24;
        gridCases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridCases.Size = new Size(860, 220);
        gridCases.TabIndex = 1;
        // 
        // gridResults
        // 
        gridResults.AllowUserToAddRows = false;
        gridResults.AllowUserToDeleteRows = false;
        gridResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridResults.Location = new Point(12, 320);
        gridResults.MultiSelect = false;
        gridResults.Name = "gridResults";
        gridResults.ReadOnly = true;
        gridResults.RowHeadersWidth = 24;
        gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridResults.Size = new Size(860, 262);
        gridResults.TabIndex = 9;
        gridResults.CellDoubleClick += GridResults_CellDoubleClick;
        // 
        // buttons
        // 
        btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdd.Location = new Point(314, 262);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(86, 30);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEdit.Location = new Point(406, 262);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(86, 30);
        btnEdit.TabIndex = 3;
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = true;
        btnEdit.Click += BtnEdit_Click;
        btnSimulate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSimulate.Location = new Point(498, 262);
        btnSimulate.Name = "btnSimulate";
        btnSimulate.Size = new Size(86, 30);
        btnSimulate.TabIndex = 4;
        btnSimulate.Text = "Simulator";
        btnSimulate.UseVisualStyleBackColor = true;
        btnSimulate.Click += BtnSimulate_Click;
        btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDelete.Location = new Point(590, 262);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(86, 30);
        btnDelete.TabIndex = 5;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += BtnDelete_Click;
        btnRunAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRunAll.Location = new Point(682, 262);
        btnRunAll.Name = "btnRunAll";
        btnRunAll.Size = new Size(190, 30);
        btnRunAll.TabIndex = 6;
        btnRunAll.Text = "Run all";
        btnRunAll.UseVisualStyleBackColor = true;
        btnRunAll.Click += BtnRunAll_Click;
        btnInspectFailure.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnInspectFailure.Location = new Point(12, 594);
        btnInspectFailure.Name = "btnInspectFailure";
        btnInspectFailure.Size = new Size(150, 30);
        btnInspectFailure.TabIndex = 10;
        btnInspectFailure.Text = "Inspect failed result";
        btnInspectFailure.UseVisualStyleBackColor = true;
        btnInspectFailure.Click += BtnInspectFailure_Click;
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSave.Location = new Point(690, 594);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(86, 30);
        btnSave.TabIndex = 11;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += BtnSave_Click;
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.Location = new Point(786, 594);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(86, 30);
        btnClose.TabIndex = 12;
        btnClose.Text = "Close";
        btnClose.UseVisualStyleBackColor = true;
        btnClose.Click += BtnClose_Click;
        // 
        // RuleTestsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(884, 636);
        Controls.Add(lblCases);
        Controls.Add(gridCases);
        Controls.Add(btnAdd);
        Controls.Add(btnEdit);
        Controls.Add(btnSimulate);
        Controls.Add(btnDelete);
        Controls.Add(btnRunAll);
        Controls.Add(lblResults);
        Controls.Add(chkFailuresOnly);
        Controls.Add(gridResults);
        Controls.Add(lblStatus);
        Controls.Add(btnInspectFailure);
        Controls.Add(btnSave);
        Controls.Add(btnClose);
        MinimumSize = new Size(760, 560);
        Name = "RuleTestsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Rule tests";
        ((System.ComponentModel.ISupportInitialize)gridCases).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
