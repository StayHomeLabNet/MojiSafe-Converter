using System.ComponentModel;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class RuleEditorForm : Form
{
    private readonly RuleCsvService _ruleCsvService = new();
    private readonly RuleConflictService _ruleConflictService = new();
    private readonly RuleBackupService _ruleBackupService = new();
    private readonly RuleTestService _ruleTestService = new();
    private readonly RuleHistoryDiffService _ruleHistoryDiffService = new();
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();
    private readonly RuleTestRepository _ruleTestRepository;
    private readonly List<ReplacementRule> _rules;
    private readonly List<ReplacementRule> _originalRules;
    private List<RuleTestCase> _testCases = [];
    private readonly BindingList<ReplacementRule> _viewRules = [];
    private bool _refreshingFilters;

    public IReadOnlyList<ReplacementRule> Rules => _rules.Select(Clone).ToList();

    public RuleEditorForm(IReadOnlyList<ReplacementRule> rules, string ruleFileName = "replacement_rules.json")
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        ApplyLocalization();
        _ruleTestRepository = new RuleTestRepository(ruleFileName);
        _rules = rules.Select(Clone).ToList();
        _originalRules = rules.Select(Clone).ToList();
        _testCases = _ruleTestRepository.Load();
        gridRules.AutoGenerateColumns = false;
        gridRules.DataSource = _viewRules;
        RefreshCategoryFilter();
        ApplyFilters();
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text("RuleEditor.Title");
        lblSearch.Text = _localization.Text("RuleEditor.Search");
        lblCategory.Text = _localization.Text("RuleForm.Category");
        btnClearFilters.Text = _localization.Text("Common.Clear");
        btnEnableCategory.Text = _localization.Text("RuleEditor.EnableCategory");
        btnDisableCategory.Text = _localization.Text("RuleEditor.DisableCategory");
        btnAdd.Text = _localization.Text("Common.Add");
        btnEdit.Text = _localization.Text("Common.Edit");
        btnDelete.Text = _localization.Text("Common.Delete");
        btnImportCsv.Text = _localization.Text("RuleEditor.ImportCsv");
        btnExportCsv.Text = _localization.Text("RuleEditor.ExportCsv");
        btnCheckConflicts.Text = _localization.Text("RuleEditor.CheckConflicts");
        btnSimulate.Text = _localization.Text("RuleEditor.Simulator");
        btnRuleTests.Text = _localization.Text("RuleEditor.RuleTests");
        btnRestoreBackup.Text = _localization.Text("RuleEditor.RestoreBackup");
        btnSave.Text = _localization.Text("Common.Save");
        btnClose.Text = _localization.Text("Common.Close");
        lblFilterStatus.Text = _localization.Format("RuleEditor.FilterStatus", 0, 0);
    }

    private string AllCategoryText => _localization.Text("RuleEditor.All");

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var form = new AddRuleForm();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _rules.Add(form.Rule);
            RefreshCategoryFilter();
            ApplyFilters();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        var rule = CurrentRule();
        if (rule is null)
        {
            return;
        }

        var index = _rules.IndexOf(rule);
        using var form = new EditRuleForm(rule);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _rules[index] = form.Rule;
            RefreshCategoryFilter();
            ApplyFilters();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        var rule = CurrentRule();
        if (rule is null)
        {
            return;
        }

        if (MessageBox.Show(_localization.Text("RuleEditor.DeleteConfirm"), _localization.Text("RuleEditor.ConfirmTitle"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _rules.Remove(rule);
            RefreshCategoryFilter();
            ApplyFilters();
        }
    }

    private void BtnImportCsv_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            Title = _localization.Text("RuleEditor.CsvImportTitle")
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var list = _rules.ToList();
        var result = _ruleCsvService.ImportAndMerge(dialog.FileName, list);
        if (result.Errors.Count > 0)
        {
            var message = string.Join(Environment.NewLine, result.Errors.Take(10));
            if (result.Errors.Count > 10)
            {
                message += Environment.NewLine + _localization.Format("RuleEditor.MoreErrors", result.Errors.Count - 10);
            }

            MessageBox.Show(message, _localization.Text("RuleEditor.CsvImportWarning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        _rules.Clear();
        _rules.AddRange(list);
        RefreshCategoryFilter();
        ApplyFilters();

        MessageBox.Show(
            _localization.Format("RuleEditor.CsvImportDone", result.AddedCount, result.UpdatedCount, result.SkippedCount),
            _localization.Text("RuleEditor.ImportCsv"),
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void BtnExportCsv_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            Title = _localization.Text("RuleEditor.CsvExportTitle"),
            FileName = "replacement_rules.csv"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _ruleCsvService.Export(dialog.FileName, _rules.ToList());
        MessageBox.Show(_localization.Text("RuleEditor.CsvExportDone"), _localization.Text("RuleEditor.ExportCsv"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnCheckConflicts_Click(object? sender, EventArgs e)
    {
        var conflicts = _ruleConflictService.FindConflicts(_rules.ToList());
        using var form = new RuleConflictForm(conflicts);
        form.ShowDialog(this);
    }

    private void BtnSimulate_Click(object? sender, EventArgs e)
    {
        using var form = new RuleSimulationForm(_rules.ToList(), _testCases);
        form.ShowDialog(this);
        if (!form.TestCasesChanged)
        {
            return;
        }

        _testCases = form.TestCases.ToList();
        _ruleTestRepository.Save(_testCases);
    }

    private void BtnRuleTests_Click(object? sender, EventArgs e)
    {
        using var form = new RuleTestsForm(_testCases, _rules.ToList());
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _testCases = form.TestCases.ToList();
        _ruleTestRepository.Save(_testCases);
    }

    private void BtnRestoreBackup_Click(object? sender, EventArgs e)
    {
        Directory.CreateDirectory(_ruleBackupService.BackupDirectory);
        using var dialog = new OpenFileDialog
        {
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            Title = _localization.Text("RuleEditor.SelectBackup"),
            InitialDirectory = _ruleBackupService.BackupDirectory
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var restoredRules = _ruleBackupService.LoadBackup(dialog.FileName);
            var result = MessageBox.Show(
                _localization.Format("RuleEditor.RestoreConfirm", Path.GetFileName(dialog.FileName), restoredRules.Count),
                _localization.Text("RuleEditor.RestoreBackup"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
            {
                return;
            }

            _rules.Clear();
            _rules.AddRange(restoredRules.Select(Clone));
            RefreshCategoryFilter();
            ApplyFilters();
            MessageBox.Show(_localization.Text("RuleEditor.RestoreLoaded"), _localization.Text("RuleEditor.RestoreBackup"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _localization.Text("RuleEditor.RestoreError"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void TxtSearch_TextChanged(object? sender, EventArgs e)
    {
        ApplyFilters();
    }

    private void CmbCategoryFilter_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_refreshingFilters)
        {
            ApplyFilters();
        }
    }

    private void BtnClearFilters_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbCategoryFilter.SelectedIndex = 0;
        ApplyFilters();
    }

    private void BtnEnableCategory_Click(object? sender, EventArgs e)
    {
        SetSelectedCategoryEnabled(enabled: true);
    }

    private void BtnDisableCategory_Click(object? sender, EventArgs e)
    {
        SetSelectedCategoryEnabled(enabled: false);
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (!ValidateRuleTestsBeforeSave())
        {
            return;
        }

        var diffEntries = _ruleHistoryDiffService.Compare(_originalRules, _rules);
        if (diffEntries.Count > 0)
        {
            using var diffForm = new RuleHistoryDiffForm(_localization.Text("RuleHistoryDiff.BeforeSaveOld"), _localization.Text("RuleHistoryDiff.BeforeSaveNew"), diffEntries, requireApproval: true);
            if (diffForm.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private ReplacementRule? CurrentRule()
    {
        return gridRules.CurrentRow?.DataBoundItem as ReplacementRule;
    }

    private void ApplyFilters()
    {
        var searchText = txtSearch.Text.Trim();
        var category = cmbCategoryFilter.SelectedItem?.ToString() ?? AllCategoryText;
        var filtered = _rules.Where(rule => MatchesCategory(rule, category, AllCategoryText) && MatchesSearch(rule, searchText)).ToList();

        _viewRules.RaiseListChangedEvents = false;
        _viewRules.Clear();
        foreach (var rule in filtered)
        {
            _viewRules.Add(rule);
        }

        _viewRules.RaiseListChangedEvents = true;
        _viewRules.ResetBindings();
        lblFilterStatus.Text = _localization.Format("RuleEditor.FilterStatus", _viewRules.Count, _rules.Count);
    }

    private void SetSelectedCategoryEnabled(bool enabled)
    {
        var category = cmbCategoryFilter.SelectedItem?.ToString() ?? AllCategoryText;
        if (category == AllCategoryText)
        {
            MessageBox.Show(_localization.Text("RuleEditor.SelectCategory"), _localization.Text("RuleEditor.CategoryChangeTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var targetRules = _rules.Where(rule => rule.Category == category).ToList();
        if (targetRules.Count == 0)
        {
            MessageBox.Show(_localization.Text("RuleEditor.NoCategoryRules"), _localization.Text("RuleEditor.CategoryChangeTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var action = enabled ? _localization.Text("RuleEditor.EnableAction") : _localization.Text("RuleEditor.DisableAction");
        var result = MessageBox.Show(
            _localization.Format("RuleEditor.CategoryConfirm", category, targetRules.Count, action),
            _localization.Text("RuleEditor.CategoryChangeTitle"),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
        {
            return;
        }

        foreach (var rule in targetRules)
        {
            rule.Enabled = enabled;
        }

        ApplyFilters();
        MessageBox.Show(_localization.Format("RuleEditor.CategoryDone", category, targetRules.Count, action), _localization.Text("RuleEditor.CategoryChangeTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void RefreshCategoryFilter()
    {
        var selected = cmbCategoryFilter.SelectedItem?.ToString() ?? AllCategoryText;
        var categories = _rules
            .Select(r => r.Category)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        _refreshingFilters = true;
        try
        {
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add(AllCategoryText);
            foreach (var category in categories)
            {
                cmbCategoryFilter.Items.Add(category);
            }

            var index = cmbCategoryFilter.Items.IndexOf(selected);
            cmbCategoryFilter.SelectedIndex = index >= 0 ? index : 0;
        }
        finally
        {
            _refreshingFilters = false;
        }
    }

    private static bool MatchesCategory(ReplacementRule rule, string category, string allCategoryText)
    {
        return category == allCategoryText || rule.Category == category;
    }

    private static bool MatchesSearch(ReplacementRule rule, string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return true;
        }

        return Contains(rule.Source, searchText)
            || Contains(rule.Target, searchText)
            || Contains(rule.Category, searchText)
            || Contains(rule.Note, searchText)
            || Contains(rule.RuleType, searchText)
            || Contains(rule.MatchType, searchText)
            || rule.Priority.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase);
    }

    private static bool Contains(string value, string searchText)
    {
        return value.Contains(searchText, StringComparison.OrdinalIgnoreCase);
    }

    private bool ValidateRuleTestsBeforeSave()
    {
        var enabledCases = _testCases.Where(testCase => testCase.Enabled).ToList();
        if (enabledCases.Count == 0)
        {
            return true;
        }

        var results = _ruleTestService.RunAll(enabledCases, _rules);
        var failed = results.Where(result => !result.Passed).ToList();
        if (failed.Count == 0)
        {
            return true;
        }

        var previewLines = failed.Take(5).Select(result => $" - {result.Name}").ToList();
        if (failed.Count > 5)
        {
            previewLines.Add(_localization.Format("RuleTests.MoreFailures", failed.Count - 5));
        }

        var details = $"{Environment.NewLine}{Environment.NewLine}{string.Join(Environment.NewLine, previewLines)}";
        var confirm = MessageBox.Show(
            _localization.Format("RuleTests.SaveFailed", failed.Count, details),
            _localization.Text("RuleTests.Title"),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
        return confirm == DialogResult.Yes;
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
