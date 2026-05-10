using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class ConversionCheckService
{
    public ConversionCheckResult Create(ProcessingResult result)
    {
        var replacementCount = result.Logs.Count(log => log.Status == "ReplacedByRule");
        var unmappableOccurrenceCount = result.Summary.Sum(entry => entry.Count);
        var outcome = unmappableOccurrenceCount > 0
            ? CheckOutcome.Unsafe
            : replacementCount > 0
                ? CheckOutcome.Warning
                : CheckOutcome.Safe;

        return new ConversionCheckResult
        {
            Outcome = outcome,
            ReplacementCount = replacementCount,
            UnmappableTypeCount = result.Summary.Count,
            UnmappableOccurrenceCount = unmappableOccurrenceCount,
            ChangedLineCount = result.DiffLines.Count
        };
    }
}
