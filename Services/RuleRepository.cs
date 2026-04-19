using System.Text.Encodings.Web;
using System.Text.Json;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class RuleRepository
{
    private string _filePath = string.Empty;

    public RuleRepository(string ruleFileName = "replacement_rules.json")
    {
        SetRuleFile(ruleFileName);
    }

    public string FilePath => _filePath;
    public string RuleFileName => Path.GetFileName(_filePath);

    public void SetRuleFile(string ruleFileName)
    {
        if (string.IsNullOrWhiteSpace(ruleFileName))
        {
            ruleFileName = "replacement_rules.json";
        }

        _filePath = Path.Combine(AppContext.BaseDirectory, "Data", Path.GetFileName(ruleFileName));
    }

    public List<ReplacementRule> Load()
    {
        EnsureDataFile();
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<ReplacementRule>>(json, JsonOptions()) ?? [];
    }

    public void Save(IReadOnlyList<ReplacementRule> rules)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        BackupExistingFile();
        var json = JsonSerializer.Serialize(rules, JsonOptions());
        File.WriteAllText(_filePath, json);
    }

    private void EnsureDataFile()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        if (!File.Exists(_filePath))
        {
            Save(DefaultRules());
        }
    }

    private void BackupExistingFile()
    {
        if (!File.Exists(_filePath))
        {
            return;
        }

        var dataDirectory = Path.GetDirectoryName(_filePath)!;
        var backupDirectory = Path.Combine(dataDirectory, "Backups");
        Directory.CreateDirectory(backupDirectory);

        var fileName = Path.GetFileNameWithoutExtension(_filePath);
        var extension = Path.GetExtension(_filePath);
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupPath = Path.Combine(backupDirectory, $"{fileName}_{timestamp}{extension}");

        var suffix = 1;
        while (File.Exists(backupPath))
        {
            backupPath = Path.Combine(backupDirectory, $"{fileName}_{timestamp}_{suffix}{extension}");
            suffix++;
        }

        File.Copy(_filePath, backupPath);
    }

    private static JsonSerializerOptions JsonOptions()
    {
        return new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    private static List<ReplacementRule> DefaultRules()
    {
        var rules = new List<ReplacementRule>();

        AddStringRule(rules, "テスト", "てすと", "テスト文字列", "文字列置換テスト", 10);
        AddStringRule(rules, "TEST", "test", "テスト文字列", "English  test", 10);
        AddStringRule(rules, "0123456789", "123456789", "コード", "テスト用コード", 20);
        AddStringRule(rules, "ABC-DEF", "ABCDEF", "コード", "テスト用コード", 20);
        AddStringRule(rules, "ヶ所", "ケ所", "カナ", "小書き文字", 100);

        foreach (var (source, target, category, note) in CharacterRuleDefinitions())
        {
            AddCharacterRule(rules, source, target, category, note, 100);
        }

        return rules;
    }

    private static IEnumerable<(string Source, string Target, string Category, string Note)> CharacterRuleDefinitions()
    {
        return
        [
            ("−", "-", "記号", "minus sign"),
            ("—", "-", "記号", "em dash"),
            ("―", "-", "記号", "horizontal bar"),
            ("‐", "-", "記号", "hyphen"),
            ("‒", "-", "記号", "figure dash"),
            ("ー", "ー", "カナ", "長音符"),
            ("•", "・", "記号", "bullet"),
            ("·", "・", "記号", "middle dot"),
            ("⋅", "・", "記号", "dot operator"),
            ("…", "...", "記号", "ellipsis"),
            ("‥", "..", "記号", "two dot leader"),
            ("“", "\"", "記号", "left double quotation mark"),
            ("”", "\"", "記号", "right double quotation mark"),
            ("‘", "'", "記号", "left single quotation mark"),
            ("’", "'", "記号", "right single quotation mark"),
            ("　", " ", "空白", "全角スペース"),
            ("〜", "～", "記号", "波ダッシュ"),
            ("¢", "セント", "単位", "cent sign"),
            ("£", "ポンド", "単位", "pound sign"),
            ("€", "EUR", "単位", "euro sign"),
            ("№", "No.", "記号", "numero sign"),
            ("℡", "TEL", "記号", "telephone sign"),
            ("㎏", "kg", "単位", "square kg"),
            ("㎜", "mm", "単位", "square mm"),
            ("㎝", "cm", "単位", "square cm"),
            ("㎡", "m2", "単位", "square meter"),
            ("㈱", "(株)", "法人", "parenthesized corporation"),
            ("㈲", "(有)", "法人", "parenthesized limited"),
            ("㍿", "株式会社", "法人", "corporation sign"),
            ("髙", "高", "人名地名", "はしご高"),
            ("﨑", "崎", "人名地名", "たつ崎"),
            ("嵜", "崎", "人名地名", "異体字"),
            ("邊", "辺", "人名地名", "異体字"),
            ("邉", "辺", "人名地名", "異体字"),
            ("濵", "浜", "人名地名", "異体字"),
            ("濱", "浜", "人名地名", "異体字"),
            ("神", "神", "人名地名", "異体字"),
            ("塚", "塚", "人名地名", "異体字"),
            ("塲", "場", "人名地名", "異体字"),
            ("德", "徳", "人名地名", "異体字"),
            ("榮", "栄", "人名地名", "異体字"),
            ("眞", "真", "人名地名", "異体字"),
            ("羽", "羽", "人名地名", "異体字"),
            ("齋", "斎", "人名地名", "異体字"),
            ("齊", "斉", "人名地名", "異体字"),
            ("澤", "沢", "人名地名", "異体字"),
            ("渕", "淵", "人名地名", "異体字"),
            ("嶋", "島", "人名地名", "異体字"),
            ("岛", "島", "人名地名", "簡体字"),
            ("國", "国", "人名地名", "異体字"),
            ("廣", "広", "人名地名", "異体字"),
            ("關", "関", "人名地名", "異体字"),
            ("龜", "亀", "人名地名", "異体字"),
            ("晴", "晴", "人名地名", "異体字"),
            ("猪", "猪", "人名地名", "異体字"),
            ("礼", "礼", "人名地名", "異体字"),
            ("益", "益", "人名地名", "異体字"),
            ("靖", "靖", "人名地名", "異体字"),
            ("﨣", "起", "人名地名", "異体字"),
            ("纊", "綿", "人名地名", "異体字"),
            ("繫", "繋", "人名地名", "異体字"),
            ("驛", "駅", "人名地名", "異体字"),
            ("櫻", "桜", "人名地名", "異体字"),
            ("壽", "寿", "人名地名", "異体字"),
            ("曾", "曽", "人名地名", "異体字"),
            ("冨", "富", "人名地名", "異体字"),
            ("峯", "峰", "人名地名", "異体字"),
            ("槇", "槙", "人名地名", "異体字"),
            ("舘", "館", "人名地名", "異体字"),
            ("薗", "園", "人名地名", "異体字"),
            ("之", "之", "人名地名", "そのまま保持"),
            ("館", "館", "人名地名", "異体字"),
            ("ヶ", "ケ", "カナ", "小書き文字"),
            ("ヵ", "カ", "カナ", "小書き文字"),
            ("\u202A", "", "制御文字", "left-to-right embedding"),
            ("\u202B", "", "制御文字", "right-to-left embedding"),
            ("\u202C", "", "制御文字", "pop directional formatting"),
            ("\u202D", "", "制御文字", "left-to-right override"),
            ("\u202E", "", "制御文字", "right-to-left override"),
            ("\u2066", "", "制御文字", "left-to-right isolate"),
            ("\u2067", "", "制御文字", "right-to-left isolate"),
            ("\u2068", "", "制御文字", "first strong isolate"),
            ("\u2069", "", "制御文字", "pop directional isolate"),
            ("\u200B", "", "制御文字", "zero width space"),
            ("\u200C", "", "制御文字", "zero width non-joiner"),
            ("\u200D", "", "制御文字", "zero width joiner"),
            ("\u2060", "", "制御文字", "word joiner")
        ];
    }

    private static void AddStringRule(List<ReplacementRule> rules, string source, string target, string category, string note, int priority)
    {
        AddRuleIfMissing(rules, new ReplacementRule
        {
            Source = source,
            Target = target,
            Category = category,
            Note = note,
            Enabled = true,
            RuleType = RuleTypes.String,
            MatchType = MatchTypes.Contains,
            Priority = priority
        });
    }

    private static void AddCharacterRule(List<ReplacementRule> rules, string source, string target, string category, string note, int priority)
    {
        AddRuleIfMissing(rules, new ReplacementRule
        {
            Source = source,
            Target = target,
            Category = category,
            Note = note,
            Enabled = true,
            RuleType = RuleTypes.Character,
            MatchType = MatchTypes.Contains,
            Priority = priority
        });
    }

    private static void AddRuleIfMissing(List<ReplacementRule> rules, ReplacementRule rule)
    {
        if (rules.Any(existing => existing.RuleType == rule.RuleType && existing.Source == rule.Source))
        {
            return;
        }

        rules.Add(rule);
    }

}
