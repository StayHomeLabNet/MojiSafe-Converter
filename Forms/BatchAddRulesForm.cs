using System.ComponentModel;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class BatchAddRulesForm : Form
{
    private readonly List<BatchRuleDraft> _allDrafts;
    private BindingList<BatchRuleDraft> _drafts = new();
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();
    private readonly string _titleKey;
    private readonly string _defaultCategory;
    private readonly string _defaultNote;

    public IReadOnlyList<ReplacementRule> Rules { get; private set; } = [];

    public BatchAddRulesForm(
        IReadOnlyList<UnmappableSummaryEntry> entries,
        string titleKey = "BatchAddRules.Title",
        string defaultCategory = "ユーザー追加",
        string defaultNote = "未対応一覧から一括追加")
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        _titleKey = titleKey;
        _defaultCategory = defaultCategory;
        _defaultNote = defaultNote;
        ApplyLocalization();
        _allDrafts = entries
            .Select(entry => new BatchRuleDraft
            {
                IsSelected = !string.IsNullOrWhiteSpace(entry.SuggestedReplacement),
                Source = entry.Character,
                SourceDisplay = entry.CharacterDisplay,
                UnicodeCodePoint = entry.UnicodeCodePoint,
                Target = entry.SuggestedReplacement,
                Count = entry.Count
            })
            .ToList();
        gridDrafts.AutoGenerateColumns = false;
        gridDrafts.CellValueChanged += GridDrafts_CellValueChanged;
        gridDrafts.CurrentCellDirtyStateChanged += GridDrafts_CurrentCellDirtyStateChanged;
        txtCategory.Text = _defaultCategory;
        txtNote.Text = _defaultNote;
        ApplyDraftFilter();
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text(_titleKey);
        lblCategory.Text = _localization.Text("RuleForm.Category");
        lblNote.Text = _localization.Text("RuleForm.Note");
        chkEnabled.Text = _localization.Text("RuleForm.Enabled");
        chkHideEmptyTargets.Text = _localization.Text("BatchAddRules.HideEmptyTargets");
        btnSelectSuggested.Text = _localization.Text("BatchAddRules.SelectSuggested");
        btnSelectAll.Text = _localization.Text("BatchAddRules.SelectAll");
        btnClearSelection.Text = _localization.Text("BatchAddRules.ClearSelection");
        btnOk.Text = _localization.Text("Common.Add");
        btnCancel.Text = _localization.Text("Common.Cancel");
        if (gridDrafts.Columns["colSelected"] is { } selectedColumn)
        {
            selectedColumn.HeaderText = _localization.Text("BatchAddRules.AddColumn");
        }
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

        Rules = _allDrafts
            .Where(draft => draft.IsSelected)
            .Select(draft => new ReplacementRule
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

        if (Rules.Count == 0)
        {
            MessageBox.Show(_localization.Text("BatchAddRules.NoSelectedTargets"), _localization.Text(_titleKey), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

    private void ChkHideEmptyTargets_CheckedChanged(object? sender, EventArgs e)
    {
        ApplyDraftFilter();
    }

    private void BtnSelectSuggested_Click(object? sender, EventArgs e)
    {
        SetSelection(draft => !string.IsNullOrWhiteSpace(draft.Target));
    }

    private void BtnSelectAll_Click(object? sender, EventArgs e)
    {
        SetSelection(_ => true);
    }

    private void BtnClearSelection_Click(object? sender, EventArgs e)
    {
        SetSelection(_ => false);
    }

    private void ApplyDraftFilter()
    {
        var drafts = chkHideEmptyTargets.Checked
            ? _allDrafts.Where(draft => !string.IsNullOrWhiteSpace(draft.Target)).ToList()
            : _allDrafts.ToList();
        _drafts = new BindingList<BatchRuleDraft>(drafts);
        gridDrafts.DataSource = _drafts;
        ApplyDraftRowStyles();
    }

    private void GridDrafts_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (gridDrafts.IsCurrentCellDirty)
        {
            gridDrafts.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
    }

    private void GridDrafts_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        if (chkHideEmptyTargets.Checked)
        {
            ApplyDraftFilter();
            return;
        }

        ApplyDraftRowStyles();
    }

    private void ApplyDraftRowStyles()
    {
        foreach (DataGridViewRow row in gridDrafts.Rows)
        {
            if (row.DataBoundItem is not BatchRuleDraft draft)
            {
                continue;
            }

            var hasSuggestion = !string.IsNullOrWhiteSpace(draft.Target);
            row.DefaultCellStyle.ForeColor = hasSuggestion ? SystemColors.ControlText : Color.DarkGray;
            row.DefaultCellStyle.SelectionForeColor = hasSuggestion ? SystemColors.HighlightText : Color.Gainsboro;

            if (gridDrafts.Columns["colTarget"] is { } targetColumn)
            {
                var targetCell = row.Cells[targetColumn.Index];
                targetCell.Style.BackColor = hasSuggestion ? Color.White : Color.FromArgb(255, 248, 225);
                targetCell.Style.SelectionBackColor = hasSuggestion ? SystemColors.Highlight : Color.FromArgb(224, 214, 180);
            }
        }
    }

    private static string BuildNote(string note, string unicodeCodePoint)
    {
        var suffix = $"未対応一覧から一括追加: {unicodeCodePoint}";
        return string.IsNullOrWhiteSpace(note) ? suffix : $"{note} / {suffix}";
    }

    private void SetSelection(Func<BatchRuleDraft, bool> selector)
    {
        foreach (var draft in _allDrafts)
        {
            draft.IsSelected = selector(draft);
        }

        gridDrafts.Refresh();
        ApplyDraftRowStyles();
    }

    private sealed class BatchRuleDraft
    {
        public string Source { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
        public string SourceDisplay { get; set; } = string.Empty;
        public string UnicodeCodePoint { get; set; } = string.Empty;
        public string Target { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
