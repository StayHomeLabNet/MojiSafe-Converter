namespace MojiSafe_Converter.Models;

public sealed class ProcessingReportDocument
{
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string Mode { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
    public bool IsPreview { get; set; }
    public string InputPath { get; set; } = string.Empty;
    public string OutputPath { get; set; } = string.Empty;
    public string InputFolderPath { get; set; } = string.Empty;
    public string OutputFolderPath { get; set; } = string.Empty;
    public string WorksheetName { get; set; } = string.Empty;
    public string InputEncodingName { get; set; } = string.Empty;
    public string OutputEncodingName { get; set; } = string.Empty;
    public string FallbackMode { get; set; } = string.Empty;
    public string NamingPattern { get; set; } = string.Empty;
    public string PresetName { get; set; } = string.Empty;
    public int ProcessedFileCount { get; set; }
    public int SuccessFileCount { get; set; }
    public int FailedFileCount { get; set; }
    public int LogCount { get; set; }
    public int ReplacementCount { get; set; }
    public int UnmappableTypeCount { get; set; }
    public int UnmappableOccurrenceCount { get; set; }
    public int ChangedLineCount { get; set; }
    public string LogFilePath { get; set; } = string.Empty;
    public string BatchErrorFilePath { get; set; } = string.Empty;
    public List<UnmappableSummaryEntry> Summary { get; set; } = [];
    public List<BatchSummaryEntry> BatchSummary { get; set; } = [];
}
