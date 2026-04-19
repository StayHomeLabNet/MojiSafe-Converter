using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class RuleHistoryDiffService
{
    public List<RuleHistoryDiffEntry> Compare(IReadOnlyList<ReplacementRule> oldRules, IReadOnlyList<ReplacementRule> newRules)
    {
        var oldMap = oldRules
            .GroupBy(CreateKey, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var newMap = newRules
            .GroupBy(CreateKey, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);

        var entries = new List<RuleHistoryDiffEntry>();

        foreach (var (key, newRule) in newMap.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            if (!oldMap.TryGetValue(key, out var oldRule))
            {
                entries.Add(CreateAdded(newRule));
                continue;
            }

            if (!string.Equals(oldRule.Target, newRule.Target, StringComparison.Ordinal))
            {
                entries.Add(CreateTargetChanged(oldRule, newRule));
            }
        }

        foreach (var (key, oldRule) in oldMap.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            if (!newMap.ContainsKey(key))
            {
                entries.Add(CreateDeleted(oldRule));
            }
        }

        return entries
            .OrderBy(entry => ChangeOrder(entry.ChangeType))
            .ThenBy(entry => entry.RuleType)
            .ThenBy(entry => entry.Source)
            .ThenBy(entry => entry.MatchType)
            .ToList();
    }

    private static string CreateKey(ReplacementRule rule)
    {
        return string.Join("\u001F", rule.RuleType, rule.Source, rule.MatchType);
    }

    private static RuleHistoryDiffEntry CreateAdded(ReplacementRule rule)
    {
        return new RuleHistoryDiffEntry
        {
            ChangeType = "追加",
            Source = rule.Source,
            NewTarget = rule.Target,
            RuleType = rule.RuleType,
            MatchType = rule.MatchType,
            Category = rule.Category,
            Note = rule.Note,
            NewPriority = rule.Priority,
            NewEnabled = rule.Enabled
        };
    }

    private static RuleHistoryDiffEntry CreateDeleted(ReplacementRule rule)
    {
        return new RuleHistoryDiffEntry
        {
            ChangeType = "削除",
            Source = rule.Source,
            OldTarget = rule.Target,
            RuleType = rule.RuleType,
            MatchType = rule.MatchType,
            Category = rule.Category,
            Note = rule.Note,
            OldPriority = rule.Priority,
            OldEnabled = rule.Enabled
        };
    }

    private static RuleHistoryDiffEntry CreateTargetChanged(ReplacementRule oldRule, ReplacementRule newRule)
    {
        return new RuleHistoryDiffEntry
        {
            ChangeType = "Target変更",
            Source = newRule.Source,
            OldTarget = oldRule.Target,
            NewTarget = newRule.Target,
            RuleType = newRule.RuleType,
            MatchType = newRule.MatchType,
            Category = newRule.Category,
            Note = newRule.Note,
            OldPriority = oldRule.Priority,
            NewPriority = newRule.Priority,
            OldEnabled = oldRule.Enabled,
            NewEnabled = newRule.Enabled
        };
    }

    private static int ChangeOrder(string changeType)
    {
        return changeType switch
        {
            "追加" => 0,
            "削除" => 1,
            "Target変更" => 2,
            _ => 9
        };
    }
}
