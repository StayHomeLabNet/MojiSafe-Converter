using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.FileIO;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class RuleCsvImportResult
{
    public int AddedCount { get; init; }
    public int UpdatedCount { get; init; }
    public int SkippedCount { get; init; }
    public List<string> Errors { get; init; } = [];
}

public sealed class RuleCsvService
{
    private static readonly string[] Headers =
    [
        "Source",
        "Target",
        "Category",
        "Note",
        "Enabled",
        "RuleType",
        "MatchType",
        "Priority"
    ];

    public void Export(string filePath, IReadOnlyList<ReplacementRule> rules)
    {
        using var writer = new StreamWriter(filePath, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        writer.WriteLine(string.Join(",", Headers.Select(EscapeCsv)));
        foreach (var rule in rules)
        {
            writer.WriteLine(string.Join(",", new[]
            {
                EscapeCsv(rule.Source),
                EscapeCsv(rule.Target),
                CsvSecurityHelper.EscapeSafeCsv(rule.Category),
                CsvSecurityHelper.EscapeSafeCsv(rule.Note),
                rule.Enabled ? "true" : "false",
                EscapeCsv(rule.RuleType),
                EscapeCsv(rule.MatchType),
                rule.Priority.ToString()
            }));
        }
    }

    public RuleCsvImportResult ImportAndMerge(string filePath, IList<ReplacementRule> rules)
    {
        using var parser = new TextFieldParser(filePath, Encoding.UTF8)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = false
        };
        parser.SetDelimiters(",");

        var result = new RuleCsvImportResult();
        if (parser.EndOfData)
        {
            result.Errors.Add("CSVが空です。");
            return result;
        }

        var header = parser.ReadFields() ?? [];
        if (!IsExpectedHeader(header))
        {
            result.Errors.Add("CSVヘッダーが不正です。Source,Target,Category,Note,Enabled,RuleType,MatchType,Priority の順で出力したCSVを指定してください。");
            return result;
        }

        var added = 0;
        var updated = 0;
        var skipped = 0;
        var lineNumber = 1;
        while (!parser.EndOfData)
        {
            lineNumber++;
            var fields = parser.ReadFields() ?? [];
            if (fields.Length != Headers.Length)
            {
                skipped++;
                result.Errors.Add($"{lineNumber}行目: 列数が不正です。");
                continue;
            }

            if (!TryCreateRule(fields, lineNumber, out var rule, out var error))
            {
                skipped++;
                result.Errors.Add(error);
                continue;
            }

            var existingIndex = FindExistingIndex(rules, rule);
            if (existingIndex >= 0)
            {
                rules[existingIndex] = rule;
                updated++;
            }
            else
            {
                rules.Add(rule);
                added++;
            }
        }

        return new RuleCsvImportResult
        {
            AddedCount = added,
            UpdatedCount = updated,
            SkippedCount = skipped,
            Errors = result.Errors
        };
    }

    private static bool IsExpectedHeader(IReadOnlyList<string> header)
    {
        if (header.Count != Headers.Length)
        {
            return false;
        }

        return !Headers.Where((t, i) => !string.Equals(header[i], t, StringComparison.OrdinalIgnoreCase)).Any();
    }

    private static bool TryCreateRule(string[] fields, int lineNumber, out ReplacementRule rule, out string error)
    {
        rule = new ReplacementRule
        {
            Source = fields[0],
            Target = fields[1],
            Category = fields[2],
            Note = fields[3],
            Enabled = ParseEnabled(fields[4]),
            RuleType = NormalizeRuleType(fields[5]),
            MatchType = NormalizeMatchType(fields[6])
        };
        error = string.Empty;

        if (string.IsNullOrEmpty(rule.Source))
        {
            error = $"{lineNumber}行目: Source が空です。";
            return false;
        }

        if (rule.RuleType == RuleTypes.Character && !EncodingChecker.IsSingleScalar(rule.Source))
        {
            error = $"{lineNumber}行目: Character ルールの Source は1文字にしてください。";
            return false;
        }

        if (rule.RuleType == RuleTypes.Regex)
        {
            try
            {
                _ = new Regex(rule.Source, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
            }
            catch (Exception ex)
            {
                error = $"{lineNumber}行目: Regex パターンが不正です。{ex.Message}";
                return false;
            }
        }

        if (!int.TryParse(fields[7], out var priority))
        {
            error = $"{lineNumber}行目: Priority が数値ではありません。";
            return false;
        }

        rule.Priority = priority;
        return true;
    }

    private static bool ParseEnabled(string value)
    {
        return value.Trim().Equals("true", StringComparison.OrdinalIgnoreCase)
            || value.Trim().Equals("1", StringComparison.OrdinalIgnoreCase)
            || value.Trim().Equals("yes", StringComparison.OrdinalIgnoreCase)
            || value.Trim().Equals("y", StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizeRuleType(string value)
    {
        if (value.Trim().Equals(RuleTypes.Regex, StringComparison.OrdinalIgnoreCase))
        {
            return RuleTypes.Regex;
        }

        return value.Trim().Equals(RuleTypes.String, StringComparison.OrdinalIgnoreCase)
            ? RuleTypes.String
            : RuleTypes.Character;
    }

    private static string NormalizeMatchType(string value)
    {
        return value.Trim().Equals(MatchTypes.Exact, StringComparison.OrdinalIgnoreCase)
            ? MatchTypes.Exact
            : MatchTypes.Contains;
    }

    private static int FindExistingIndex(IList<ReplacementRule> rules, ReplacementRule importedRule)
    {
        for (var i = 0; i < rules.Count; i++)
        {
            if (rules[i].RuleType == importedRule.RuleType && rules[i].Source == importedRule.Source)
            {
                return i;
            }
        }

        return -1;
    }

    private static string EscapeCsv(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
