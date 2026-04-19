namespace MojiSafe_Converter.Forms;

partial class BackupHistoryForm
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView gridHistory = null!;
    private Button btnRestoreDictionary = null!;
    private Button btnRestoreSettings = null!;
    private Button btnCompareDictionary = null!;
    private Button btnOpenLocation = null!;
    private Button btnClose = null!;
    private Label lblStatus = null!;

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
        gridHistory = new DataGridView();
        btnRestoreDictionary = new Button();
        btnRestoreSettings = new Button();
        btnCompareDictionary = new Button();
        btnOpenLocation = new Button();
        btnClose = new Button();
        lblStatus = new Label();
        var colBackupType = new DataGridViewTextBoxColumn();
        var colCreatedAt = new DataGridViewTextBoxColumn();
        var colTarget = new DataGridViewTextBoxColumn();
        var colItemCount = new DataGridViewTextBoxColumn();
        var colPath = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)gridHistory).BeginInit();
        SuspendLayout();
        // 
        // gridHistory
        // 
        gridHistory.AllowUserToAddRows = false;
        gridHistory.AllowUserToDeleteRows = false;
        gridHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridHistory.Columns.AddRange(new DataGridViewColumn[] { colBackupType, colCreatedAt, colTarget, colItemCount, colPath });
        gridHistory.Location = new Point(12, 12);
        gridHistory.MultiSelect = true;
        gridHistory.Name = "gridHistory";
        gridHistory.ReadOnly = true;
        gridHistory.RowHeadersWidth = 24;
        gridHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridHistory.Size = new Size(860, 386);
        // 
        // columns
        // 
        colBackupType.DataPropertyName = "BackupType";
        colBackupType.HeaderText = "種類";
        colBackupType.Name = "colBackupType";
        colBackupType.ReadOnly = true;
        colBackupType.Width = 140;
        colCreatedAt.DataPropertyName = "CreatedAt";
        colCreatedAt.HeaderText = "日時";
        colCreatedAt.Name = "colCreatedAt";
        colCreatedAt.ReadOnly = true;
        colCreatedAt.Width = 150;
        colTarget.DataPropertyName = "Target";
        colTarget.HeaderText = "対象";
        colTarget.Name = "colTarget";
        colTarget.ReadOnly = true;
        colTarget.Width = 220;
        colItemCount.DataPropertyName = "ItemCount";
        colItemCount.HeaderText = "件数";
        colItemCount.Name = "colItemCount";
        colItemCount.ReadOnly = true;
        colItemCount.Width = 60;
        colPath.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPath.DataPropertyName = "Path";
        colPath.HeaderText = "場所";
        colPath.Name = "colPath";
        colPath.ReadOnly = true;
        // 
        // buttons
        // 
        btnRestoreDictionary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRestoreDictionary.Location = new Point(12, 414);
        btnRestoreDictionary.Name = "btnRestoreDictionary";
        btnRestoreDictionary.Size = new Size(120, 32);
        btnRestoreDictionary.Text = "辞書復元";
        btnRestoreDictionary.Click += BtnRestoreDictionary_Click;
        btnRestoreSettings.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRestoreSettings.Location = new Point(138, 414);
        btnRestoreSettings.Name = "btnRestoreSettings";
        btnRestoreSettings.Size = new Size(120, 32);
        btnRestoreSettings.Text = "設定復元";
        btnRestoreSettings.Click += BtnRestoreSettings_Click;
        btnCompareDictionary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCompareDictionary.Location = new Point(264, 414);
        btnCompareDictionary.Name = "btnCompareDictionary";
        btnCompareDictionary.Size = new Size(120, 32);
        btnCompareDictionary.Text = "辞書差分";
        btnCompareDictionary.Click += BtnCompareDictionary_Click;
        btnOpenLocation.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOpenLocation.Location = new Point(390, 414);
        btnOpenLocation.Name = "btnOpenLocation";
        btnOpenLocation.Size = new Size(120, 32);
        btnOpenLocation.Text = "場所を開く";
        btnOpenLocation.Click += BtnOpenLocation_Click;
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.Location = new Point(786, 414);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(86, 32);
        btnClose.Text = "閉じる";
        btnClose.Click += BtnClose_Click;
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.Location = new Point(520, 421);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(250, 20);
        lblStatus.Text = "履歴: 0 件";
        lblStatus.TextAlign = ContentAlignment.MiddleRight;
        // 
        // BackupHistoryForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(884, 461);
        Controls.AddRange(new Control[] { gridHistory, btnRestoreDictionary, btnRestoreSettings, btnCompareDictionary, btnOpenLocation, lblStatus, btnClose });
        MinimumSize = new Size(760, 420);
        Name = "BackupHistoryForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "バックアップ履歴";
        ((System.ComponentModel.ISupportInitialize)gridHistory).EndInit();
        ResumeLayout(false);
    }
}
