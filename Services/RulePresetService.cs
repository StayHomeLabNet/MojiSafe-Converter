using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class RulePresetService
{
    public List<ReplacementRule> LoadPresetRules(string outputEncodingName)
    {
        var presetName = EncodingCatalog.PresetNameForOutputEncoding(outputEncodingName);
        var rules = new List<ReplacementRule>();

        AddCommonRules(rules);
        if (presetName is "cp932" or "shift_jis" or "euc_jp" or "iso_2022_jp")
        {
            AddJapaneseCompatibilityRules(rules);
        }
        else if (presetName is "windows_1252" or "iso_8859_1")
        {
            AddWesternCompatibilityRules(rules);
        }
        else if (presetName is "big5" or "euc_kr" or "gb18030")
        {
            AddCjkCompatibilityRules(rules);
        }

        return rules;
    }

    public List<ReplacementRule> MergePresetAndUserRules(string outputEncodingName, IReadOnlyList<ReplacementRule> userRules)
    {
        var merged = LoadPresetRules(outputEncodingName);
        foreach (var userRule in userRules)
        {
            var index = merged.FindIndex(rule => rule.RuleType == userRule.RuleType && rule.Source == userRule.Source);
            if (index >= 0)
            {
                merged[index] = Clone(userRule);
            }
            else
            {
                merged.Add(Clone(userRule));
            }
        }

        return merged;
    }

    private static void AddCommonRules(List<ReplacementRule> rules)
    {
        AddCharacterRule(rules, "\u202A", "", "制御文字", "left-to-right embedding");
        AddCharacterRule(rules, "\u202B", "", "制御文字", "right-to-left embedding");
        AddCharacterRule(rules, "\u202C", "", "制御文字", "pop directional formatting");
        AddCharacterRule(rules, "\u202D", "", "制御文字", "left-to-right override");
        AddCharacterRule(rules, "\u202E", "", "制御文字", "right-to-left override");
        AddCharacterRule(rules, "\u2066", "", "制御文字", "left-to-right isolate");
        AddCharacterRule(rules, "\u2067", "", "制御文字", "right-to-left isolate");
        AddCharacterRule(rules, "\u2068", "", "制御文字", "first strong isolate");
        AddCharacterRule(rules, "\u2069", "", "制御文字", "pop directional isolate");
        AddCharacterRule(rules, "\u200B", "", "制御文字", "zero width space");
        AddCharacterRule(rules, "\u200C", "", "制御文字", "zero width non-joiner");
        AddCharacterRule(rules, "\u200D", "", "制御文字", "zero width joiner");
        AddCharacterRule(rules, "\u2060", "", "制御文字", "word joiner");
    }

    private static void AddJapaneseCompatibilityRules(List<ReplacementRule> rules)
    {
        AddStringRule(rules, "ヶ所", "ケ所", "カナ", "小書き文字");
        AddCharacterRule(rules, "−", "-", "記号", "minus sign");
        AddCharacterRule(rules, "—", "-", "記号", "em dash");
        AddCharacterRule(rules, "―", "-", "記号", "horizontal bar");
        AddCharacterRule(rules, "‐", "-", "記号", "hyphen");
        AddCharacterRule(rules, "‒", "-", "記号", "figure dash");
        AddCharacterRule(rules, "•", "・", "記号", "bullet");
        AddCharacterRule(rules, "·", "・", "記号", "middle dot");
        AddCharacterRule(rules, "⋅", "・", "記号", "dot operator");
        AddCharacterRule(rules, "…", "...", "記号", "ellipsis");
        AddCharacterRule(rules, "‥", "..", "記号", "two dot leader");
        AddCharacterRule(rules, "“", "\"", "記号", "left double quotation mark");
        AddCharacterRule(rules, "”", "\"", "記号", "right double quotation mark");
        AddCharacterRule(rules, "‘", "'", "記号", "left single quotation mark");
        AddCharacterRule(rules, "’", "'", "記号", "right single quotation mark");
        AddCharacterRule(rules, "　", " ", "空白", "全角スペース");
        AddCharacterRule(rules, "〜", "～", "記号", "波ダッシュ");
        AddCharacterRule(rules, "¢", "セント", "単位", "cent sign");
        AddCharacterRule(rules, "£", "ポンド", "単位", "pound sign");
        AddCharacterRule(rules, "€", "EUR", "単位", "euro sign");
        AddCharacterRule(rules, "№", "No.", "記号", "numero sign");
        AddCharacterRule(rules, "℡", "TEL", "記号", "telephone sign");
        AddCharacterRule(rules, "㎏", "kg", "単位", "square kg");
        AddCharacterRule(rules, "㎜", "mm", "単位", "square mm");
        AddCharacterRule(rules, "㎝", "cm", "単位", "square cm");
        AddCharacterRule(rules, "㎡", "m2", "単位", "square meter");
        AddCharacterRule(rules, "㈱", "(株)", "法人", "parenthesized corporation");
        AddCharacterRule(rules, "㈲", "(有)", "法人", "parenthesized limited");
        AddCharacterRule(rules, "㍿", "株式会社", "法人", "corporation sign");
        AddCharacterRule(rules, "髙", "高", "人名地名", "はしご高");
        AddCharacterRule(rules, "﨑", "崎", "人名地名", "たつ崎");
        AddCharacterRule(rules, "嵜", "崎", "人名地名", "異体字");
        AddCharacterRule(rules, "邊", "辺", "人名地名", "異体字");
        AddCharacterRule(rules, "邉", "辺", "人名地名", "異体字");
        AddCharacterRule(rules, "濵", "浜", "人名地名", "異体字");
        AddCharacterRule(rules, "濱", "浜", "人名地名", "異体字");
        AddCharacterRule(rules, "繫", "繋", "人名地名", "異体字");
        AddCharacterRule(rules, "ヶ", "ケ", "カナ", "小書き文字");
        AddCharacterRule(rules, "ヵ", "カ", "カナ", "小書き文字");
    }

    private static void AddWesternCompatibilityRules(List<ReplacementRule> rules)
    {
        AddCharacterRule(rules, "−", "-", "記号", "minus sign");
        AddCharacterRule(rules, "—", "-", "記号", "em dash");
        AddCharacterRule(rules, "―", "-", "記号", "horizontal bar");
        AddCharacterRule(rules, "‐", "-", "記号", "hyphen");
        AddCharacterRule(rules, "‒", "-", "記号", "figure dash");
        AddCharacterRule(rules, "•", "*", "記号", "bullet");
        AddCharacterRule(rules, "·", ".", "記号", "middle dot");
        AddCharacterRule(rules, "⋅", ".", "記号", "dot operator");
        AddCharacterRule(rules, "…", "...", "記号", "ellipsis");
        AddCharacterRule(rules, "‥", "..", "記号", "two dot leader");
        AddCharacterRule(rules, "“", "\"", "記号", "left double quotation mark");
        AddCharacterRule(rules, "”", "\"", "記号", "right double quotation mark");
        AddCharacterRule(rules, "‘", "'", "記号", "left single quotation mark");
        AddCharacterRule(rules, "’", "'", "記号", "right single quotation mark");
        AddCharacterRule(rules, "　", " ", "空白", "全角スペース");
        AddCharacterRule(rules, "〜", "~", "記号", "波ダッシュ");
        AddCharacterRule(rules, "№", "No.", "記号", "numero sign");
        AddCharacterRule(rules, "℡", "TEL", "記号", "telephone sign");
        AddCharacterRule(rules, "㎏", "kg", "単位", "square kg");
        AddCharacterRule(rules, "㎜", "mm", "単位", "square mm");
        AddCharacterRule(rules, "㎝", "cm", "単位", "square cm");
        AddCharacterRule(rules, "㎡", "m2", "単位", "square meter");
    }

    private static void AddCjkCompatibilityRules(List<ReplacementRule> rules)
    {
        AddWesternCompatibilityRules(rules);
        AddCharacterRule(rules, "㈱", "(株)", "法人", "parenthesized corporation");
        AddCharacterRule(rules, "㈲", "(有)", "法人", "parenthesized limited");
        AddCharacterRule(rules, "㍿", "株式会社", "法人", "corporation sign");
    }

    private static void AddStringRule(List<ReplacementRule> rules, string source, string target, string category, string note)
    {
        rules.Add(new ReplacementRule { Source = source, Target = target, Category = category, Note = note, Enabled = true, RuleType = RuleTypes.String, MatchType = MatchTypes.Contains, Priority = 100 });
    }

    private static void AddCharacterRule(List<ReplacementRule> rules, string source, string target, string category, string note)
    {
        if (rules.Any(rule => rule.RuleType == RuleTypes.Character && rule.Source == source))
        {
            return;
        }

        rules.Add(new ReplacementRule { Source = source, Target = target, Category = category, Note = note, Enabled = true, RuleType = RuleTypes.Character, MatchType = MatchTypes.Contains, Priority = 100 });
    }

    private static ReplacementRule Clone(ReplacementRule source)
    {
        return new ReplacementRule
        {
            Source = source.Source,
            Target = source.Target,
            Category = source.Category,
            Note = source.Note,
            Enabled = source.Enabled,
            RuleType = source.RuleType,
            MatchType = source.MatchType,
            Priority = source.Priority
        };
    }
}
