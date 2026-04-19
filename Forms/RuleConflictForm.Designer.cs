namespace MojiSafe_Converter.Forms;

partial class RuleConflictForm
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView gridConflicts = null!;
    private Label lblSummary = null!;
    private Button btnClose = null!;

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
        gridConflicts = new DataGridView();
        lblSummary = new Label();
        btnClose = new Button();
        ((System.ComponentModel.ISupportInitialize)gridConflicts).BeginInit();
        SuspendLayout();
        // 
        // lblSummary
        // 
        lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSummary.Location = new Point(12, 12);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(960, 24);
        lblSummary.Text = "衝突候補";
        lblSummary.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // gridConflicts
        // 
        gridConflicts.AllowUserToAddRows = false;
        gridConflicts.AllowUserToDeleteRows = false;
        gridConflicts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridConflicts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        gridConflicts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridConflicts.Location = new Point(12, 44);
        gridConflicts.Name = "gridConflicts";
        gridConflicts.ReadOnly = true;
        gridConflicts.RowHeadersWidth = 24;
        gridConflicts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridConflicts.Size = new Size(960, 456);
        // 
        // btnClose
        // 
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.Location = new Point(882, 516);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(90, 32);
        btnClose.Text = "閉じる";
        btnClose.UseVisualStyleBackColor = true;
        btnClose.Click += BtnClose_Click;
        // 
        // RuleConflictForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 561);
        Controls.AddRange(new Control[] { lblSummary, gridConflicts, btnClose });
        MinimumSize = new Size(860, 480);
        Name = "RuleConflictForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "ルール衝突チェック";
        ((System.ComponentModel.ISupportInitialize)gridConflicts).EndInit();
        ResumeLayout(false);
    }
}
