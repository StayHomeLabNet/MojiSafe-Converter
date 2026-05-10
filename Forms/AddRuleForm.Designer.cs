namespace MojiSafe_Converter.Forms;

partial class AddRuleForm
{
    private System.ComponentModel.IContainer components = null!;
    protected TextBox txtSource = null!;
    protected TextBox txtTarget = null!;
    protected TextBox txtCategory = null!;
    protected TextBox txtNote = null!;
    protected CheckBox chkEnabled = null!;
    protected ComboBox cmbRuleType = null!;
    protected ComboBox cmbMatchType = null!;
    protected NumericUpDown nudPriority = null!;
    protected Label lblSource = null!;
    protected Label lblTarget = null!;
    protected Label lblCategory = null!;
    protected Label lblNote = null!;
    protected Label lblRuleType = null!;
    protected Label lblMatchType = null!;
    protected Label lblPriority = null!;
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
        txtSource = new TextBox();
        txtTarget = new TextBox();
        txtCategory = new TextBox();
        txtNote = new TextBox();
        chkEnabled = new CheckBox();
        cmbRuleType = new ComboBox();
        cmbMatchType = new ComboBox();
        nudPriority = new NumericUpDown();
        btnOk = new Button();
        btnCancel = new Button();
        lblSource = new Label();
        lblTarget = new Label();
        lblCategory = new Label();
        lblNote = new Label();
        lblRuleType = new Label();
        lblMatchType = new Label();
        lblPriority = new Label();
        ((System.ComponentModel.ISupportInitialize)nudPriority).BeginInit();
        SuspendLayout();
        // 
        // labels
        // 
        lblSource.AutoSize = true;
        lblSource.Location = new Point(16, 20);
        lblSource.Text = "元文字 / 元文字列";
        lblTarget.AutoSize = true;
        lblTarget.Location = new Point(16, 58);
        lblTarget.Text = "置換先";
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(16, 96);
        lblCategory.Text = "カテゴリ";
        lblNote.AutoSize = true;
        lblNote.Location = new Point(16, 134);
        lblNote.Text = "メモ";
        lblRuleType.AutoSize = true;
        lblRuleType.Location = new Point(16, 212);
        lblRuleType.Text = "RuleType";
        lblMatchType.AutoSize = true;
        lblMatchType.Location = new Point(16, 250);
        lblMatchType.Text = "MatchType";
        lblPriority.AutoSize = true;
        lblPriority.Location = new Point(16, 288);
        lblPriority.Text = "Priority";
        // 
        // txtSource
        // 
        txtSource.Location = new Point(140, 16);
        txtSource.Name = "txtSource";
        txtSource.Size = new Size(380, 23);
        // 
        // txtTarget
        // 
        txtTarget.Location = new Point(140, 54);
        txtTarget.Name = "txtTarget";
        txtTarget.Size = new Size(380, 23);
        // 
        // txtCategory
        // 
        txtCategory.Location = new Point(140, 92);
        txtCategory.Name = "txtCategory";
        txtCategory.Size = new Size(380, 23);
        // 
        // txtNote
        // 
        txtNote.Location = new Point(140, 130);
        txtNote.Multiline = true;
        txtNote.Name = "txtNote";
        txtNote.Size = new Size(380, 62);
        // 
        // chkEnabled
        // 
        chkEnabled.AutoSize = true;
        chkEnabled.Location = new Point(140, 326);
        chkEnabled.Name = "chkEnabled";
        chkEnabled.Size = new Size(50, 19);
        chkEnabled.Text = "有効";
        chkEnabled.UseVisualStyleBackColor = true;
        // 
        // cmbRuleType
        // 
        cmbRuleType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRuleType.Items.AddRange(new object[] { "Character", "String", "Regex" });
        cmbRuleType.Location = new Point(140, 208);
        cmbRuleType.Name = "cmbRuleType";
        cmbRuleType.Size = new Size(160, 23);
        cmbRuleType.SelectedIndexChanged += CmbRuleType_SelectedIndexChanged;
        // 
        // cmbMatchType
        // 
        cmbMatchType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMatchType.Items.AddRange(new object[] { "Contains", "Exact" });
        cmbMatchType.Location = new Point(140, 246);
        cmbMatchType.Name = "cmbMatchType";
        cmbMatchType.Size = new Size(160, 23);
        // 
        // nudPriority
        // 
        nudPriority.Location = new Point(140, 284);
        nudPriority.Maximum = 100000;
        nudPriority.Minimum = -100000;
        nudPriority.Name = "nudPriority";
        nudPriority.Size = new Size(160, 23);
        // 
        // btnOk
        // 
        btnOk.Location = new Point(342, 356);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(86, 30);
        btnOk.Text = "OK";
        btnOk.UseVisualStyleBackColor = true;
        btnOk.Click += BtnOk_Click;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(434, 356);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(86, 30);
        btnCancel.Text = "キャンセル";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += BtnCancel_Click;
        // 
        // AddRuleForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(540, 402);
        Controls.AddRange(new Control[] { lblSource, txtSource, lblTarget, txtTarget, lblCategory, txtCategory, lblNote, txtNote, lblRuleType, cmbRuleType, lblMatchType, cmbMatchType, lblPriority, nudPriority, chkEnabled, btnOk, btnCancel });
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AddRuleForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "ルール追加";
        ((System.ComponentModel.ISupportInitialize)nudPriority).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
