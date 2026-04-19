namespace MojiSafe_Converter.Forms;

partial class RuleSimulationForm
{
    private System.ComponentModel.IContainer components = null!;
    private TextBox txtInput = null!;
    private TextBox txtAfterString = null!;
    private TextBox txtAfterCharacter = null!;
    private TextBox txtAfterFallback = null!;
    private ComboBox cmbOutputEncoding = null!;
    private ComboBox cmbFallback = null!;
    private Button btnRun = null!;
    private Button btnClose = null!;
    private DataGridView gridLogs = null!;
    private Label lblStatus = null!;
    private Label lblInput = null!;
    private Label lblOutputEncoding = null!;
    private Label lblFallback = null!;
    private Label lblAfterString = null!;
    private Label lblAfterCharacter = null!;
    private Label lblAfterFallback = null!;
    private Label lblLogs = null!;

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
        txtInput = new TextBox();
        txtAfterString = new TextBox();
        txtAfterCharacter = new TextBox();
        txtAfterFallback = new TextBox();
        cmbOutputEncoding = new ComboBox();
        cmbFallback = new ComboBox();
        btnRun = new Button();
        btnClose = new Button();
        gridLogs = new DataGridView();
        lblStatus = new Label();
        lblInput = new Label();
        lblOutputEncoding = new Label();
        lblFallback = new Label();
        lblAfterString = new Label();
        lblAfterCharacter = new Label();
        lblAfterFallback = new Label();
        lblLogs = new Label();
        ((System.ComponentModel.ISupportInitialize)gridLogs).BeginInit();
        SuspendLayout();
        // 
        // labels
        // 
        lblInput.AutoSize = true;
        lblInput.Location = new Point(12, 16);
        lblInput.Text = "入力文字列";
        lblOutputEncoding.AutoSize = true;
        lblOutputEncoding.Location = new Point(12, 132);
        lblOutputEncoding.Text = "出力文字コード";
        lblFallback.AutoSize = true;
        lblFallback.Location = new Point(260, 132);
        lblFallback.Text = "未対応文字処理";
        lblAfterString.AutoSize = true;
        lblAfterString.Location = new Point(12, 174);
        lblAfterString.Text = "文字列置換後";
        lblAfterCharacter.AutoSize = true;
        lblAfterCharacter.Location = new Point(12, 278);
        lblAfterCharacter.Text = "1文字置換後";
        lblAfterFallback.AutoSize = true;
        lblAfterFallback.Location = new Point(12, 382);
        lblAfterFallback.Text = "フォールバック後";
        lblLogs.AutoSize = true;
        lblLogs.Location = new Point(12, 486);
        lblLogs.Text = "ログ";
        // 
        // input/output boxes
        // 
        txtInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtInput.Location = new Point(12, 38);
        txtInput.Multiline = true;
        txtInput.ScrollBars = ScrollBars.Vertical;
        txtInput.Size = new Size(860, 82);
        txtAfterString.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtAfterString.Location = new Point(12, 196);
        txtAfterString.Multiline = true;
        txtAfterString.ReadOnly = true;
        txtAfterString.ScrollBars = ScrollBars.Vertical;
        txtAfterString.Size = new Size(860, 70);
        txtAfterCharacter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtAfterCharacter.Location = new Point(12, 300);
        txtAfterCharacter.Multiline = true;
        txtAfterCharacter.ReadOnly = true;
        txtAfterCharacter.ScrollBars = ScrollBars.Vertical;
        txtAfterCharacter.Size = new Size(860, 70);
        txtAfterFallback.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtAfterFallback.Location = new Point(12, 404);
        txtAfterFallback.Multiline = true;
        txtAfterFallback.ReadOnly = true;
        txtAfterFallback.ScrollBars = ScrollBars.Vertical;
        txtAfterFallback.Size = new Size(860, 70);
        // 
        // combos/buttons
        // 
        cmbOutputEncoding.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbOutputEncoding.Location = new Point(112, 128);
        cmbOutputEncoding.Size = new Size(130, 23);
        cmbFallback.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFallback.Location = new Point(370, 128);
        cmbFallback.Size = new Size(120, 23);
        btnRun.Location = new Point(510, 126);
        btnRun.Size = new Size(100, 28);
        btnRun.Text = "実行";
        btnRun.Click += BtnRun_Click;
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.Location = new Point(786, 642);
        btnClose.Size = new Size(86, 32);
        btnClose.Text = "閉じる";
        btnClose.Click += BtnClose_Click;
        // 
        // gridLogs
        // 
        gridLogs.AllowUserToAddRows = false;
        gridLogs.AllowUserToDeleteRows = false;
        gridLogs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        gridLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridLogs.Location = new Point(12, 508);
        gridLogs.ReadOnly = true;
        gridLogs.RowHeadersWidth = 24;
        gridLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridLogs.Size = new Size(860, 122);
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.Location = new Point(12, 647);
        lblStatus.Size = new Size(760, 20);
        lblStatus.Text = "ログ: 0 件";
        // 
        // RuleSimulationForm
        // 
        AcceptButton = btnRun;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(884, 686);
        Controls.AddRange(new Control[] { lblInput, txtInput, lblOutputEncoding, cmbOutputEncoding, lblFallback, cmbFallback, btnRun, lblAfterString, txtAfterString, lblAfterCharacter, txtAfterCharacter, lblAfterFallback, txtAfterFallback, lblLogs, gridLogs, lblStatus, btnClose });
        MinimumSize = new Size(720, 560);
        Name = "RuleSimulationForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "ルール適用シミュレーター";
        ((System.ComponentModel.ISupportInitialize)gridLogs).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
