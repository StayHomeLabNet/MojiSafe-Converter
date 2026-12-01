using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class RuleConflictService
{
    public List<RuleConflictEntry> FindConflicts(IReadOnlyList<ReplacementRule> rules)
    {
        var enabledRules = rules.Where(r => r.Enabled && !string.IsNullOrEmpty(r.Source)).ToList();
        var results = new List<RuleConflictEntry>();

        AddDuplicateConflicts(enabledRules, results);
        AddStringCharacterInteractions(enabledRules, results);
        AddStringOverlapConflicts(enabledRules, results);

        return results
            .OrderBy(r => SeverityRank(r.Severity))
            .ThenBy(r => r.ConflictType)
            .ThenBy(r => r.PrimaryRule)
            .ToList();
    }

    private static void AddDuplicateConflicts(IReadOnlyList<ReplacementRule> rules, IList<RuleConflictEntry> results)
    {
        foreach (var group in rules.GroupBy(r => new { r.RuleType, r.Source }).Where(g => g.Count() > 1))
        {
            var targets = string.Join(" / ", group.Select(r => r.Target).Distinct());
            results.Add(new RuleConflictEntry
            {
                Severity = group.Select(r => r.Target).Distinct().Count() > 1 ? "High" : "Medium",
                ConflictType = "重複",
                PrimaryRule = $"{group.Key.RuleType}: {TextDisplayHelper.ToVisibleText(group.Key.Source)}",
                RelatedRule = targets,
                SampleInput = TextDisplayHelper.ToVisibleText(group.Key.Source),
                AfterStringReplacement = string.Empty,
                FinalOutput = string.Empty,
                Note = "同じ RuleType + Source のルールが複数あります。先に見つかったルールだけが実質的に使われる可能性があります。"
            });
        }
    }

    private static void AddStringCharacterInteractions(IReadOnlyList<ReplacementRule> rules, IList<RuleConflictEntry> results)
    {
        var stringRules = OrderedStringRules(rules).ToList();
        var characterRules = OrderedCharacterRules(rules).ToList();

        foreach (var stringRule in stringRules)
        {
            foreach (var characterRule in characterRules)
            {
                var sourceContainsCharacter = stringRule.Source.Contains(characterRule.Source, StringComparison.Ordinal);
                var targetContainsCharacter = stringRule.Target.Contains(characterRule.Source, StringComparison.Ordinal);
                if (!sourceContainsCharacter && !targetContainsCharacter)
                {
                    continue;
                }

                var sample = stringRule.Source;
                var afterString = ApplyStringRules(sample, stringRules);
                var final = ApplyCharacterRules(afterString, characterRules);
                var severity = targetContainsCharacter && afterString != final ? "High" : "Info";
                var note = targetContainsCharacter
                    ? "文字列置換後の結果に1文字ルールの Source が含まれるため、さらに1文字置換されます。"
                    : "文字列ルールの Source に1文字ルールの Source が含まれます。処理順は文字列置換が先です。";

                results.Add(new RuleConflictEntry
                {
                    Severity = severity,
                    ConflictType = "文字列 + 1文字",
                    PrimaryRule = FormatRule(stringRule),
                    RelatedRule = FormatRule(characterRule),
                    SampleInput = TextDisplayHelper.ToVisibleText(sample),
                    AfterStringReplacement = TextDisplayHelper.ToVisibleText(afterString),
                    FinalOutput = TextDisplayHelper.ToVisibleText(final),
                    Note = note
                });
            }
        }
    }

    private static void AddStringOverlapConflicts(IReadOnlyList<ReplacementRule> rules, IList<RuleConflictEntry> results)
    {
        var stringRules = OrderedStringRules(rules).ToList();
        for (var i = 0; i < stringRules.Count; i++)
        {
            for (var j = i + 1; j < stringRules.Count; j++)
            {
                var left = stringRules[i];
                var right = stringRules[j];
                if (!left.Source.Contains(right.Source, StringComparison.Ordinal) &&
                    !right.Source.Contains(left.Source, StringComparison.Ordinal))
                {
                    continue;
                }

                var sample = left.Source.Length >= right.Source.Length ? left.Source : right.Source;
                var afterString = ApplyStringRules(sample, stringRules);
                var final = ApplyCharacterRules(afterString, OrderedCharacterRules(rules).ToList());
                results.Add(new RuleConflictEntry
                {
                    Severity = left.Priority == right.Priority ? "Medium" : "Info",
                    ConflictType = "文字列同士",
                    PrimaryRule = FormatRule(left),
                    RelatedRule = FormatRule(right),
                    SampleInput = TextDisplayHelper.ToVisibleText(sample),
                    AfterStringReplacement = TextDisplayHelper.ToVisibleText(afterString),
                    FinalOutput = TextDisplayHelper.ToVisibleText(final),
                    Note = "文字列ルール同士の Source が重なっています。Priority 昇順、その後 Source.Length 降順で処理されます。"
                });
            }
        }
    }

    private static IEnumerable<ReplacementRule> OrderedStringRules(IEnumerable<ReplacementRule> rules)
    {
        return rules
            .Where(r => r.Enabled && r.RuleType == RuleTypes.String && !string.IsNullOrEmpty(r.Source))
            .OrderBy(r => r.Priority)
            .ThenByDescending(r => r.Source.Length);
    }

    private static IEnumerable<ReplacementRule> OrderedCharacterRules(IEnumerable<ReplacementRule> rules)
    {
        return rules
            .Where(r => r.Enabled && r.RuleType == RuleTypes.Character && EncodingChecker.IsSingleScalar(r.Source))
            .OrderBy(r => r.Priority)
            .ThenByDescending(r => r.Source.Length)
            .GroupBy(r => r.Source)
            .Select(g => g.First());
    }

    private static string ApplyStringRules(string input, IReadOnlyList<ReplacementRule> stringRules)
    {
        var result = input;
        foreach (var rule in stringRules)
        {
            if (rule.MatchType == MatchTypes.Exact)
            {
                if (result == rule.Source)
                {
                    result = rule.Target;
                }

                continue;
            }

            result = result.Replace(rule.Source, rule.Target, StringComparison.Ordinal);
        }

        return result;
    }

    private static string ApplyCharacterRules(string input, IReadOnlyList<ReplacementRule> characterRules)
    {
        var result = input;
        foreach (var rule in characterRules)
        {
            result = result.Replace(rule.Source, rule.Target, StringComparison.Ordinal);
        }

        return result;
    }

    private static string FormatRule(ReplacementRule rule)
    {
        return $"{rule.RuleType}: {TextDisplayHelper.ToVisibleText(rule.Source)} -> {TextDisplayHelper.ToVisibleText(rule.Target)} / Priority={rule.Priority}";
    }

    private static int SeverityRank(string severity)
    {
        return severity switch
        {
            "High" => 0,
            "Medium" => 1,
            "Info" => 2,
            _ => 3
        };
    }
}
