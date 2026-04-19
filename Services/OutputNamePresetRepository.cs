using System.Text.Encodings.Web;
using System.Text.Json;

namespace MojiSafe_Converter.Services;

public sealed class OutputNamePresetRepository
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "Data", "output_name_presets.json");

    public List<string> Load()
    {
        EnsureFile();
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<string>>(json, JsonOptions()) ?? [];
    }

    public void Save(IReadOnlyList<string> presets)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var cleaned = presets
            .Select(p => p.Trim())
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Where(seen.Add)
            .ToList();
        var json = JsonSerializer.Serialize(cleaned, JsonOptions());
        File.WriteAllText(_filePath, json);
    }

    private void EnsureFile()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        if (!File.Exists(_filePath))
        {
            Save([""]);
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
