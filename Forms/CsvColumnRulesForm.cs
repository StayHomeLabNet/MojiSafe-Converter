using System.ComponentModel;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class CsvColumnRulesForm : Form
{
    private readonly LocalizationService _localization = new();
    private readonly BindingList<CsvColumnRuleDraft> _drafts;

    public CsvColumnRulesForm(IReadOnlyList<CsvColumnRule> rules, string language)
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        _localization.Load(language);
        _drafts = new BindingList<CsvColumnRuleDraft>(
            rules
                .OrderBy(rule => rule.ColumnIndex)
                .Select(rule => new CsvColumnRuleDraft
                {
                    ColumnNumber = rule.ColumnIndex + 1,
                    DisableRuleReplacement = rule.DisableRuleReplacement,
                    AllowedCategories = rule.AllowedCategories,
                    FallbackMode = rule.FallbackMode
                })
                .ToList());
        gridRules.AutoGenerateColumns = false;
        gridRules.DataSource = _drafts;
        gridRules.CellValueChanged += GridRules_CellValueChanged;
        gridRules.CurrentCellDirtyStateChanged += GridRules_CurrentCellDirtyStateChanged;
        ApplyLocalization();
        ApplyRowStates();
    }

    public List<CsvColumnRule> Rules { get; private set; } = [];

    private void ApplyLocalization()
    {
        Text = _localization.Text("CsvColumns.Title");
        lblHint.Text = _localization.Text("CsvColumns.Hint");
        colColumnNumber.HeaderText = _localization.Text("CsvColumns.ColumnNumber");
        colDisableRuleReplacement.HeaderText = _localization.Text("CsvColumns.DisableRules");
        colAllowedCategories.HeaderText = _localization.Text("CsvColumns.AllowedCategories");
        colFallbackMode.HeaderText = _localization.Text("CsvColumns.FallbackMode");
        btnAdd.Text = _localization.Text("Common.Add");
        btnDelete.Text = _localization.Text("Common.Delete");
        btnOk.Text = _localization.Text("Common.Ok");
        btnCancel.Text = _localization.Text("Common.Cancel");
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        var nextColumnNumber = _drafts.Count == 0 ? 1 : _drafts.Max(draft => draft.ColumnNumber) + 1;
        _drafts.Add(new CsvColumnRuleDraft { ColumnNumber = nextColumnNumber });
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (gridRules.CurrentRow?.DataBoundItem is not CsvColumnRuleDraft draft)
        {
            return;
        }

        _drafts.Remove(draft);
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        gridRules.EndEdit();
        ValidateChildren();

        if (_drafts.Any(draft => draft.ColumnNumber <= 0))
        {
            MessageBox.Show(
                _localization.Text("CsvColumns.InvalidColumnNumber"),
                _localization.Text("Common.InputError"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var duplicate = _drafts
            .GroupBy(draft => draft.ColumnNumber)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
        {
            MessageBox.Show(
                _localization.Format("CsvColumns.DuplicateColumn", duplicate.Key),
                _localization.Text("Common.InputError"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        Rules = _drafts
            .OrderBy(draft => draft.ColumnNumber)
            .Select(draft => new CsvColumnRule
            {
                ColumnIndex = draft.ColumnNumber - 1,
                DisableRuleReplacement = draft.DisableRuleReplacement,
                AllowedCategories = draft.AllowedCategories.Trim(),
                FallbackMode = draft.FallbackMode?.Trim() ?? string.Empty
            })
            .ToList();

        DialogResult = DialogResult.OK;
        Close();
    }

    private void GridRules_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (gridRules.IsCurrentCellDirty)
        {
            gridRules.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
    }

    private void GridRules_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        ApplyRowStates();
    }

    private void ApplyRowStates()
    {
        foreach (DataGridViewRow row in gridRules.Rows)
        {
            if (row.DataBoundItem is not CsvColumnRuleDraft draft)
            {
                continue;
            }

            var categoriesCell = row.Cells[colAllowedCategories.Index];
            categoriesCell.ReadOnly = draft.DisableRuleReplacement;
            categoriesCell.Style.BackColor = draft.DisableRuleReplacement ? Color.Gainsboro : Color.White;
        }
    }

    private sealed class CsvColumnRuleDraft
    {
        public int ColumnNumber { get; set; }
        public bool DisableRuleReplacement { get; set; }
        public string AllowedCategories { get; set; } = string.Empty;
        public string FallbackMode { get; set; } = string.Empty;
    }
}
