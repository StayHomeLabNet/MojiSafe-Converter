namespace MojiSafe_Converter.Models;

public sealed class RuleHistoryDiffEntry
{
    public string ChangeType { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string OldTarget { get; set; } = string.Empty;
    public string NewTarget { get; set; } = string.Empty;
    public string RuleType { get; set; } = string.Empty;
    public string MatchType { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public int OldPriority { get; set; }
    public int NewPriority { get; set; }
    public bool OldEnabled { get; set; }
    public bool NewEnabled { get; set; }
}
