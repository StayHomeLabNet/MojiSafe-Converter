using System.ComponentModel;
using System.Drawing;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class RuleSimulationForm : Form
{
    private readonly IReadOnlyList<ReplacementRule> _rules;
    private readonly TextReplacer _textReplacer = new();
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();
    private readonly List<RuleTestCase> _testCases;
    private BindingList<ReplacementLogEntry> _logs = [];
    private bool _hasSimulationResult;
    private RuleTestCase? _currentTestCase;
    private string _lastActualOutput = string.Empty;

    public RuleSimulationForm(IReadOnlyList<ReplacementRule> rules, IReadOnlyList<RuleTestCase>? testCases = null, RuleTestCase? initialTestCase = null)
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        ApplyLocalization();
        _rules = rules.Select(CloneRule).ToList();
        _testCases = testCases?.Select(CloneTestCase).ToList() ?? [];
        cmbOutputEncoding.Items.AddRange(EncodingCatalog.DisplayNames);
        cmbFallback.Items.AddRange(new object[] { "[U+XXXX]", "?", "〓", "Drop" });
        SelectComboValue(cmbOutputEncoding, "shift_jis");
        cmbFallback.SelectedIndex = 0;
        gridLogs.AutoGenerateColumns = true;
        gridLogs.DataSource = _logs;
        if (initialTestCase is not null)
        {
            LoadTestCase(initialTestCase);
        }
    }

    public IReadOnlyList<RuleTestCase> TestCases => _testCases.Select(CloneTestCase).ToList();

    public bool TestCasesChanged { get; private set; }

    private void ApplyLocalization()
    {
        Text = _localization.Text("RuleSimulation.Title");
        lblInput.Text = _localization.Text("RuleSimulation.Input");
        lblOutputEncoding.Text = _localization.Text("Main.OutputEncoding");
        lblFallback.Text = _localization.Text("Main.Fallback");
        lblAfterString.Text = _localization.Text("RuleSimulation.AfterString");
        lblAfterCharacter.Text = _localization.Text("RuleSimulation.AfterCharacter");
        lblAfterFallback.Text = _localization.Text("RuleSimulation.AfterFallback");
        lblExpected.Text = _localization.Text("RuleSimulation.Expected");
        lblDiff.Text = _localization.Text("RuleSimulation.Diff");
        lblLogs.Text = _localization.Text("RuleSimulation.Logs");
        lblStatus.Text = _localization.Format("RuleSimulation.Status", 0);
        btnRun.Text = _localization.Text("Common.Run");
        btnSaveAsTest.Text = _localization.Text("RuleSimulation.SaveTestCase");
        btnUpdateExpected.Text = _localization.Text("RuleSimulation.UpdateExpected");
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
            _lastActualOutput = result.AfterFallback;

            var expectedText = _currentTestCase?.ExpectedOutput ?? string.Empty;
            RenderDiffHighlight(rtbExpected, expectedText, _lastActualOutput, highlightExpected: true);
            RenderDiffHighlight(rtbAfterFallback, _lastActualOutput, expectedText, highlightExpected: false);
            rtbDiff.Text = BuildDiffText(expectedText, _lastActualOutput);

            _logs = new BindingList<ReplacementLogEntry>(result.Logs);
            gridLogs.DataSource = _logs;
            lblStatus.Text = _localization.Format("RuleSimulation.Status", result.Logs.Count);
            _hasSimulationResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _localization.Text("RuleSimulation.ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSaveAsTest_Click(object? sender, EventArgs e)
    {
        if (!_hasSimulationResult)
        {
            MessageBox.Show(_localization.Text("RuleSimulation.RunFirst"), _localization.Text("RuleTests.Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var testCase = new RuleTestCase
        {
            Name = $"{_localization.Text("RuleSimulation.CaseDefaultName")} {DateTime.Now:yyyyMMdd_HHmmss}",
            Input = txtInput.Text,
            ExpectedOutput = rtbAfterFallback.Text,
            OutputEncodingName = cmbOutputEncoding.SelectedItem?.ToString() ?? "shift_jis",
            FallbackMode = cmbFallback.SelectedItem?.ToString() ?? "[U+XXXX]",
            Enabled = true
        };

        using var form = new EditRuleTestCaseForm(testCase, "RuleTests.Case.AddTitle");
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _testCases.Add(form.TestCase);
        TestCasesChanged = true;
        MessageBox.Show(_localization.Text("RuleSimulation.TestCaseAdded"), _localization.Text("RuleTests.Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnUpdateExpected_Click(object? sender, EventArgs e)
    {
        if (!_hasSimulationResult || _currentTestCase is null)
        {
            MessageBox.Show(_localization.Text("RuleSimulation.RunFirst"), _localization.Text("RuleTests.Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var previousExpected = _currentTestCase.ExpectedOutput;
        var confirm = MessageBox.Show(
            _localization.Format("RuleSimulation.UpdateExpectedConfirm", previousExpected, _lastActualOutput),
            _localization.Text("RuleSimulation.UpdateExpected"),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
        {
            return;
        }

        _currentTestCase.ExpectedOutput = _lastActualOutput;
        var index = FindMatchingTestCaseIndex(_currentTestCase);
        if (index >= 0)
        {
            _testCases[index] = CloneTestCase(_currentTestCase);
            TestCasesChanged = true;
        }

        RenderDiffHighlight(rtbExpected, _currentTestCase.ExpectedOutput, _lastActualOutput, highlightExpected: true);
        RenderDiffHighlight(rtbAfterFallback, _lastActualOutput, _currentTestCase.ExpectedOutput, highlightExpected: false);
        rtbDiff.Text = BuildDiffText(_currentTestCase.ExpectedOutput, _lastActualOutput);

        MessageBox.Show(_localization.Text("RuleSimulation.ExpectedUpdated"), _localization.Text("RuleTests.Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void LoadTestCase(RuleTestCase testCase)
    {
        _currentTestCase = CloneTestCase(testCase);
        txtInput.Text = testCase.Input;
        RenderDiffHighlight(rtbExpected, testCase.ExpectedOutput, string.Empty, highlightExpected: true);
        rtbAfterFallback.Clear();
        rtbDiff.Clear();
        _lastActualOutput = string.Empty;
        SelectComboValue(cmbOutputEncoding, string.IsNullOrWhiteSpace(testCase.OutputEncodingName) ? "shift_jis" : testCase.OutputEncodingName);
        SelectComboValue(cmbFallback, string.IsNullOrWhiteSpace(testCase.FallbackMode) ? "[U+XXXX]" : testCase.FallbackMode);
    }

    private int FindMatchingTestCaseIndex(RuleTestCase testCase)
    {
        return _testCases.FindIndex(existing =>
            string.Equals(existing.Name, testCase.Name, StringComparison.Ordinal) &&
            string.Equals(existing.Input, testCase.Input, StringComparison.Ordinal) &&
            string.Equals(existing.OutputEncodingName, testCase.OutputEncodingName, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(existing.FallbackMode, testCase.FallbackMode, StringComparison.OrdinalIgnoreCase));
    }

    private string BuildDiffText(string expected, string actual)
    {
        if (string.IsNullOrEmpty(expected))
        {
            return _localization.Text("RuleSimulation.Diff.NoExpected");
        }

        if (string.Equals(expected, actual, StringComparison.Ordinal))
        {
            return _localization.Text("RuleSimulation.Diff.Match");
        }

        var maxLength = Math.Max(expected.Length, actual.Length);
        var lines = new List<string>
        {
            _localization.Text("RuleSimulation.Diff.Mismatch"),
            $"EXP: {expected}",
            $"ACT: {actual}",
            "POS:"
        };

        for (var i = 0; i < maxLength; i++)
        {
            var expectedChar = i < expected.Length ? expected[i].ToString() : "(end)";
            var actualChar = i < actual.Length ? actual[i].ToString() : "(end)";
            if (expectedChar == actualChar)
            {
                continue;
            }

            lines.Add($"  {i + 1}: {expectedChar} -> {actualChar}");
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static void RenderDiffHighlight(RichTextBox box, string primaryText, string compareText, bool highlightExpected)
    {
        box.Clear();
        box.Text = primaryText;
        box.SelectAll();
        box.SelectionColor = SystemColors.ControlText;
        box.SelectionBackColor = box.BackColor;

        var maxLength = Math.Max(primaryText.Length, compareText.Length);
        for (var i = 0; i < maxLength; i++)
        {
            var primaryChar = i < primaryText.Length ? primaryText[i] : '\0';
            var compareChar = i < compareText.Length ? compareText[i] : '\0';
            if (primaryChar == compareChar || i >= primaryText.Length)
            {
                continue;
            }

            box.Select(i, 1);
            box.SelectionBackColor = highlightExpected ? Color.MistyRose : Color.Honeydew;
            box.SelectionColor = highlightExpected ? Color.DarkRed : Color.DarkGreen;
        }

        box.Select(0, 0);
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

    private static RuleTestCase CloneTestCase(RuleTestCase source)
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
