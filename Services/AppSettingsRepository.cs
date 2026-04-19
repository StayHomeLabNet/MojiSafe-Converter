using System.Text.Encodings.Web;
using System.Text.Json;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class AppSettingsRepository
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "Data", "app_settings.json");

    public AppSettings Load()
    {
        EnsureFile();
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions()) ?? new AppSettings();
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var json = JsonSerializer.Serialize(settings, JsonOptions());
        File.WriteAllText(_filePath, json);
    }

    private void EnsureFile()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        if (!File.Exists(_filePath))
        {
            Save(new AppSettings());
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
