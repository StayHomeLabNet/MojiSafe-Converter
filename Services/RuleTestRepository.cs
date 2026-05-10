using System.Text.Encodings.Web;
using System.Text.Json;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class RuleTestRepository
{
    private string _filePath = string.Empty;

    public RuleTestRepository(string ruleFileName = "replacement_rules.json")
    {
        SetRuleFile(ruleFileName);
    }

    public string FilePath => _filePath;

    public void SetRuleFile(string ruleFileName)
    {
        var safeName = Path.GetFileNameWithoutExtension(string.IsNullOrWhiteSpace(ruleFileName) ? "replacement_rules" : ruleFileName);
        _filePath = Path.Combine(AppContext.BaseDirectory, "Data", $"{safeName}.tests.json");
    }

    public List<RuleTestCase> Load()
    {
        EnsureFile();
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<RuleTestCase>>(json, JsonOptions()) ?? [];
    }

    public void Save(IReadOnlyList<RuleTestCase> cases)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var json = JsonSerializer.Serialize(cases, JsonOptions());
        File.WriteAllText(_filePath, json);
    }

    private void EnsureFile()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        if (!File.Exists(_filePath))
        {
            Save([]);
        }
    }

    private static JsonSerializerOptions JsonOptions()
    {
        return new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }
}
