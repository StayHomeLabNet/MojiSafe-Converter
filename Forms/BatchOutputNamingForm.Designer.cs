namespace MojiSafe_Converter.Forms;

partial class BatchOutputNamingForm
{
    private System.ComponentModel.IContainer components = null!;
    private ComboBox cmbPattern = null!;
    private ComboBox cmbPreset = null!;
    private Label lblPattern = null!;
    private Label lblPreset = null!;
    private Label lblHelp = null!;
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
        components = new System.ComponentModel.Container();
        cmbPattern = new ComboBox();
        cmbPreset = new ComboBox();
        lblPattern = new Label();
        lblPreset = new Label();
        lblHelp = new Label();
        btnOk = new Button();
        btnCancel = new Button();
        SuspendLayout();
        // 
        // labels
        // 
        lblPattern.AutoSize = true;
        lblPattern.Location = new Point(16, 20);
        lblPattern.Text = "命名ルール";
        lblPreset.AutoSize = true;
        lblPreset.Location = new Point(16, 62);
        lblPreset.Text = "プリセット";
        lblHelp.AutoSize = true;
        lblHelp.Location = new Point(132, 94);
        lblHelp.Text = "使用可能: {name} 元ファイル名, {ext} 拡張子, {preset} 出力名プリセット, {yyyyMMdd}, {yyyyMMdd_HHmmss}";
        // 
        // cmbPattern
        // 
        cmbPattern.FormattingEnabled = true;
        cmbPattern.Items.AddRange(new object[]
        {
            "{name}_converted{ext}",
            "{preset}_{name}{ext}",
            "{name}_{yyyyMMdd}{ext}",
            "{name}{ext}",
            "{preset}{ext}"
        });
        cmbPattern.Location = new Point(132, 16);
        cmbPattern.Name = "cmbPattern";
        cmbPattern.Size = new Size(520, 23);
        // 
        // cmbPreset
        // 
        cmbPreset.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPreset.Location = new Point(132, 58);
        cmbPreset.Name = "cmbPreset";
        cmbPreset.Size = new Size(240, 23);
        // 
        // buttons
        // 
        btnOk.Location = new Point(466, 132);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(86, 30);
        btnOk.Text = "OK";
        btnOk.Click += BtnOk_Click;
        btnCancel.Location = new Point(566, 132);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(86, 30);
        btnCancel.Text = "キャンセル";
        btnCancel.Click += BtnCancel_Click;
        // 
        // BatchOutputNamingForm
        // 
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(668, 178);
        Controls.AddRange(new Control[] { lblPattern, cmbPattern, lblPreset, cmbPreset, lblHelp, btnOk, btnCancel });
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "BatchOutputNamingForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "一括処理の出力名";
        ResumeLayout(false);
        PerformLayout();
    }
}
