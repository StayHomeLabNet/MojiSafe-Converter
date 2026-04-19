namespace MojiSafe_Converter.Models;

public sealed class ProcessingProgress
{
    public string Stage { get; init; } = string.Empty;
    public string CurrentFilePath { get; init; } = string.Empty;
    public int Current { get; init; }
    public int Total { get; init; }
    public bool IsIndeterminate { get; init; }
}
