namespace MojiSafe_Converter.Forms;

partial class BatchAddRulesForm
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView gridDrafts = null!;
    private TextBox txtCategory = null!;
    private TextBox txtNote = null!;
    private CheckBox chkEnabled = null!;
    private CheckBox chkHideEmptyTargets = null!;
    private NumericUpDown nudPriority = null!;
    private Label lblCategory = null!;
    private Label lblNote = null!;
    private Label lblPriority = null!;
    private Button btnOk = null!;
    private Button btnCancel = null!;
    private Button btnSelectSuggested = null!;
    private Button btnSelectAll = null!;
    private Button btnClearSelection = null!;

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
        gridDrafts = new DataGridView();
        txtCategory = new TextBox();
        txtNote = new TextBox();
        chkEnabled = new CheckBox();
        chkHideEmptyTargets = new CheckBox();
        nudPriority = new NumericUpDown();
        lblCategory = new Label();
        lblNote = new Label();
        lblPriority = new Label();
        btnOk = new Button();
        btnCancel = new Button();
        btnSelectSuggested = new Button();
        btnSelectAll = new Button();
        btnClearSelection = new Button();
        var colSelected = new DataGridViewCheckBoxColumn();
        var colSourceDisplay = new DataGridViewTextBoxColumn();
        var colUnicodeCodePoint = new DataGridViewTextBoxColumn();
        var colTarget = new DataGridViewTextBoxColumn();
        var colCount = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)gridDrafts).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudPriority).BeginInit();
        SuspendLayout();
        // 
        // labels
        // 
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(16, 18);
        lblCategory.Text = "カテゴリ";
        lblNote.AutoSize = true;
        lblNote.Location = new Point(16, 54);
        lblNote.Text = "メモ";
        lblPriority.AutoSize = true;
        lblPriority.Location = new Point(440, 18);
        lblPriority.Text = "Priority";
        // 
        // txtCategory
        // 
        txtCategory.Location = new Point(88, 14);
        txtCategory.Name = "txtCategory";
        txtCategory.Size = new Size(320, 23);
        txtCategory.Text = "ユーザー追加";
        // 
        // txtNote
        // 
        txtNote.Location = new Point(88, 50);
        txtNote.Name = "txtNote";
        txtNote.Size = new Size(540, 23);
        txtNote.Text = "未対応一覧から一括追加";
        // 
        // chkEnabled
        // 
        chkEnabled.AutoSize = true;
        chkEnabled.Checked = true;
        chkEnabled.CheckState = CheckState.Checked;
        chkEnabled.Location = new Point(560, 17);
        chkEnabled.Name = "chkEnabled";
        chkEnabled.Size = new Size(50, 19);
        chkEnabled.Text = "有効";
        // 
        // chkHideEmptyTargets
        // 
        chkHideEmptyTargets.AutoSize = true;
        chkHideEmptyTargets.Location = new Point(16, 84);
        chkHideEmptyTargets.Name = "chkHideEmptyTargets";
        chkHideEmptyTargets.Size = new Size(146, 19);
        chkHideEmptyTargets.Text = "候補なしだけ非表示";
        chkHideEmptyTargets.CheckedChanged += ChkHideEmptyTargets_CheckedChanged;
        // 
        // btnSelectSuggested
        // 
        btnSelectSuggested.Location = new Point(176, 80);
        btnSelectSuggested.Name = "btnSelectSuggested";
        btnSelectSuggested.Size = new Size(170, 27);
        btnSelectSuggested.Text = "候補ありだけ一括選択";
        btnSelectSuggested.Click += BtnSelectSuggested_Click;
        // 
        // btnSelectAll
        // 
        btnSelectAll.Location = new Point(352, 80);
        btnSelectAll.Name = "btnSelectAll";
        btnSelectAll.Size = new Size(110, 27);
        btnSelectAll.Text = "すべて選択";
        btnSelectAll.Click += BtnSelectAll_Click;
        // 
        // btnClearSelection
        // 
        btnClearSelection.Location = new Point(468, 80);
        btnClearSelection.Name = "btnClearSelection";
        btnClearSelection.Size = new Size(110, 27);
        btnClearSelection.Text = "すべて解除";
        btnClearSelection.Click += BtnClearSelection_Click;
        // 
        // nudPriority
        // 
        nudPriority.Location = new Point(496, 14);
        nudPriority.Maximum = 10000;
        nudPriority.Minimum = -10000;
        nudPriority.Name = "nudPriority";
        nudPriority.Size = new Size(58, 23);
        nudPriority.Value = 100;
        // 
        // gridDrafts
        // 
        gridDrafts.AllowUserToAddRows = false;
        gridDrafts.AllowUserToDeleteRows = false;
        gridDrafts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridDrafts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridDrafts.Columns.AddRange(new DataGridViewColumn[] { colSelected, colSourceDisplay, colUnicodeCodePoint, colTarget, colCount });
        gridDrafts.Location = new Point(16, 112);
        gridDrafts.Name = "gridDrafts";
        gridDrafts.RowHeadersWidth = 24;
        gridDrafts.Size = new Size(612, 246);
        // 
        // colSelected
        // 
        colSelected.DataPropertyName = "IsSelected";
        colSelected.HeaderText = "Add";
        colSelected.Name = "colSelected";
        colSelected.Width = 48;
        // 
        // colSourceDisplay
        // 
        colSourceDisplay.DataPropertyName = "SourceDisplay";
        colSourceDisplay.HeaderText = "Character";
        colSourceDisplay.Name = "colSourceDisplay";
        colSourceDisplay.ReadOnly = true;
        colSourceDisplay.Width = 110;
        // 
        // colUnicodeCodePoint
        // 
        colUnicodeCodePoint.DataPropertyName = "UnicodeCodePoint";
        colUnicodeCodePoint.HeaderText = "UnicodeCodePoint";
        colUnicodeCodePoint.Name = "colUnicodeCodePoint";
        colUnicodeCodePoint.ReadOnly = true;
        colUnicodeCodePoint.Width = 150;
        // 
        // colTarget
        // 
        colTarget.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colTarget.DataPropertyName = "Target";
        colTarget.HeaderText = "Target";
        colTarget.Name = "colTarget";
        // 
        // colCount
        // 
        colCount.DataPropertyName = "Count";
        colCount.HeaderText = "Count";
        colCount.Name = "colCount";
        colCount.ReadOnly = true;
        colCount.Width = 70;
        // 
        // buttons
        // 
        btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnOk.Location = new Point(450, 374);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(86, 30);
        btnOk.Text = "追加";
        btnOk.Click += BtnOk_Click;
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.Location = new Point(542, 374);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(86, 30);
        btnCancel.Text = "キャンセル";
        btnCancel.Click += BtnCancel_Click;
        // 
        // BatchAddRulesForm
        // 
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(644, 420);
        Controls.AddRange(new Control[] { lblCategory, txtCategory, lblPriority, nudPriority, chkEnabled, chkHideEmptyTargets, btnSelectSuggested, btnSelectAll, btnClearSelection, lblNote, txtNote, gridDrafts, btnOk, btnCancel });
        MinimumSize = new Size(620, 380);
        Name = "BatchAddRulesForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "未対応文字の一括ルール追加";
        ((System.ComponentModel.ISupportInitialize)gridDrafts).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudPriority).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
