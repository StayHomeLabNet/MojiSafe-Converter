using System.Globalization;
using System.Text;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class ReplacementSuggestionService
{
    private static readonly Dictionary<string, string> KnownSuggestions = new(StringComparer.Ordinal)
    {
        ["髙"] = "高",
        ["﨑"] = "崎",
        ["嵜"] = "崎",
        ["邊"] = "辺",
        ["邉"] = "辺",
        ["濵"] = "浜",
        ["濱"] = "浜",
        ["神"] = "神",
        ["塚"] = "塚",
        ["德"] = "徳",
        ["榮"] = "栄",
        ["眞"] = "真",
        ["羽"] = "羽",
        ["齋"] = "斎",
        ["齊"] = "斉",
        ["澤"] = "沢",
        ["嶋"] = "島",
        ["國"] = "国",
        ["廣"] = "広",
        ["關"] = "関",
        ["龜"] = "亀",
        ["櫻"] = "桜",
        ["壽"] = "寿",
        ["曾"] = "曽",
        ["冨"] = "富",
        ["峯"] = "峰",
        ["槇"] = "槙",
        ["舘"] = "館",
        ["薗"] = "園",
        ["㈱"] = "(株)",
        ["㈲"] = "(有)",
        ["㍿"] = "株式会社",
        ["℡"] = "TEL",
        ["№"] = "No.",
        ["€"] = "EUR",
        ["£"] = "ポンド",
        ["¢"] = "セント",
        ["−"] = "-",
        ["—"] = "-",
        ["―"] = "-",
        ["‐"] = "-",
        ["‒"] = "-",
        ["•"] = "・",
        ["·"] = "・",
        ["⋅"] = "・",
        ["…"] = "...",
        ["‥"] = "..",
        ["“"] = "\"",
        ["”"] = "\"",
        ["‘"] = "'",
        ["’"] = "'",
        ["　"] = " ",
        ["〜"] = "～",
        ["㎏"] = "kg",
        ["㎜"] = "mm",
        ["㎝"] = "cm",
        ["㎡"] = "m2",
        ["ヶ"] = "ケ",
        ["ヵ"] = "カ",
        ["\u202A"] = "",
        ["\u202B"] = "",
        ["\u202C"] = "",
        ["\u202D"] = "",
        ["\u202E"] = "",
        ["\u2066"] = "",
        ["\u2067"] = "",
        ["\u2068"] = "",
        ["\u2069"] = "",
        ["\u200B"] = "",
        ["\u200C"] = "",
        ["\u200D"] = "",
        ["\u2060"] = ""
    };

    public List<UnmappableSummaryEntry> CreateSuggestions(IReadOnlyList<UnmappableSummaryEntry> entries)
    {
        return entries
            .Select(entry => new UnmappableSummaryEntry
            {
                Character = entry.Character,
                CharacterDisplay = entry.CharacterDisplay,
                UnicodeCodePoint = entry.UnicodeCodePoint,
                Count = entry.Count,
                FirstFilePath = entry.FirstFilePath,
                FirstLineNumber = entry.FirstLineNumber,
                FirstColumnIndex = entry.FirstColumnIndex,
                SuggestedReplacement = Suggest(entry.Character)
            })
            .ToList();
    }

    public string Suggest(string source)
    {
        if (string.IsNullOrEmpty(source))
        {
            return string.Empty;
        }

        if (KnownSuggestions.TryGetValue(source, out var known))
        {
            return known;
        }

        var normalized = source.Normalize(NormalizationForm.FormKC);
        if (!string.Equals(normalized, source, StringComparison.Ordinal) && IsSafeSuggestion(normalized))
        {
            return normalized;
        }

        return string.Empty;
    }

    private static bool IsSafeSuggestion(string candidate)
    {
        if (string.IsNullOrEmpty(candidate))
        {
            return false;
        }

        return candidate.All(ch =>
        {
            var category = char.GetUnicodeCategory(ch);
            return category is not UnicodeCategory.Control and not UnicodeCategory.Format and not UnicodeCategory.Surrogate;
        });
    }
}
