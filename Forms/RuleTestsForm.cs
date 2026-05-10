using System.ComponentModel;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class RuleTestsForm : Form
{
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();
    private readonly RuleTestService _ruleTestService = new();
    private readonly List<ReplacementRule> _rules;
    private readonly BindingList<RuleTestCase> _cases;
    private readonly BindingList<RuleTestResult> _visibleResults = [];
    private List<RuleTestResult> _allResults = [];

    public RuleTestsForm(IReadOnlyList<RuleTestCase> cases, IReadOnlyList<ReplacementRule> rules)
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        _rules = rules.Select(CloneRule).ToList();
        _cases = new BindingList<RuleTestCase>(cases.Select(CloneCase).ToList());
        gridCases.AutoGenerateColumns = true;
        gridCases.DataSource = _cases;
        gridResults.AutoGenerateColumns = true;
        gridResults.DataSource = _visibleResults;
        ApplyLocalization();
        RefreshStatus();
    }

    public IReadOnlyList<RuleTestCase> TestCases => _cases.Select(CloneCase).ToList();

    private void ApplyLocalization()
    {
        Text = _localization.Text("RuleTests.Title");
        lblCases.Text = _localization.Text("RuleTests.Cases");
        lblResults.Text = _localization.Text("RuleTests.Results");
        btnAdd.Text = _localization.Text("Common.Add");
        btnEdit.Text = _localization.Text("Common.Edit");
        btnDelete.Text = _localization.Text("Common.Delete");
        btnSimulate.Text = _localization.Text("RuleTests.Simulate");
        btnRunAll.Text = _localization.Text("RuleTests.RunAll");
        btnInspectFailure.Text = _localization.Text("RuleTests.InspectFailure");
        chkFailuresOnly.Text = _localization.Text("RuleTests.FailuresOnly");
        btnSave.Text = _localization.Text("Common.Save");
        btnClose.Text = _localization.Text("Common.Close");
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var form = new EditRuleTestCaseForm(new RuleTestCase(), "RuleTests.Case.AddTitle");
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _cases.Add(form.TestCase);
            RefreshStatus();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (gridCases.CurrentRow?.DataBoundItem is not RuleTestCase testCase)
        {
            return;
        }

        var index = _cases.IndexOf(testCase);
        using var form = new EditRuleTestCaseForm(testCase, "RuleTests.Case.EditTitle");
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _cases[index] = form.TestCase;
            RefreshStatus();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (gridCases.CurrentRow?.DataBoundItem is not RuleTestCase testCase)
        {
            return;
        }

        _cases.Remove(testCase);
        RefreshStatus();
    }

    private void BtnRunAll_Click(object? sender, EventArgs e)
    {
        RunAll();
    }

    private void BtnInspectFailure_Click(object? sender, EventArgs e)
    {
        OpenSelectedResultInSimulator();
    }

    private void BtnSimulate_Click(object? sender, EventArgs e)
    {
        if (gridCases.CurrentRow?.DataBoundItem is not RuleTestCase testCase)
        {
            return;
        }

        using var form = new RuleSimulationForm(_rules, _cases.ToList(), testCase);
        form.ShowDialog(this);
        if (!form.TestCasesChanged)
        {
            return;
        }

        _cases.RaiseListChangedEvents = false;
        _cases.Clear();
        foreach (var item in form.TestCases)
        {
            _cases.Add(item);
        }

        _cases.RaiseListChangedEvents = true;
        _cases.ResetBindings();
        RefreshStatus();
    }

    private void ChkFailuresOnly_CheckedChanged(object? sender, EventArgs e)
    {
        ApplyResultFilter();
    }

    private void GridResults_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        OpenSelectedResultInSimulator();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    public List<RuleTestResult> RunAll()
    {
        var results = _ruleTestService.RunAll(_cases.ToList(), _rules);
        _allResults = results;
        ApplyResultFilter();
        RefreshStatus(results);
        return results;
    }

    private void RefreshStatus(IReadOnlyList<RuleTestResult>? results = null)
    {
        results ??= _allResults;
        var passCount = results.Count(result => result.Passed);
        var failCount = results.Count - passCount;
        lblStatus.Text = _localization.Format("RuleTests.Status", _cases.Count, passCount, failCount);
    }

    private void ApplyResultFilter()
    {
        var filtered = chkFailuresOnly.Checked
            ? _allResults.Where(result => !result.Passed).ToList()
            : _allResults.ToList();

        _visibleResults.Clear();
        foreach (var result in filtered)
        {
            _visibleResults.Add(result);
        }
    }

    private void OpenSelectedResultInSimulator()
    {
        if (gridResults.CurrentRow?.DataBoundItem is not RuleTestResult result || result.Passed)
        {
            return;
        }

        var testCase = new RuleTestCase
        {
            Name = result.Name,
            Input = result.Input,
            ExpectedOutput = result.ExpectedOutput,
            OutputEncodingName = result.OutputEncodingName,
            FallbackMode = result.FallbackMode,
            Enabled = true
        };

        using var form = new RuleSimulationForm(_rules, _cases.ToList(), testCase);
        form.ShowDialog(this);
        if (!form.TestCasesChanged)
        {
            return;
        }

        _cases.RaiseListChangedEvents = false;
        _cases.Clear();
        foreach (var item in form.TestCases)
        {
            _cases.Add(item);
        }

        _cases.RaiseListChangedEvents = true;
        _cases.ResetBindings();
        RefreshStatus();
    }

    private static RuleTestCase CloneCase(RuleTestCase source)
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

    private static ReplacementRule CloneRule(ReplacementRule source)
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
