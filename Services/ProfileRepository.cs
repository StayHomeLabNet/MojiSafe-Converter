using System.Text.Encodings.Web;
using System.Text.Json;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class ProfileRepository
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "Data", "profiles.json");

    public string FilePath => _filePath;

    public List<ProcessingProfile> Load()
    {
        EnsureFile();
        var json = File.ReadAllText(_filePath);
        var profiles = JsonSerializer.Deserialize<List<ProcessingProfile>>(json, JsonOptions()) ?? [];
        if (profiles.Count == 0)
        {
            profiles.Add(DefaultProfile());
            Save(profiles);
        }

        return profiles;
    }

    public void Save(IReadOnlyList<ProcessingProfile> profiles)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var json = JsonSerializer.Serialize(profiles, JsonOptions());
        File.WriteAllText(_filePath, json);
    }

    public string CreateRuleFileName(string profileName)
    {
        var safeName = string.Concat(profileName.Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '_' : ch));
        safeName = safeName.Trim();
        if (string.IsNullOrEmpty(safeName))
        {
            safeName = "profile";
        }

        return $"replacement_rules_{safeName}.json";
    }

    private void EnsureFile()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        if (!File.Exists(_filePath))
        {
            Save([DefaultProfile()]);
        }
    }

    private static ProcessingProfile DefaultProfile()
    {
        return new ProcessingProfile
        {
            Name = "Default",
            RuleFileName = "replacement_rules.json",
            InputEncodingName = "UTF-8",
            OutputEncodingName = "shift_jis",
            PresetName = "shift_jis",
            FallbackMode = "[U+XXXX]"
        };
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
