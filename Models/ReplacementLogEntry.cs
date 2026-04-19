namespace MojiSafe_Converter.Models;

public sealed class ReplacementLogEntry
{
    public string FilePath { get; set; } = string.Empty;
    public int LineNumber { get; set; }
    public int ColumnIndex { get; set; }
    public int CharIndex { get; set; }
    public string Original { get; set; } = string.Empty;
    public string OriginalDisplay { get; set; } = string.Empty;
    public string Replacement { get; set; } = string.Empty;
    public string ReplacementDisplay { get; set; } = string.Empty;
    public string UnicodeCodePoint { get; set; } = string.Empty;
    public string ContextBefore { get; set; } = string.Empty;
    public string ContextAfter { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string RuleType { get; set; } = string.Empty;
    public string RuleSource { get; set; } = string.Empty;
    public string RuleCategory { get; set; } = string.Empty;
    public string RuleNote { get; set; } = string.Empty;
    public string MatchType { get; set; } = string.Empty;
    public int Priority { get; set; }
}
