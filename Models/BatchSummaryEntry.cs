namespace MojiSafe_Converter.Models;

public sealed class BatchSummaryEntry
{
    public string Status { get; set; } = string.Empty;
    public string InputFilePath { get; set; } = string.Empty;
    public string OutputFilePath { get; set; } = string.Empty;
    public int ReplacementCount { get; set; }
    public int UnmappableCount { get; set; }
    public int LogCount { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}
