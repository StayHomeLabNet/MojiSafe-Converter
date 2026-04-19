using System.ComponentModel;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class RuleSimulationForm : Form
{
    private readonly IReadOnlyList<ReplacementRule> _rules;
    private readonly TextReplacer _textReplacer = new();
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();
    private BindingList<ReplacementLogEntry> _logs = [];

    public RuleSimulationForm(IReadOnlyList<ReplacementRule> rules)
    {
        InitializeComponent();
        ApplyLocalization();
        _rules = rules.Select(Clone).ToList();
        cmbOutputEncoding.Items.AddRange(EncodingCatalog.DisplayNames);
        cmbFallback.Items.AddRange(new object[] { "[U+XXXX]", "?", "〓", "Drop" });
        SelectComboValue(cmbOutputEncoding, "shift_jis");
        cmbFallback.SelectedIndex = 0;
        gridLogs.AutoGenerateColumns = true;
        gridLogs.DataSource = _logs;
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text("RuleSimulation.Title");
        lblInput.Text = _localization.Text("RuleSimulation.Input");
        lblOutputEncoding.Text = _localization.Text("Main.OutputEncoding");
        lblFallback.Text = _localization.Text("Main.Fallback");
        lblAfterString.Text = _localization.Text("RuleSimulation.AfterString");
        lblAfterCharacter.Text = _localization.Text("RuleSimulation.AfterCharacter");
        lblAfterFallback.Text = _localization.Text("RuleSimulation.AfterFallback");
        lblLogs.Text = _localization.Text("RuleSimulation.Logs");
        lblStatus.Text = _localization.Format("RuleSimulation.Status", 0);
        btnRun.Text = _localization.Text("Common.Run");
        btnClose.Text = _localization.Text("Common.Close");
    }

    private void BtnRun_Click(object? sender, EventArgs e)
    {
        try
        {
            var options = new ProcessingOptions
            {
                OutputEncodingName = cmbOutputEncoding.SelectedItem?.ToString() ?? "shift_jis",
                FallbackMode = cmbFallback.SelectedItem?.ToString() ?? "[U+XXXX]"
            };
            var strictEncoding = EncodingCatalog.GetEncoding(options.OutputEncodingName, strict: true);
            var result = _textReplacer.Simulate(txtInput.Text, _rules, options, strictEncoding);
            txtAfterString.Text = result.AfterStringReplacement;
            txtAfterCharacter.Text = result.AfterCharacterReplacement;
            txtAfterFallback.Text = result.AfterFallback;
            _logs = new BindingList<ReplacementLogEntry>(result.Logs);
            gridLogs.DataSource = _logs;
            lblStatus.Text = _localization.Format("RuleSimulation.Status", result.Logs.Count);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _localization.Text("RuleSimulation.ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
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

    private static ReplacementRule Clone(ReplacementRule source)
    {
        return new ReplacementRule
        {
            Source = source.Source,
            Target = source.Target,
            Category = source.Category,
            Note = source.Note,
            Enabled = source.Enabled,
            RuleType = source.RuleType,
            MatchType = source.MatchType,
            Priority = source.Priority
        };
    }
}
