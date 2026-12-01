using System.Text.RegularExpressions;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class AddRuleForm : Form
{
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();
    private readonly string _titleKey;

    public ReplacementRule Rule { get; private set; }

    public AddRuleForm() : this(new ReplacementRule(), "RuleForm.AddTitle")
    {
    }

    public AddRuleForm(ReplacementRule rule, string titleKey)
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        _titleKey = titleKey;
        Rule = Clone(rule);
        ApplyLocalization();
        LoadRule();
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text(_titleKey);
        lblSource.Text = _localization.Text("RuleForm.Source");
        lblTarget.Text = _localization.Text("RuleForm.Target");
        lblCategory.Text = _localization.Text("RuleForm.Category");
        lblNote.Text = _localization.Text("RuleForm.Note");
        chkEnabled.Text = _localization.Text("RuleForm.Enabled");
        btnOk.Text = _localization.Text("Common.Ok");
        btnCancel.Text = _localization.Text("Common.Cancel");
    }

    private void LoadRule()
    {
        txtSource.Text = Rule.Source;
        txtTarget.Text = Rule.Target;
        txtCategory.Text = Rule.Category;
        txtNote.Text = Rule.Note;
        chkEnabled.Checked = Rule.Enabled;
        cmbRuleType.SelectedItem = string.IsNullOrWhiteSpace(Rule.RuleType) ? RuleTypes.Character : Rule.RuleType;
        cmbMatchType.SelectedItem = string.IsNullOrWhiteSpace(Rule.MatchType) ? MatchTypes.Contains : Rule.MatchType;
        nudPriority.Value = Math.Clamp(Rule.Priority, (int)nudPriority.Minimum, (int)nudPriority.Maximum);
        UpdateRuleTypeUi();
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtSource.Text))
        {
            MessageBox.Show(_localization.Text("RuleForm.SourceRequired"), _localization.Text("Common.InputError"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Rule = new ReplacementRule
        {
            Source = txtSource.Text,
            Target = txtTarget.Text,
            Category = txtCategory.Text,
            Note = txtNote.Text,
            Enabled = chkEnabled.Checked,
            RuleType = cmbRuleType.SelectedItem?.ToString() ?? RuleTypes.Character,
            MatchType = cmbMatchType.SelectedItem?.ToString() ?? MatchTypes.Contains,
            Priority = (int)nudPriority.Value
        };

        if (Rule.RuleType == RuleTypes.Character && !EncodingChecker.IsSingleScalar(Rule.Source))
        {
            MessageBox.Show(_localization.Text("RuleForm.CharacterLength"), _localization.Text("Common.InputError"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Rule.RuleType == RuleTypes.Regex)
        {
            try
            {
                _ = new Regex(Rule.Source, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    _localization.Format("RuleForm.RegexInvalid", ex.Message),
                    _localization.Text("Common.InputError"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void CmbRuleType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateRuleTypeUi();
    }

    private void UpdateRuleTypeUi()
    {
        var isRegex = string.Equals(cmbRuleType.SelectedItem?.ToString(), RuleTypes.Regex, StringComparison.OrdinalIgnoreCase);
        cmbMatchType.Enabled = !isRegex;
        lblMatchType.Enabled = !isRegex;
        if (isRegex)
        {
            cmbMatchType.SelectedItem = MatchTypes.Contains;
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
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
