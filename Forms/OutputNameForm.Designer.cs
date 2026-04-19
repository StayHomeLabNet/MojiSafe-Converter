namespace MojiSafe_Converter.Forms;

partial class OutputNameForm
{
    private System.ComponentModel.IContainer components = null!;
    private TextBox txtOutputName = null!;
    private ComboBox cmbPresets = null!;
    private Button btnUsePreset = null!;
    private Button btnSavePreset = null!;
    private Button btnDeletePreset = null!;
    private Button btnSetDefaultPreset = null!;
    private Button btnMovePresetUp = null!;
    private Button btnMovePresetDown = null!;
    private Button btnOk = null!;
    private Button btnCancel = null!;
    private Label lblName = null!;
    private Label lblPreset = null!;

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
        txtOutputName = new TextBox();
        cmbPresets = new ComboBox();
        btnUsePreset = new Button();
        btnSavePreset = new Button();
        btnDeletePreset = new Button();
        btnSetDefaultPreset = new Button();
        btnMovePresetUp = new Button();
        btnMovePresetDown = new Button();
        btnOk = new Button();
        btnCancel = new Button();
        lblName = new Label();
        lblPreset = new Label();
        SuspendLayout();
        // 
        // labels
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(16, 20);
        lblName.Text = "出力ファイル名（拡張子なし）";
        lblPreset.AutoSize = true;
        lblPreset.Location = new Point(16, 64);
        lblPreset.Text = "プリセット";
        // 
        // txtOutputName
        // 
        txtOutputName.Location = new Point(230, 16);
        txtOutputName.Name = "txtOutputName";
        txtOutputName.Size = new Size(370, 23);
        // 
        // cmbPresets
        // 
        cmbPresets.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPresets.Location = new Point(230, 60);
        cmbPresets.Name = "cmbPresets";
        cmbPresets.Size = new Size(240, 23);
        // 
        // btnUsePreset
        // 
        btnUsePreset.Location = new Point(486, 58);
        btnUsePreset.Name = "btnUsePreset";
        btnUsePreset.Size = new Size(114, 27);
        btnUsePreset.Text = "プリセット使用";
        btnUsePreset.Click += BtnUsePreset_Click;
        // 
        // btnSavePreset
        // 
        btnSavePreset.Location = new Point(230, 98);
        btnSavePreset.Name = "btnSavePreset";
        btnSavePreset.Size = new Size(132, 30);
        btnSavePreset.Text = "プリセット保存";
        btnSavePreset.Click += BtnSavePreset_Click;
        // 
        // btnDeletePreset
        // 
        btnDeletePreset.Location = new Point(368, 98);
        btnDeletePreset.Name = "btnDeletePreset";
        btnDeletePreset.Size = new Size(132, 30);
        btnDeletePreset.Text = "プリセット削除";
        btnDeletePreset.Click += BtnDeletePreset_Click;
        // 
        // btnSetDefaultPreset
        // 
        btnSetDefaultPreset.Location = new Point(230, 136);
        btnSetDefaultPreset.Name = "btnSetDefaultPreset";
        btnSetDefaultPreset.Size = new Size(132, 30);
        btnSetDefaultPreset.Text = "既定にする";
        btnSetDefaultPreset.Click += BtnSetDefaultPreset_Click;
        // 
        // btnMovePresetUp
        // 
        btnMovePresetUp.Location = new Point(368, 136);
        btnMovePresetUp.Name = "btnMovePresetUp";
        btnMovePresetUp.Size = new Size(64, 30);
        btnMovePresetUp.Text = "上へ";
        btnMovePresetUp.Click += BtnMovePresetUp_Click;
        // 
        // btnMovePresetDown
        // 
        btnMovePresetDown.Location = new Point(438, 136);
        btnMovePresetDown.Name = "btnMovePresetDown";
        btnMovePresetDown.Size = new Size(64, 30);
        btnMovePresetDown.Text = "下へ";
        btnMovePresetDown.Click += BtnMovePresetDown_Click;
        // 
        // btnOk
        // 
        btnOk.Location = new Point(422, 192);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(86, 30);
        btnOk.Text = "OK";
        btnOk.Click += BtnOk_Click;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(514, 192);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(86, 30);
        btnCancel.Text = "キャンセル";
        btnCancel.Click += BtnCancel_Click;
        // 
        // OutputNameForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(620, 238);
        Controls.AddRange(new Control[] { lblName, txtOutputName, lblPreset, cmbPresets, btnUsePreset, btnSavePreset, btnDeletePreset, btnSetDefaultPreset, btnMovePresetUp, btnMovePresetDown, btnOk, btnCancel });
        AcceptButton = btnOk;
        CancelButton = btnCancel;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "OutputNameForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "出力名変更";
        ResumeLayout(false);
        PerformLayout();
    }
}
