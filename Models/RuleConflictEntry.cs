namespace MojiSafe_Converter.Models;

public sealed class RuleConflictEntry
{
    public string Severity { get; set; } = string.Empty;
    public string ConflictType { get; set; } = string.Empty;
    public string PrimaryRule { get; set; } = string.Empty;
    public string RelatedRule { get; set; } = string.Empty;
    public string SampleInput { get; set; } = string.Empty;
    public string AfterStringReplacement { get; set; } = string.Empty;
    public string FinalOutput { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}
