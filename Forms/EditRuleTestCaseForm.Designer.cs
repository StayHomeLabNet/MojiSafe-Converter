namespace MojiSafe_Converter.Forms;

partial class EditRuleTestCaseForm
{
    private System.ComponentModel.IContainer components = null!;
    private TextBox txtName = null!;
    private TextBox txtInput = null!;
    private TextBox txtExpected = null!;
    private ComboBox cmbOutputEncoding = null!;
    private ComboBox cmbFallback = null!;
    private CheckBox chkEnabled = null!;
    private Label lblName = null!;
    private Label lblInput = null!;
    private Label lblExpected = null!;
    private Label lblOutputEncoding = null!;
    private Label lblFallback = null!;
    private Button btnOk = null!;
    private Button btnCancel = null!;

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
        txtName = new TextBox();
        txtInput = new TextBox();
        txtExpected = new TextBox();
        cmbOutputEncoding = new ComboBox();
        cmbFallback = new ComboBox();
        chkEnabled = new CheckBox();
        lblName = new Label();
        lblInput = new Label();
        lblExpected = new Label();
        lblOutputEncoding = new Label();
        lblFallback = new Label();
        btnOk = new Button();
        btnCancel = new Button();
        SuspendLayout();
        lblName.AutoSize = true;
        lblName.Location = new Point(16, 20);
        lblInput.AutoSize = true;
        lblInput.Location = new Point(16, 58);
        lblExpected.AutoSize = true;
        lblExpected.Location = new Point(16, 162);
        lblOutputEncoding.AutoSize = true;
        lblOutputEncoding.Location = new Point(16, 266);
        lblFallback.AutoSize = true;
        lblFallback.Location = new Point(16, 304);
        txtName.Location = new Point(132, 16);
        txtName.Size = new Size(380, 23);
        txtInput.Location = new Point(132, 54);
        txtInput.Multiline = true;
        txtInput.ScrollBars = ScrollBars.Vertical;
        txtInput.Size = new Size(380, 92);
        txtExpected.Location = new Point(132, 158);
        txtExpected.Multiline = true;
        txtExpected.ScrollBars = ScrollBars.Vertical;
        txtExpected.Size = new Size(380, 92);
        cmbOutputEncoding.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbOutputEncoding.Location = new Point(132, 262);
        cmbOutputEncoding.Size = new Size(160, 23);
        cmbFallback.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFallback.Location = new Point(132, 300);
        cmbFallback.Size = new Size(160, 23);
        chkEnabled.AutoSize = true;
        chkEnabled.Location = new Point(132, 338);
        chkEnabled.Size = new Size(68, 19);
        chkEnabled.Text = "Enabled";
        btnOk.Location = new Point(334, 372);
        btnOk.Size = new Size(86, 30);
        btnOk.Click += BtnOk_Click;
        btnCancel.Location = new Point(426, 372);
        btnCancel.Size = new Size(86, 30);
        btnCancel.Click += BtnCancel_Click;
        ClientSize = new Size(530, 418);
        Controls.AddRange(new Control[] { lblName, txtName, lblInput, txtInput, lblExpected, txtExpected, lblOutputEncoding, cmbOutputEncoding, lblFallback, cmbFallback, chkEnabled, btnOk, btnCancel });
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "EditRuleTestCaseForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Rule test case";
        ResumeLayout(false);
        PerformLayout();
    }
}
