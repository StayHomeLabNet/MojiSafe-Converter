using System.Windows.Forms;

namespace MojiSafe_Converter.Forms;

partial class CsvColumnRulesForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblHint = null!;
    private DataGridView gridRules = null!;
    private Button btnAdd = null!;
    private Button btnDelete = null!;
    private Button btnOk = null!;
    private Button btnCancel = null!;
    private DataGridViewTextBoxColumn colColumnNumber = null!;
    private DataGridViewCheckBoxColumn colDisableRuleReplacement = null!;
    private DataGridViewTextBoxColumn colAllowedCategories = null!;
    private DataGridViewComboBoxColumn colFallbackMode = null!;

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
        lblHint = new Label();
        gridRules = new DataGridView();
        colColumnNumber = new DataGridViewTextBoxColumn();
        colDisableRuleReplacement = new DataGridViewCheckBoxColumn();
        colAllowedCategories = new DataGridViewTextBoxColumn();
        colFallbackMode = new DataGridViewComboBoxColumn();
        btnAdd = new Button();
        btnDelete = new Button();
        btnOk = new Button();
        btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)gridRules).BeginInit();
        SuspendLayout();
        // 
        // lblHint
        // 
        lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblHint.Location = new Point(12, 12);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(760, 36);
        lblHint.Text = "1-based columns. Categories are comma-separated.";
        // 
        // gridRules
        // 
        gridRules.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridRules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridRules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRules.Columns.AddRange(new DataGridViewColumn[] { colColumnNumber, colDisableRuleReplacement, colAllowedCategories, colFallbackMode });
        gridRules.Location = new Point(12, 52);
        gridRules.Name = "gridRules";
        gridRules.RowHeadersWidth = 24;
        gridRules.Size = new Size(760, 328);
        // 
        // colColumnNumber
        // 
        colColumnNumber.DataPropertyName = "ColumnNumber";
        colColumnNumber.FillWeight = 20F;
        colColumnNumber.HeaderText = "Column";
        colColumnNumber.Name = "colColumnNumber";
        // 
        // colDisableRuleReplacement
        // 
        colDisableRuleReplacement.DataPropertyName = "DisableRuleReplacement";
        colDisableRuleReplacement.FillWeight = 24F;
        colDisableRuleReplacement.HeaderText = "No conversion";
        colDisableRuleReplacement.Name = "colDisableRuleReplacement";
        // 
        // colAllowedCategories
        // 
        colAllowedCategories.DataPropertyName = "AllowedCategories";
        colAllowedCategories.FillWeight = 38F;
        colAllowedCategories.HeaderText = "Categories";
        colAllowedCategories.Name = "colAllowedCategories";
        // 
        // colFallbackMode
        // 
        colFallbackMode.DataPropertyName = "FallbackMode";
        colFallbackMode.FillWeight = 18F;
        colFallbackMode.HeaderText = "Fallback";
        colFallbackMode.Name = "colFallbackMode";
        colFallbackMode.FlatStyle = FlatStyle.Flat;
        colFallbackMode.Items.AddRange("", "[U+XXXX]", "?", "〓", "Drop");
        // 
        // btnAdd
        // 
        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAdd.Location = new Point(12, 390);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(92, 30);
        btnAdd.Text = "Add";
        btnAdd.Click += BtnAdd_Click;
        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDelete.Location = new Point(110, 390);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(92, 30);
        btnDelete.Text = "Delete";
        btnDelete.Click += BtnDelete_Click;
        // 
        // btnOk
        // 
        btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnOk.Location = new Point(582, 390);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(92, 30);
        btnOk.Text = "OK";
        btnOk.Click += BtnOk_Click;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(680, 390);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(92, 30);
        btnCancel.Text = "Cancel";
        // 
        // CsvColumnRulesForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(784, 432);
        Controls.AddRange(new Control[] { lblHint, gridRules, btnAdd, btnDelete, btnOk, btnCancel });
        MinimumSize = new Size(700, 420);
        Name = "CsvColumnRulesForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "CSV column rules";
        ((System.ComponentModel.ISupportInitialize)gridRules).EndInit();
        ResumeLayout(false);
    }
}
