using System.IO.Compression;
using System.Text.Json;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class SettingsPackageService
{
    private readonly string _dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");

    public string DataDirectory => _dataDirectory;

    public void Export(string zipFilePath)
    {
        Directory.CreateDirectory(_dataDirectory);
        if (File.Exists(zipFilePath))
        {
            File.Delete(zipFilePath);
        }

        using var archive = ZipFile.Open(zipFilePath, ZipArchiveMode.Create);
        var addedEntries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        AddIfExists(archive, "profiles.json", addedEntries);
        AddIfExists(archive, "output_name_presets.json", addedEntries);
        AddIfExists(archive, "app_settings.json", addedEntries);

        foreach (var ruleFileName in GetRuleFileNamesToExport())
        {
            AddIfExists(archive, ruleFileName, addedEntries);
        }
    }

    public SettingsPackageImportResult PreviewImport(string zipFilePath)
    {
        if (!File.Exists(zipFilePath))
        {
            throw new FileNotFoundException("設定 ZIP が見つかりません。", zipFilePath);
        }

        using var archive = ZipFile.OpenRead(zipFilePath);
        var importedFileNames = archive.Entries
            .Where(entry => !string.IsNullOrWhiteSpace(entry.Name) && IsAllowedImportFile(entry.Name))
            .Select(entry => Path.GetFileName(entry.Name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(name => name)
            .ToList();

        if (importedFileNames.Count == 0)
        {
            throw new InvalidOperationException("インポートできる設定ファイルが ZIP 内に見つかりませんでした。");
        }

        var result = CreateImportResult(backupDirectory: string.Empty, importedFileNames);
        result.ProfileNames = LoadProfileNamesFromArchive(archive);
        result.OutputNamePresetCount = LoadOutputNamePresetCountFromArchive(archive);
        return result;
    }

    public SettingsPackageImportResult Import(string zipFilePath)
    {
        if (!File.Exists(zipFilePath))
        {
            throw new FileNotFoundException("設定 ZIP が見つかりません。", zipFilePath);
        }

        Directory.CreateDirectory(_dataDirectory);
        var backupDirectory = BackupCurrentDataFiles();
        using var archive = ZipFile.OpenRead(zipFilePath);
        var importedFileNames = new List<string>();
        foreach (var entry in archive.Entries)
        {
            if (string.IsNullOrWhiteSpace(entry.Name) || !IsAllowedImportFile(entry.Name))
            {
                continue;
            }

            var destinationPath = Path.Combine(_dataDirectory, entry.Name);
            entry.ExtractToFile(destinationPath, overwrite: true);
            importedFileNames.Add(entry.Name);
        }

        if (importedFileNames.Count == 0)
        {
            throw new InvalidOperationException("インポートできる設定ファイルが ZIP 内に見つかりませんでした。");
        }

        return CreateImportResult(backupDirectory, importedFileNames);
    }

    private SettingsPackageImportResult CreateImportResult(string backupDirectory, List<string> importedFileNames)
    {
        var result = new SettingsPackageImportResult
        {
            BackupDirectory = backupDirectory,
            ImportedFileCount = importedFileNames.Count,
            ImportedFileNames = importedFileNames.OrderBy(name => name).ToList(),
            RuleFileNames = importedFileNames
                .Where(name => name.StartsWith("replacement_rules", StringComparison.OrdinalIgnoreCase)
                               && name.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                .OrderBy(name => name)
                .ToList(),
            ImportedAppSettings = importedFileNames.Any(name => name.Equals("app_settings.json", StringComparison.OrdinalIgnoreCase))
        };

        result.ProfileNames = LoadProfileNamesFromFile(Path.Combine(_dataDirectory, "profiles.json"));
        result.OutputNamePresetCount = LoadOutputNamePresetCountFromFile(Path.Combine(_dataDirectory, "output_name_presets.json"));
        return result;
    }

    private static List<string> LoadProfileNamesFromArchive(ZipArchive archive)
    {
        var entry = archive.GetEntry("profiles.json");
        if (entry is null)
        {
            return [];
        }

        try
        {
            using var reader = new StreamReader(entry.Open());
            return ParseProfileNames(reader.ReadToEnd());
        }
        catch
        {
            return [];
        }
    }

    private static List<string> LoadProfileNamesFromFile(string profilePath)
    {
        if (!File.Exists(profilePath))
        {
            return [];
        }

        try
        {
            return ParseProfileNames(File.ReadAllText(profilePath));
        }
        catch
        {
            return [];
        }
    }

    private static List<string> ParseProfileNames(string json)
    {
        return (JsonSerializer.Deserialize<List<ProcessingProfile>>(json) ?? [])
            .Select(profile => profile.Name)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .OrderBy(name => name)
            .ToList();
    }

    private static int LoadOutputNamePresetCountFromArchive(ZipArchive archive)
    {
        var entry = archive.GetEntry("output_name_presets.json");
        if (entry is null)
        {
            return 0;
        }

        try
        {
            using var reader = new StreamReader(entry.Open());
            return CountOutputNamePresets(reader.ReadToEnd());
        }
        catch
        {
            return 0;
        }
    }

    private static int LoadOutputNamePresetCountFromFile(string presetPath)
    {
        if (!File.Exists(presetPath))
        {
            return 0;
        }

        try
        {
            return CountOutputNamePresets(File.ReadAllText(presetPath));
        }
        catch
        {
            return 0;
        }
    }

    private static int CountOutputNamePresets(string json)
    {
        return JsonSerializer.Deserialize<List<string>>(json)?.Count ?? 0;
    }

    private void AddIfExists(ZipArchive archive, string fileName, ISet<string> addedEntries)
    {
        var entryName = Path.GetFileName(fileName);
        var path = Path.Combine(_dataDirectory, entryName);
        if (File.Exists(path) && addedEntries.Add(entryName))
        {
            archive.CreateEntryFromFile(path, entryName, CompressionLevel.Optimal);
        }
    }

    private IEnumerable<string> GetRuleFileNamesToExport()
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "replacement_rules.json"
        };

        var profilePath = Path.Combine(_dataDirectory, "profiles.json");
        if (File.Exists(profilePath))
        {
            try
            {
                var json = File.ReadAllText(profilePath);
                var profiles = JsonSerializer.Deserialize<List<ProcessingProfile>>(json) ?? [];
                foreach (var profile in profiles)
                {
                    if (!string.IsNullOrWhiteSpace(profile.RuleFileName))
                    {
                        names.Add(Path.GetFileName(profile.RuleFileName));
                    }
                }
            }
            catch
            {
                // Even if profiles.json is temporarily invalid, export any rule files present below.
            }
        }

        foreach (var path in Directory.EnumerateFiles(_dataDirectory, "replacement_rules*.json"))
        {
            names.Add(Path.GetFileName(path));
        }

        return names;
    }

    private string BackupCurrentDataFiles()
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupDirectory = Path.Combine(_dataDirectory, "PackageImportBackups", timestamp);
        Directory.CreateDirectory(backupDirectory);

        foreach (var filePath in GetFilesToBackup())
        {
            File.Copy(filePath, Path.Combine(backupDirectory, Path.GetFileName(filePath)), overwrite: false);
        }

        return backupDirectory;
    }

    private IEnumerable<string> GetFilesToBackup()
    {
        if (!Directory.Exists(_dataDirectory))
        {
            return [];
        }

        return Directory.EnumerateFiles(_dataDirectory, "*.json")
            .Where(path => IsAllowedImportFile(Path.GetFileName(path)))
            .ToList();
    }

    private static bool IsAllowedImportFile(string fileName)
    {
        fileName = Path.GetFileName(fileName);
        return fileName.Equals("profiles.json", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals("output_name_presets.json", StringComparison.OrdinalIgnoreCase)
               || fileName.Equals("app_settings.json", StringComparison.OrdinalIgnoreCase)
               || (fileName.StartsWith("replacement_rules", StringComparison.OrdinalIgnoreCase)
                   && fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase));
    }
}
