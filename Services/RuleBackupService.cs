using System.Text.Json;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class RuleBackupService
{
    public string BackupDirectory => Path.Combine(AppContext.BaseDirectory, "Data", "Backups");

    public List<ReplacementRule> LoadBackup(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("バックアップファイルが見つかりません。", filePath);
        }

        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<ReplacementRule>>(json, JsonOptions())
               ?? throw new InvalidOperationException("バックアップファイルを辞書として読み込めませんでした。");
    }

    private static JsonSerializerOptions JsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }
}
