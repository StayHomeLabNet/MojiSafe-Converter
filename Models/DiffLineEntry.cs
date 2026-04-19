namespace MojiSafe_Converter.Models;

public sealed class DiffLineEntry
{
    public string FilePath { get; set; } = string.Empty;
    public int LineNumber { get; set; }
    public string OriginalText { get; set; } = string.Empty;
    public string ReplacedText { get; set; } = string.Empty;
}
