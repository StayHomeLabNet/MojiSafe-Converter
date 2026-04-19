namespace MojiSafe_Converter.Models;

public sealed class ReplacementSimulationResult
{
    public string OriginalText { get; init; } = string.Empty;
    public string AfterStringReplacement { get; init; } = string.Empty;
    public string AfterCharacterReplacement { get; init; } = string.Empty;
    public string AfterFallback { get; init; } = string.Empty;
    public List<ReplacementLogEntry> Logs { get; init; } = [];
}
