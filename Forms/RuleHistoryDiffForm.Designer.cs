namespace MojiSafe_Converter.Forms;

partial class RuleHistoryDiffForm
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView gridDiff = null!;
    private Label lblStatus = null!;
    private Button btnClose = null!;
    private DataGridViewTextBoxColumn colChangeType = null!;
    private DataGridViewTextBoxColumn colSource = null!;
    private DataGridViewTextBoxColumn colOldTarget = null!;
    private DataGridViewTextBoxColumn colNewTarget = null!;
    private DataGridViewTextBoxColumn colRuleType = null!;
    private DataGridViewTextBoxColumn colMatchType = null!;
    private DataGridViewTextBoxColumn colCategory = null!;
    private DataGridViewTextBoxColumn colOldPriority = null!;
    private DataGridViewTextBoxColumn colNewPriority = null!;
    private DataGridViewCheckBoxColumn colOldEnabled = null!;
    private DataGridViewCheckBoxColumn colNewEnabled = null!;
    private DataGridViewTextBoxColumn colNote = null!;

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
        gridDiff = new DataGridView();
        lblStatus = new Label();
        btnClose = new Button();
        colChangeType = new DataGridViewTextBoxColumn();
        colSource = new DataGridViewTextBoxColumn();
        colOldTarget = new DataGridViewTextBoxColumn();
        colNewTarget = new DataGridViewTextBoxColumn();
        colRuleType = new DataGridViewTextBoxColumn();
        colMatchType = new DataGridViewTextBoxColumn();
        colCategory = new DataGridViewTextBoxColumn();
        colOldPriority = new DataGridViewTextBoxColumn();
        colNewPriority = new DataGridViewTextBoxColumn();
        colOldEnabled = new DataGridViewCheckBoxColumn();
        colNewEnabled = new DataGridViewCheckBoxColumn();
        colNote = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)gridDiff).BeginInit();
        SuspendLayout();
        // 
        // gridDiff
        // 
        gridDiff.AllowUserToAddRows = false;
        gridDiff.AllowUserToDeleteRows = false;
        gridDiff.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridDiff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        gridDiff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridDiff.Columns.AddRange(new DataGridViewColumn[] { colChangeType, colSource, colOldTarget, colNewTarget, colRuleType, colMatchType, colCategory, colOldPriority, colNewPriority, colOldEnabled, colNewEnabled, colNote });
        gridDiff.Location = new Point(12, 12);
        gridDiff.Name = "gridDiff";
        gridDiff.ReadOnly = true;
        gridDiff.RowHeadersWidth = 24;
        gridDiff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridDiff.Size = new Size(1060, 486);
        // 
        // columns
        // 
        colChangeType.DataPropertyName = "ChangeType";
        colChangeType.HeaderText = "変更";
        colChangeType.Name = "colChangeType";
        colChangeType.ReadOnly = true;
        colChangeType.Width = 60;
        colSource.DataPropertyName = "Source";
        colSource.HeaderText = "Source";
        colSource.Name = "colSource";
        colSource.ReadOnly = true;
        colSource.Width = 70;
        colOldTarget.DataPropertyName = "OldTarget";
        colOldTarget.HeaderText = "変更前Target";
        colOldTarget.Name = "colOldTarget";
        colOldTarget.ReadOnly = true;
        colOldTarget.Width = 105;
        colNewTarget.DataPropertyName = "NewTarget";
        colNewTarget.HeaderText = "変更後Target";
        colNewTarget.Name = "colNewTarget";
        colNewTarget.ReadOnly = true;
        colNewTarget.Width = 105;
        colRuleType.DataPropertyName = "RuleType";
        colRuleType.HeaderText = "RuleType";
        colRuleType.Name = "colRuleType";
        colRuleType.ReadOnly = true;
        colRuleType.Width = 82;
        colMatchType.DataPropertyName = "MatchType";
        colMatchType.HeaderText = "MatchType";
        colMatchType.Name = "colMatchType";
        colMatchType.ReadOnly = true;
        colMatchType.Width = 90;
        colCategory.DataPropertyName = "Category";
        colCategory.HeaderText = "Category";
        colCategory.Name = "colCategory";
        colCategory.ReadOnly = true;
        colCategory.Width = 83;
        colOldPriority.DataPropertyName = "OldPriority";
        colOldPriority.HeaderText = "旧Priority";
        colOldPriority.Name = "colOldPriority";
        colOldPriority.ReadOnly = true;
        colOldPriority.Width = 80;
        colNewPriority.DataPropertyName = "NewPriority";
        colNewPriority.HeaderText = "新Priority";
        colNewPriority.Name = "colNewPriority";
        colNewPriority.ReadOnly = true;
        colNewPriority.Width = 80;
        colOldEnabled.DataPropertyName = "OldEnabled";
        colOldEnabled.HeaderText = "旧Enabled";
        colOldEnabled.Name = "colOldEnabled";
        colOldEnabled.ReadOnly = true;
        colOldEnabled.Width = 72;
        colNewEnabled.DataPropertyName = "NewEnabled";
        colNewEnabled.HeaderText = "新Enabled";
        colNewEnabled.Name = "colNewEnabled";
        colNewEnabled.ReadOnly = true;
        colNewEnabled.Width = 72;
        colNote.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colNote.DataPropertyName = "Note";
        colNote.HeaderText = "Note";
        colNote.Name = "colNote";
        colNote.ReadOnly = true;
        // 
        // lblStatus
        // 
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.Location = new Point(12, 512);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(964, 24);
        lblStatus.Text = "差分: 0 件";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnClose
        // 
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.Location = new Point(986, 508);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(86, 32);
        btnClose.Text = "閉じる";
        btnClose.Click += BtnClose_Click;
        // 
        // RuleHistoryDiffForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1084, 551);
        Controls.AddRange(new Control[] { gridDiff, lblStatus, btnClose });
        MinimumSize = new Size(900, 460);
        Name = "RuleHistoryDiffForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "辞書変更履歴";
        ((System.ComponentModel.ISupportInitialize)gridDiff).EndInit();
        ResumeLayout(false);
    }
}
