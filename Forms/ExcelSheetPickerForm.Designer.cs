namespace MojiSafe_Converter.Forms;

partial class ExcelSheetPickerForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblMessage = null!;
    private ListBox lstSheets = null!;
    private Button btnOk = null!;
    private Button btnCancel = null!;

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
        lblMessage = new Label();
        lstSheets = new ListBox();
        btnOk = new Button();
        btnCancel = new Button();
        SuspendLayout();
        //
        // lblMessage
        //
        lblMessage.AutoSize = true;
        lblMessage.Location = new Point(12, 12);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(67, 15);
        lblMessage.Text = "Select sheet";
        //
        // lstSheets
        //
        lstSheets.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstSheets.FormattingEnabled = true;
        lstSheets.ItemHeight = 15;
        lstSheets.Location = new Point(12, 36);
        lstSheets.Name = "lstSheets";
        lstSheets.Size = new Size(360, 184);
        lstSheets.DoubleClick += LstSheets_DoubleClick;
        //
        // btnOk
        //
        btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnOk.Location = new Point(216, 232);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(75, 30);
        btnOk.Text = "OK";
        btnOk.Click += BtnOk_Click;
        //
        // btnCancel
        //
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(297, 232);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(75, 30);
        btnCancel.Text = "Cancel";
        //
        // ExcelSheetPickerForm
        //
        AcceptButton = btnOk;
        CancelButton = btnCancel;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(384, 274);
        Controls.Add(btnCancel);
        Controls.Add(btnOk);
        Controls.Add(lstSheets);
        Controls.Add(lblMessage);
        MinimumSize = new Size(360, 280);
        Name = "ExcelSheetPickerForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sheet";
        ResumeLayout(false);
        PerformLayout();
    }
}
