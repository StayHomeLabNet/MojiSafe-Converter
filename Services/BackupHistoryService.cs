using System.Text.Json;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class BackupHistoryService
{
    private readonly string _dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");

    public string DictionaryBackupDirectory => Path.Combine(_dataDirectory, "Backups");
    public string SettingsBackupDirectory => Path.Combine(_dataDirectory, "PackageImportBackups");

    public List<BackupHistoryEntry> ListEntries()
    {
        var entries = new List<BackupHistoryEntry>();
        entries.AddRange(ListDictionaryBackups());
        entries.AddRange(ListSettingsBackups());
        return entries
            .OrderByDescending(entry => entry.CreatedAt)
            .ThenBy(entry => entry.BackupType)
            .ThenBy(entry => entry.Target)
            .ToList();
    }

    public string RestoreSettingsBackup(string backupDirectory)
    {
        if (!Directory.Exists(backupDirectory))
        {
            throw new DirectoryNotFoundException("設定バックアップフォルダが見つかりません。");
        }

        var files = Directory
            .EnumerateFiles(backupDirectory, "*.json")
            .Where(path => IsAllowedSettingsFile(Path.GetFileName(path)))
            .ToList();
        if (files.Count == 0)
        {
            throw new InvalidOperationException("復元できる設定ファイルが見つかりません。");
        }

        Directory.CreateDirectory(_dataDirectory);
        var currentBackupDirectory = BackupCurrentSettings();
        foreach (var sourcePath in files)
        {
            File.Copy(sourcePath, Path.Combine(_dataDirectory, Path.GetFileName(sourcePath)), overwrite: true);
        }

        return currentBackupDirectory;
    }

    private IEnumerable<BackupHistoryEntry> ListDictionaryBackups()
    {
        if (!Directory.Exists(DictionaryBackupDirectory))
        {
            return [];
        }

        return Directory
            .EnumerateFiles(DictionaryBackupDirectory, "*.json")
            .Select(path => new BackupHistoryEntry
            {
                BackupType = "辞書バックアップ",
                CreatedAt = File.GetLastWriteTime(path).ToString("yyyy-MM-dd HH:mm:ss"),
                Target = Path.GetFileName(path),
                ItemCount = CountRules(path),
                Path = path,
                IsDictionaryBackup = true
            })
            .ToList();
    }

    private IEnumerable<BackupHistoryEntry> ListSettingsBackups()
    {
        if (!Directory.Exists(SettingsBackupDirectory))
        {
            return [];
        }

        return Directory
            .EnumerateDirectories(SettingsBackupDirectory)
            .Select(path => new BackupHistoryEntry
            {
                BackupType = "設定インポート退避",
                CreatedAt = Directory.GetLastWriteTime(path).ToString("yyyy-MM-dd HH:mm:ss"),
                Target = Path.GetFileName(path),
                ItemCount = Directory.EnumerateFiles(path, "*.json").Count(file => IsAllowedSettingsFile(Path.GetFileName(file))),
                Path = path,
                IsSettingsBackup = true
            })
            .ToList();
    }

    private string BackupCurrentSettings()
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupDirectory = Path.Combine(SettingsBackupDirectory, $"restore_before_{timestamp}");
        Directory.CreateDirectory(backupDirectory);

        foreach (var filePath in Directory.EnumerateFiles(_dataDirectory, "*.json"))
        {
            if (IsAllowedSettingsFile(Path.GetFileName(filePath)))
            {
                File.Copy(filePath, Path.Combine(backupDirectory, Path.GetFileName(filePath)), overwrite: false);
            }
        }

        return backupDirectory;
    }

    private static int CountRules(string filePath)
    {
        try
        {
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<ReplacementRule>>(json)?.Count ?? 0;
        }
        catch
        {
            return 0;
        }
    }

    private static bool IsAllowedSettingsFile(string fileName)
    {
        fileName = Path.GetFileName(fileName);
        return fileName.Equals("profiles.json", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals("output_name_presets.json", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals("app_settings.json", StringComparison.OrdinalIgnoreCase)
               || (fileName.StartsWith("replacement_rules", StringComparison.OrdinalIgnoreCase)
                   && fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase));
    }
}
