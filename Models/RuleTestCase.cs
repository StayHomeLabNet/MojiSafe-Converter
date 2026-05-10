namespace MojiSafe_Converter.Models;

public sealed class RuleTestCase
{
    public string Name { get; set; } = string.Empty;
    public string Input { get; set; } = string.Empty;
    public string ExpectedOutput { get; set; } = string.Empty;
    public string OutputEncodingName { get; set; } = "shift_jis";
    public string FallbackMode { get; set; } = "[U+XXXX]";
    public bool Enabled { get; set; } = true;
}
