using System.ComponentModel;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class BatchAddRulesForm : Form
{
    private readonly BindingList<BatchRuleDraft> _drafts;
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();

    public IReadOnlyList<ReplacementRule> Rules { get; private set; } = [];

    public BatchAddRulesForm(IReadOnlyList<UnmappableSummaryEntry> entries)
    {
        InitializeComponent();
        ApplyLocalization();
        _drafts = new BindingList<BatchRuleDraft>(entries
            .Select(entry => new BatchRuleDraft
            {
                Source = entry.Character,
                SourceDisplay = entry.CharacterDisplay,
                UnicodeCodePoint = entry.UnicodeCodePoint,
                Target = entry.SuggestedReplacement,
                Count = entry.Count
            })
            .ToList());
        gridDrafts.AutoGenerateColumns = false;
        gridDrafts.DataSource = _drafts;
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text("BatchAddRules.Title");
        lblCategory.Text = _localization.Text("RuleForm.Category");
        lblNote.Text = _localization.Text("RuleForm.Note");
        chkEnabled.Text = _localization.Text("RuleForm.Enabled");
        btnOk.Text = _localization.Text("Common.Add");
        btnCancel.Text = _localization.Text("Common.Cancel");
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        gridDrafts.EndEdit();
        var category = txtCategory.Text.Trim();
        if (string.IsNullOrWhiteSpace(category))
        {
            MessageBox.Show(_localization.Text("BatchAddRules.CategoryRequired"), _localization.Text("BatchAddRules.Title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_drafts.Count == 0)
        {
            MessageBox.Show(_localization.Text("BatchAddRules.NoTargets"), _localization.Text("BatchAddRules.Title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Rules = _drafts.Select(draft => new ReplacementRule
        {
            Source = draft.Source,
            Target = draft.Target,
            Category = category,
            Note = BuildNote(txtNote.Text.Trim(), draft.UnicodeCodePoint),
            Enabled = chkEnabled.Checked,
            RuleType = RuleTypes.Character,
            MatchType = MatchTypes.Contains,
            Priority = (int)nudPriority.Value
        }).ToList();

        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private static string BuildNote(string note, string unicodeCodePoint)
    {
        var suffix = $"未対応一覧から一括追加: {unicodeCodePoint}";
        return string.IsNullOrWhiteSpace(note) ? suffix : $"{note} / {suffix}";
    }

    private sealed class BatchRuleDraft
    {
        public string Source { get; set; } = string.Empty;
        public string SourceDisplay { get; set; } = string.Empty;
        public string UnicodeCodePoint { get; set; } = string.Empty;
        public string Target { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
