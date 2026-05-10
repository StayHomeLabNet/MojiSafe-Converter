namespace MojiSafe_Converter.Forms;

public partial class RunConfirmationForm : Form
{
    private readonly Services.LocalizationService _localization = Services.LocalizationService.LoadFromSettings();

    public RunConfirmationForm(IReadOnlyDictionary<string, string> items)
    {
        InitializeComponent();
        Services.ModernUiTheme.Apply(this);
        ApplyLocalization();
        foreach (var item in items)
        {
            gridItems.Rows.Add(item.Key, item.Value);
        }
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text("RunConfirmation.Title");
        lblMessage.Text = _localization.Text("RunConfirmation.Message");
        colName.HeaderText = _localization.Text("RunConfirmation.Item");
        colValue.HeaderText = _localization.Text("RunConfirmation.Value");
        btnOk.Text = _localization.Text("Common.Run");
        btnCancel.Text = _localization.Text("Common.Cancel");
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
