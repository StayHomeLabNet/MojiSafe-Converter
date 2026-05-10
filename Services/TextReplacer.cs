using System.Buffers;
using System.Text;
using System.Text.RegularExpressions;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class TextReplacer
{
    private readonly EncodingChecker _encodingChecker = new();
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(1);

    public string Replace(
        string input,
        IReadOnlyList<ReplacementRule> rules,
        ProcessingOptions options,
        Encoding strictOutputEncoding,
        string filePath,
        int lineNumber,
        int columnIndex,
        IList<ReplacementLogEntry> logs)
    {
        var afterStringRules = ApplyStringRules(input, rules, filePath, lineNumber, columnIndex, logs);
        return ApplyCharacterRulesAndFallback(afterStringRules, rules, options, strictOutputEncoding, filePath, lineNumber, columnIndex, logs);
    }

    public ReplacementSimulationResult Simulate(
        string input,
        IReadOnlyList<ReplacementRule> rules,
        ProcessingOptions options,
        Encoding strictOutputEncoding)
    {
        var logs = new List<ReplacementLogEntry>();
        var afterStringRules = ApplyStringRules(input, rules, "simulation", 1, 0, logs);
        var afterCharacterRules = ApplyCharacterRulesOnly(afterStringRules, rules, "simulation", 1, 0, logs);
        var afterFallback = ApplyFallbackOnly(afterCharacterRules, options, strictOutputEncoding, "simulation", 1, 0, logs);

        return new ReplacementSimulationResult
        {
            OriginalText = input,
            AfterStringReplacement = afterStringRules,
            AfterCharacterReplacement = afterCharacterRules,
            AfterFallback = afterFallback,
            Logs = logs
        };
    }

    private static string ApplyStringRules(
        string input,
        IReadOnlyList<ReplacementRule> rules,
        string filePath,
        int lineNumber,
        int columnIndex,
        IList<ReplacementLogEntry> logs)
    {
        var result = input;
        var regexRules = rules
            .Where(r => r.Enabled && r.RuleType == RuleTypes.Regex && !string.IsNullOrEmpty(r.Source))
            .OrderBy(r => r.Priority)
            .ThenByDescending(r => r.Source.Length)
            .ToList();

        foreach (var rule in regexRules)
        {
            var regex = new Regex(rule.Source, RegexOptions.CultureInvariant, RegexTimeout);
            result = regex.Replace(
                result,
                match =>
                {
                    var replacement = match.Result(rule.Target);
                    logs.Add(CreateLog(filePath, lineNumber, columnIndex, match.Index, result, match.Value, replacement, "ReplacedByRule", rule));
                    return replacement;
                });
        }

        var stringRules = rules
            .Where(r => r.Enabled && r.RuleType == RuleTypes.String && !string.IsNullOrEmpty(r.Source))
            .OrderBy(r => r.Priority)
            .ThenByDescending(r => r.Source.Length)
            .ToList();

        foreach (var rule in stringRules)
        {
            if (rule.MatchType == MatchTypes.Exact)
            {
                if (result == rule.Source)
                {
                    logs.Add(CreateLog(filePath, lineNumber, columnIndex, 0, result, rule.Source, rule.Target, "ReplacedByRule", rule));
                    result = rule.Target;
                }

                continue;
            }

            var startIndex = 0;
            while (startIndex <= result.Length)
            {
                var foundIndex = result.IndexOf(rule.Source, startIndex, StringComparison.Ordinal);
                if (foundIndex < 0)
                {
                    break;
                }

                logs.Add(CreateLog(filePath, lineNumber, columnIndex, foundIndex, result, rule.Source, rule.Target, "ReplacedByRule", rule));
                result = result.Remove(foundIndex, rule.Source.Length).Insert(foundIndex, rule.Target);
                startIndex = foundIndex + rule.Target.Length;
            }
        }

        return result;
    }

    private string ApplyCharacterRulesAndFallback(
        string input,
        IReadOnlyList<ReplacementRule> rules,
        ProcessingOptions options,
        Encoding strictOutputEncoding,
        string filePath,
        int lineNumber,
        int columnIndex,
        IList<ReplacementLogEntry> logs)
    {
        var characterRules = rules
            .Where(r => r.Enabled && r.RuleType == RuleTypes.Character && IsSingleRune(r.Source))
            .OrderBy(r => r.Priority)
            .ThenByDescending(r => r.Source.Length)
            .GroupBy(r => r.Source)
            .ToDictionary(g => g.Key, g => g.First());

        var builder = new StringBuilder(input.Length);
        var i = 0;
        while (i < input.Length)
        {
            var original = ReadNextScalar(input, i, out var consumed);
            if (characterRules.TryGetValue(original, out var rule))
            {
                logs.Add(CreateLog(filePath, lineNumber, columnIndex, i, input, original, rule.Target, "ReplacedByRule", rule));
                AppendWithFallback(rule.Target, original, options, strictOutputEncoding, filePath, lineNumber, columnIndex, i, logs, builder, input);
                i += consumed;
                continue;
            }

            AppendWithFallback(original, original, options, strictOutputEncoding, filePath, lineNumber, columnIndex, i, logs, builder, input);
            i += consumed;
        }

        return builder.ToString();
    }

    private static string ApplyCharacterRulesOnly(
        string input,
        IReadOnlyList<ReplacementRule> rules,
        string filePath,
        int lineNumber,
        int columnIndex,
        IList<ReplacementLogEntry> logs)
    {
        var characterRules = rules
            .Where(r => r.Enabled && r.RuleType == RuleTypes.Character && IsSingleRune(r.Source))
            .OrderBy(r => r.Priority)
            .ThenByDescending(r => r.Source.Length)
            .GroupBy(r => r.Source)
            .ToDictionary(g => g.Key, g => g.First());

        var builder = new StringBuilder(input.Length);
        var i = 0;
        while (i < input.Length)
        {
            var original = ReadNextScalar(input, i, out var consumed);
            if (characterRules.TryGetValue(original, out var rule))
            {
                logs.Add(CreateLog(filePath, lineNumber, columnIndex, i, input, original, rule.Target, "ReplacedByRule", rule));
                builder.Append(rule.Target);
                i += consumed;
                continue;
            }

            builder.Append(original);
            i += consumed;
        }

        return builder.ToString();
    }

    private string ApplyFallbackOnly(
        string input,
        ProcessingOptions options,
        Encoding strictOutputEncoding,
        string filePath,
        int lineNumber,
        int columnIndex,
        IList<ReplacementLogEntry> logs)
    {
        var builder = new StringBuilder(input.Length);
        var i = 0;
        while (i < input.Length)
        {
            var original = ReadNextScalar(input, i, out var consumed);
            AppendWithFallback(original, original, options, strictOutputEncoding, filePath, lineNumber, columnIndex, i, logs, builder, input);
            i += consumed;
        }

        return builder.ToString();
    }

    private static bool IsSingleRune(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        var status = Rune.DecodeFromUtf16(value.AsSpan(), out _, out var consumed);
        return status == OperationStatus.Done && consumed == value.Length;
    }

    private static string ReadNextScalar(string value, int index, out int consumed)
    {
        var status = Rune.DecodeFromUtf16(value.AsSpan(index), out var rune, out consumed);
        if (status == OperationStatus.Done)
        {
            return rune.ToString();
        }

        consumed = 1;
        return value[index].ToString();
    }

    private void AppendWithFallback(
        string candidate,
        string original,
        ProcessingOptions options,
        Encoding strictOutputEncoding,
        string filePath,
        int lineNumber,
        int columnIndex,
        int charIndex,
        IList<ReplacementLogEntry> logs,
        StringBuilder builder,
        string contextText = "")
    {
        if (_encodingChecker.CanEncode(candidate, strictOutputEncoding))
        {
            builder.Append(candidate);
            return;
        }

        var replacement = GetSafeFallback(original, options.FallbackMode, strictOutputEncoding);
        var status = options.FallbackMode == "Drop" ? "Dropped" : "UnmappableFallback";
        logs.Add(CreateFallbackLog(filePath, lineNumber, columnIndex, charIndex, contextText, original, replacement, status, options.FallbackMode));

        if (options.FallbackMode != "Drop")
        {
            builder.Append(replacement);
        }
    }

    private static string GetFallback(string original, string fallbackMode)
    {
        return fallbackMode switch
        {
            "[U+XXXX]" => $"[{EncodingChecker.ToCodePoint(original)}]",
            "?" => "?",
            "〓" => "〓",
            "Drop" => string.Empty,
            _ => $"[{EncodingChecker.ToCodePoint(original)}]"
        };
    }

    private string GetSafeFallback(string original, string fallbackMode, Encoding strictOutputEncoding)
    {
        var replacement = GetFallback(original, fallbackMode);
        if (fallbackMode == "Drop" || _encodingChecker.CanEncode(replacement, strictOutputEncoding))
        {
            return replacement;
        }

        if (_encodingChecker.CanEncode("?", strictOutputEncoding))
        {
            return "?";
        }

        return string.Empty;
    }

    private static ReplacementLogEntry CreateLog(
        string filePath,
        int lineNumber,
        int columnIndex,
        int charIndex,
        string contextText,
        string original,
        string replacement,
        string status,
        ReplacementRule rule)
    {
        return new ReplacementLogEntry
        {
            FilePath = filePath,
            LineNumber = lineNumber,
            ColumnIndex = columnIndex,
            CharIndex = charIndex,
            Original = original,
            OriginalDisplay = TextDisplayHelper.ToVisibleText(original),
            Replacement = replacement,
            ReplacementDisplay = TextDisplayHelper.ToVisibleText(replacement),
            UnicodeCodePoint = EncodingChecker.ToCodePoint(original),
            ContextBefore = GetContextBefore(contextText, charIndex),
            ContextAfter = GetContextAfter(contextText, charIndex + original.Length),
            Status = status,
            RuleType = rule.RuleType,
            RuleSource = TextDisplayHelper.ToVisibleText(rule.Source),
            RuleCategory = rule.Category,
            RuleNote = rule.Note,
            MatchType = rule.MatchType,
            Priority = rule.Priority
        };
    }

    private static ReplacementLogEntry CreateFallbackLog(
        string filePath,
        int lineNumber,
        int columnIndex,
        int charIndex,
        string contextText,
        string original,
        string replacement,
        string status,
        string fallbackMode)
    {
        return new ReplacementLogEntry
        {
            FilePath = filePath,
            LineNumber = lineNumber,
            ColumnIndex = columnIndex,
            CharIndex = charIndex,
            Original = original,
            OriginalDisplay = TextDisplayHelper.ToVisibleText(original),
            Replacement = replacement,
            ReplacementDisplay = TextDisplayHelper.ToVisibleText(replacement),
            UnicodeCodePoint = EncodingChecker.ToCodePoint(original),
            ContextBefore = GetContextBefore(contextText, charIndex),
            ContextAfter = GetContextAfter(contextText, charIndex + original.Length),
            Status = status,
            RuleType = RuleTypes.Character,
            RuleSource = "Fallback",
            RuleCategory = "Fallback",
            RuleNote = $"FallbackMode={fallbackMode}",
            MatchType = string.Empty,
            Priority = 0
        };
    }

    private static string GetContextBefore(string text, int index)
    {
        if (string.IsNullOrEmpty(text) || index <= 0)
        {
            return string.Empty;
        }

        var start = MoveBackByScalars(text, index, 10);
        return TextDisplayHelper.ToVisibleText(text.Substring(start, index - start));
    }

    private static string GetContextAfter(string text, int index)
    {
        if (string.IsNullOrEmpty(text) || index >= text.Length)
        {
            return string.Empty;
        }

        var end = MoveForwardByScalars(text, index, 10);
        return TextDisplayHelper.ToVisibleText(text.Substring(index, end - index));
    }

    private static int MoveBackByScalars(string text, int index, int count)
    {
        var current = Math.Clamp(index, 0, text.Length);
        for (var i = 0; i < count && current > 0; i++)
        {
            current--;
            if (current > 0 && char.IsLowSurrogate(text[current]) && char.IsHighSurrogate(text[current - 1]))
            {
                current--;
            }
        }

        return current;
    }

    private static int MoveForwardByScalars(string text, int index, int count)
    {
        var current = Math.Clamp(index, 0, text.Length);
        for (var i = 0; i < count && current < text.Length; i++)
        {
            if (current + 1 < text.Length && char.IsHighSurrogate(text[current]) && char.IsLowSurrogate(text[current + 1]))
            {
                current += 2;
                continue;
            }

            current++;
        }

        return current;
    }
}
