using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class ExcelSheetPickerForm : Form
{
    private readonly LocalizationService _localization;

    public string SelectedSheetName =>
        lstSheets.SelectedItem?.ToString() ?? string.Empty;

    public ExcelSheetPickerForm(IReadOnlyList<string> sheetNames, string currentSelection, string language)
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        _localization = new LocalizationService();
        _localization.Load(language);
        ApplyLocalization();

        lstSheets.Items.Clear();
        foreach (var sheetName in sheetNames)
        {
            lstSheets.Items.Add(sheetName);
        }

        var selectedIndex = !string.IsNullOrWhiteSpace(currentSelection)
            ? lstSheets.Items.IndexOf(currentSelection)
            : -1;
        lstSheets.SelectedIndex = selectedIndex >= 0 ? selectedIndex : (lstSheets.Items.Count > 0 ? 0 : -1);
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text("ExcelSheetPicker.Title");
        lblMessage.Text = _localization.Text("ExcelSheetPicker.Message");
        btnOk.Text = _localization.Text("Common.Ok");
        btnCancel.Text = _localization.Text("Common.Cancel");
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        if (lstSheets.SelectedIndex < 0)
        {
            MessageBox.Show(_localization.Text("ExcelSheetPicker.SelectRequired"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void LstSheets_DoubleClick(object? sender, EventArgs e)
    {
        if (lstSheets.SelectedIndex >= 0)
        {
            BtnOk_Click(sender, e);
        }
    }
}
