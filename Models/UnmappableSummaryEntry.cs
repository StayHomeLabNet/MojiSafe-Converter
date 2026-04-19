namespace MojiSafe_Converter.Models;

public sealed class UnmappableSummaryEntry
{
    public string Character { get; set; } = string.Empty;
    public string CharacterDisplay { get; set; } = string.Empty;
    public string UnicodeCodePoint { get; set; } = string.Empty;
    public int Count { get; set; }
    public string FirstFilePath { get; set; } = string.Empty;
    public int FirstLineNumber { get; set; }
    public int FirstColumnIndex { get; set; }
    public string SuggestedReplacement { get; set; } = string.Empty;
}
