namespace MojiSafe_Converter.Forms;

partial class RunConfirmationForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblMessage = null!;
    private DataGridView gridItems = null!;
    private DataGridViewTextBoxColumn colName = null!;
    private DataGridViewTextBoxColumn colValue = null!;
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
        lblMessage = new Label();
        gridItems = new DataGridView();
        colName = new DataGridViewTextBoxColumn();
        colValue = new DataGridViewTextBoxColumn();
        btnOk = new Button();
        btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)gridItems).BeginInit();
        SuspendLayout();
        // 
        // lblMessage
        // 
        lblMessage.AutoSize = true;
        lblMessage.Location = new Point(16, 14);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(280, 15);
        lblMessage.Text = "以下の内容で変換を実行します。よろしいですか？";
        // 
        // gridItems
        // 
        gridItems.AllowUserToAddRows = false;
        gridItems.AllowUserToDeleteRows = false;
        gridItems.AllowUserToResizeRows = false;
        gridItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridItems.Columns.AddRange(new DataGridViewColumn[] { colName, colValue });
        gridItems.Location = new Point(16, 44);
        gridItems.MultiSelect = false;
        gridItems.Name = "gridItems";
        gridItems.ReadOnly = true;
        gridItems.RowHeadersVisible = false;
        gridItems.RowHeadersWidth = 24;
        gridItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridItems.Size = new Size(720, 280);
        // 
        // colName
        // 
        colName.HeaderText = "項目";
        colName.Name = "colName";
        colName.ReadOnly = true;
        colName.Width = 160;
        // 
        // colValue
        // 
        colValue.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colValue.HeaderText = "内容";
        colValue.Name = "colValue";
        colValue.ReadOnly = true;
        // 
        // btnOk
        // 
        btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnOk.Location = new Point(558, 340);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(86, 30);
        btnOk.Text = "実行";
        btnOk.Click += BtnOk_Click;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.Location = new Point(650, 340);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(86, 30);
        btnCancel.Text = "キャンセル";
        btnCancel.Click += BtnCancel_Click;
        // 
        // RunConfirmationForm
        // 
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(752, 386);
        Controls.AddRange(new Control[] { lblMessage, gridItems, btnOk, btnCancel });
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RunConfirmationForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "実行前の最終確認";
        ((System.ComponentModel.ISupportInitialize)gridItems).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
