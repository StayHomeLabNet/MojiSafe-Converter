using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class OutputNameForm : Form
{
    private readonly OutputNamePresetRepository _repository = new();
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();
    private List<string> _presets = [];

    public string OutputBaseName => txtOutputName.Text.Trim();

    public OutputNameForm(string currentBaseName)
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        ApplyLocalization();
        txtOutputName.Text = string.IsNullOrWhiteSpace(currentBaseName) ? "" : currentBaseName;
        txtOutputName.SelectAll();
        LoadPresets();
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text("OutputName.Title");
        lblName.Text = _localization.Text("OutputName.NameWithoutExtension");
        lblPreset.Text = _localization.Text("OutputName.Preset");
        btnUsePreset.Text = _localization.Text("OutputName.UsePreset");
        btnSavePreset.Text = _localization.Text("OutputName.SavePreset");
        btnDeletePreset.Text = _localization.Text("OutputName.DeletePreset");
        btnSetDefaultPreset.Text = _localization.Text("OutputName.SetDefault");
        btnMovePresetUp.Text = _localization.Text("OutputName.MoveUp");
        btnMovePresetDown.Text = _localization.Text("OutputName.MoveDown");
        btnOk.Text = _localization.Text("Common.Ok");
        btnCancel.Text = _localization.Text("Common.Cancel");
    }

    private void LoadPresets()
    {
        _presets = _repository.Load();
        RefreshPresetList();
    }

    private void RefreshPresetList(string? selectedPreset = null)
    {
        cmbPresets.Items.Clear();
        cmbPresets.Items.AddRange(_presets.Cast<object>().ToArray());
        if (!string.IsNullOrWhiteSpace(selectedPreset))
        {
            cmbPresets.SelectedItem = _presets.FirstOrDefault(p => string.Equals(p, selectedPreset, StringComparison.OrdinalIgnoreCase));
        }

        if (cmbPresets.SelectedIndex < 0 && cmbPresets.Items.Count > 0)
        {
            cmbPresets.SelectedIndex = 0;
        }
    }

    private void BtnUsePreset_Click(object? sender, EventArgs e)
    {
        if (cmbPresets.SelectedItem is string preset)
        {
            txtOutputName.Text = preset;
        }
    }

    private void BtnSavePreset_Click(object? sender, EventArgs e)
    {
        var name = txtOutputName.Text.Trim();
        if (!ValidateBaseName(name))
        {
            return;
        }

        if (!_presets.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            _presets.Add(name);
            _repository.Save(_presets);
            LoadPresets();
            RefreshPresetList(name);
        }

        MessageBox.Show(_localization.Text("OutputName.PresetSaved"), _localization.Text("OutputName.PresetTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnDeletePreset_Click(object? sender, EventArgs e)
    {
        if (cmbPresets.SelectedItem is not string preset)
        {
            MessageBox.Show(_localization.Text("OutputName.SelectPresetToDelete"), _localization.Text("OutputName.PresetTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = MessageBox.Show(
            _localization.Format("OutputName.DeletePresetConfirm", preset),
            _localization.Text("OutputName.PresetTitle"),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
        {
            return;
        }

        _presets = _presets
            .Where(p => !string.Equals(p, preset, StringComparison.OrdinalIgnoreCase))
            .ToList();
        _repository.Save(_presets);
        LoadPresets();
        MessageBox.Show(_localization.Text("OutputName.PresetDeleted"), _localization.Text("OutputName.PresetTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnSetDefaultPreset_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedPreset(out var preset, out var index))
        {
            return;
        }

        if (index == 0)
        {
            MessageBox.Show(_localization.Text("OutputName.AlreadyDefault"), _localization.Text("OutputName.PresetTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _presets.RemoveAt(index);
        _presets.Insert(0, preset);
        _repository.Save(_presets);
        RefreshPresetList(preset);
        MessageBox.Show(_localization.Text("OutputName.DefaultSet"), _localization.Text("OutputName.PresetTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnMovePresetUp_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedPreset(out var preset, out var index) || index <= 0)
        {
            return;
        }

        (_presets[index - 1], _presets[index]) = (_presets[index], _presets[index - 1]);
        _repository.Save(_presets);
        RefreshPresetList(preset);
    }

    private void BtnMovePresetDown_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedPreset(out var preset, out var index) || index >= _presets.Count - 1)
        {
            return;
        }

        (_presets[index + 1], _presets[index]) = (_presets[index], _presets[index + 1]);
        _repository.Save(_presets);
        RefreshPresetList(preset);
    }

    private bool TryGetSelectedPreset(out string preset, out int index)
    {
        if (cmbPresets.SelectedItem is not string selectedPreset)
        {
            MessageBox.Show(_localization.Text("OutputName.SelectPreset"), _localization.Text("OutputName.PresetTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            preset = string.Empty;
            index = -1;
            return false;
        }

        index = _presets.FindIndex(p => string.Equals(p, selectedPreset, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            preset = string.Empty;
            return false;
        }

        preset = _presets[index];
        return true;
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        if (!ValidateBaseName(txtOutputName.Text.Trim()))
        {
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private bool ValidateBaseName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show(_localization.Text("OutputName.NameRequired"), _localization.Text("OutputName.Title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            MessageBox.Show(_localization.Text("OutputName.InvalidName"), _localization.Text("OutputName.Title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }
}
