using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class EditRuleTestCaseForm : Form
{
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();
    private readonly string _titleKey;

    public RuleTestCase TestCase { get; private set; }

    public EditRuleTestCaseForm(RuleTestCase testCase, string titleKey)
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        _titleKey = titleKey;
        TestCase = Clone(testCase);
        ApplyLocalization();
        LoadCase();
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text(_titleKey);
        lblName.Text = _localization.Text("RuleTests.Case.Name");
        lblInput.Text = _localization.Text("RuleTests.Case.Input");
        lblExpected.Text = _localization.Text("RuleTests.Case.Expected");
        lblOutputEncoding.Text = _localization.Text("Main.OutputEncoding");
        lblFallback.Text = _localization.Text("Main.Fallback");
        chkEnabled.Text = _localization.Text("RuleForm.Enabled");
        btnOk.Text = _localization.Text("Common.Ok");
        btnCancel.Text = _localization.Text("Common.Cancel");
    }

    private void LoadCase()
    {
        cmbOutputEncoding.Items.AddRange(EncodingCatalog.DisplayNames);
        cmbFallback.Items.AddRange(new object[] { "[U+XXXX]", "?", "〓", "Drop" });
        txtName.Text = TestCase.Name;
        txtInput.Text = TestCase.Input;
        txtExpected.Text = TestCase.ExpectedOutput;
        chkEnabled.Checked = TestCase.Enabled;
        SelectComboValue(cmbOutputEncoding, string.IsNullOrWhiteSpace(TestCase.OutputEncodingName) ? "shift_jis" : TestCase.OutputEncodingName);
        SelectComboValue(cmbFallback, string.IsNullOrWhiteSpace(TestCase.FallbackMode) ? "[U+XXXX]" : TestCase.FallbackMode);
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show(_localization.Text("RuleTests.Case.NameRequired"), _localization.Text("Common.InputError"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        TestCase = new RuleTestCase
        {
            Name = txtName.Text.Trim(),
            Input = txtInput.Text,
            ExpectedOutput = txtExpected.Text,
            OutputEncodingName = cmbOutputEncoding.SelectedItem?.ToString() ?? "shift_jis",
            FallbackMode = cmbFallback.SelectedItem?.ToString() ?? "[U+XXXX]",
            Enabled = chkEnabled.Checked
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private static void SelectComboValue(ComboBox comboBox, string value)
    {
        for (var i = 0; i < comboBox.Items.Count; i++)
        {
            if (string.Equals(comboBox.Items[i]?.ToString(), value, StringComparison.OrdinalIgnoreCase))
            {
                comboBox.SelectedIndex = i;
                return;
            }
        }

        if (comboBox.Items.Count > 0)
        {
            comboBox.SelectedIndex = 0;
        }
    }

    private static RuleTestCase Clone(RuleTestCase source)
    {
        return new RuleTestCase
        {
            Name = source.Name,
            Input = source.Input,
            ExpectedOutput = source.ExpectedOutput,
            OutputEncodingName = source.OutputEncodingName,
            FallbackMode = source.FallbackMode,
            Enabled = source.Enabled
        };
    }
}
