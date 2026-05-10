namespace MojiSafe_Converter.Models;

public enum CheckOutcome
{
    Safe,
    Warning,
    Unsafe
}

public sealed class ConversionCheckResult
{
    public CheckOutcome Outcome { get; set; }
    public int ReplacementCount { get; set; }
    public int UnmappableTypeCount { get; set; }
    public int UnmappableOccurrenceCount { get; set; }
    public int ChangedLineCount { get; set; }
}
