using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class RuleTestService
{
    private readonly TextReplacer _textReplacer = new();

    public List<RuleTestResult> RunAll(IReadOnlyList<RuleTestCase> cases, IReadOnlyList<ReplacementRule> rules)
    {
        var results = new List<RuleTestResult>();
        foreach (var testCase in cases.Where(testCase => testCase.Enabled))
        {
            results.Add(Run(testCase, rules));
        }

        return results;
    }

    public RuleTestResult Run(RuleTestCase testCase, IReadOnlyList<ReplacementRule> rules)
    {
        var options = new ProcessingOptions
        {
            OutputEncodingName = testCase.OutputEncodingName,
            FallbackMode = testCase.FallbackMode
        };
        var strictEncoding = EncodingCatalog.GetEncoding(options.OutputEncodingName, strict: true);
        var simulation = _textReplacer.Simulate(testCase.Input, rules, options, strictEncoding);

        return new RuleTestResult
        {
            Name = testCase.Name,
            Passed = string.Equals(testCase.ExpectedOutput, simulation.AfterFallback, StringComparison.Ordinal),
            Input = testCase.Input,
            ExpectedOutput = testCase.ExpectedOutput,
            ActualOutput = simulation.AfterFallback,
            OutputEncodingName = testCase.OutputEncodingName,
            FallbackMode = testCase.FallbackMode,
            LogCount = simulation.Logs.Count
        };
    }
}
