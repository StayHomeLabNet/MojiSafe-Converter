using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class BatchOutputNamingForm : Form
{
    private readonly OutputNamePresetRepository _presetRepository = new();
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();

    public BatchOutputNamingOptions NamingOptions { get; private set; } = new();

    public BatchOutputNamingForm()
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        ApplyLocalization();
        LoadPresets();
        cmbPattern.SelectedIndex = 0;
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text("BatchOutputNaming.Title");
        lblPattern.Text = _localization.Text("BatchOutputNaming.Pattern");
        lblPreset.Text = _localization.Text("BatchOutputNaming.Preset");
        lblHelp.Text = _localization.Text("BatchOutputNaming.Help");
        btnOk.Text = _localization.Text("Common.Ok");
        btnCancel.Text = _localization.Text("Common.Cancel");
    }

    private void LoadPresets()
    {
        var presets = _presetRepository.Load();
        cmbPreset.Items.Clear();
        cmbPreset.Items.Add(string.Empty);
        cmbPreset.Items.AddRange(presets.Cast<object>().ToArray());
        cmbPreset.SelectedIndex = cmbPreset.Items.Count > 1 ? 1 : 0;
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        var pattern = cmbPattern.Text.Trim();
        if (string.IsNullOrWhiteSpace(pattern))
        {
            MessageBox.Show(_localization.Text("BatchOutputNaming.PatternRequired"), _localization.Text("BatchOutputNaming.Title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var invalidChars = Path.GetInvalidFileNameChars()
            .Where(ch => ch is not '{' and not '}')
            .ToArray();
        if (pattern.IndexOfAny(invalidChars) >= 0)
        {
            MessageBox.Show(_localization.Text("BatchOutputNaming.InvalidChars"), _localization.Text("BatchOutputNaming.Title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        NamingOptions = new BatchOutputNamingOptions
        {
            Pattern = pattern,
            PresetName = cmbPreset.SelectedItem?.ToString() ?? string.Empty
        };
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
