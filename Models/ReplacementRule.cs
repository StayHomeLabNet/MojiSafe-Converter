namespace MojiSafe_Converter.Models;

public sealed class ReplacementRule
{
    public string Source { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
    public string RuleType { get; set; } = RuleTypes.Character;
    public string MatchType { get; set; } = MatchTypes.Contains;
    public int Priority { get; set; }
}

public static class RuleTypes
{
    public const string Character = "Character";
    public const string String = "String";
    public const string Regex = "Regex";
}

public static class MatchTypes
{
    public const string Contains = "Contains";
    public const string Exact = "Exact";
}
