namespace MojiSafe_Converter.Models;

public sealed class RuleTestResult
{
    public string Name { get; set; } = string.Empty;
    public bool Passed { get; set; }
    public string Input { get; set; } = string.Empty;
    public string ExpectedOutput { get; set; } = string.Empty;
    public string ActualOutput { get; set; } = string.Empty;
    public string OutputEncodingName { get; set; } = string.Empty;
    public string FallbackMode { get; set; } = string.Empty;
    public int LogCount { get; set; }
}
