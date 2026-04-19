using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class LogSummaryService
{
    public List<UnmappableSummaryEntry> CreateSummary(IReadOnlyList<ReplacementLogEntry> logs)
    {
        return logs
            .Where(l => l.Status is "UnmappableFallback" or "Dropped")
            .GroupBy(l => new { l.Original, l.UnicodeCodePoint })
            .Select(g =>
            {
                var first = g.OrderBy(x => x.LineNumber).ThenBy(x => x.ColumnIndex).ThenBy(x => x.CharIndex).First();
                return new UnmappableSummaryEntry
                {
                    Character = g.Key.Original,
                    CharacterDisplay = TextDisplayHelper.ToVisibleText(g.Key.Original),
                    UnicodeCodePoint = g.Key.UnicodeCodePoint,
                    Count = g.Count(),
                    FirstFilePath = first.FilePath,
                    FirstLineNumber = first.LineNumber,
                    FirstColumnIndex = first.ColumnIndex,
                    SuggestedReplacement = Suggest(g.Key.Original)
                };
            })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.UnicodeCodePoint)
            .ToList();
    }

    private static string Suggest(string character)
    {
        return character switch
        {
            "−" => "-",
            "•" => "・",
            "髙" => "高",
            "﨑" => "崎",
            "邊" => "辺",
            "邉" => "辺",
            "濵" => "浜",
            "濱" => "浜",
            "繫" => "繋",
            _ => string.Empty
        };
    }
}
