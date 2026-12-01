using System.IO.Compression;
using System.Text.Json;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class SettingsPackageService
{
    public const int MaxArchiveEntries = 64;
    public const long MaxEntryBytes = 10 * 1024 * 1024;
    public const long MaxTotalBytes = 32 * 1024 * 1024;

    private static readonly JsonSerializerOptions ValidationJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly string _dataDirectory;

    public SettingsPackageService(string? dataDirectory = null)
    {
        _dataDirectory = dataDirectory ?? AppDataPaths.DataDirectory;
    }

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
        var package = ReadAndValidateArchive(zipFilePath);
        return CreateImportResult(backupDirectory: string.Empty, package);
    }

    public SettingsPackageImportResult Import(string zipFilePath)
    {
        var package = ReadAndValidateArchive(zipFilePath);

        Directory.CreateDirectory(_dataDirectory);
        var fullDataDirectory = EnsureTrailingSeparator(Path.GetFullPath(_dataDirectory));
        var backupDirectory = BackupCurrentDataFiles();

        foreach (var item in package.Files)
        {
            var safeFileName = Path.GetFileName(item.FileName);
            var destinationPath = Path.GetFullPath(Path.Combine(_dataDirectory, safeFileName));
            if (!destinationPath.StartsWith(fullDataDirectory, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"不正な展開先パスが検出されました: {item.FileName}");
            }

            WriteBytesAtomically(destinationPath, item.ContentBytes);
        }

        return CreateImportResult(backupDirectory, package);
    }

    private static ValidatedPackage ReadAndValidateArchive(string zipFilePath)
    {
        if (!File.Exists(zipFilePath))
        {
            throw new FileNotFoundException("設定 ZIP が見つかりません。", zipFilePath);
        }

        using var archive = ZipFile.OpenRead(zipFilePath);
        if (archive.Entries.Count > MaxArchiveEntries)
        {
            throw new InvalidOperationException($"設定 ZIP のエントリ数が上限 ({MaxArchiveEntries} 件) を超えています。");
        }

        var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var files = new List<ValidatedPackageFile>();
        var profileNames = new List<string>();
        var outputNamePresetCount = 0;
        long totalBytes = 0;

        foreach (var entry in archive.Entries)
        {
            if (HasDirectorySegment(entry))
            {
                throw new InvalidOperationException($"設定 ZIP 内にサブディレクトリまたは不正なパスを含めることはできません: {entry.FullName}");
            }

            if (string.IsNullOrWhiteSpace(entry.Name) || !IsAllowedImportFile(entry.Name))
            {
                continue;
            }

            var safeFileName = Path.GetFileName(entry.Name);
            if (!seenNames.Add(safeFileName))
            {
                throw new InvalidOperationException($"設定 ZIP 内に重複する設定ファイルが含まれています: {safeFileName}");
            }

            var contentBytes = ReadEntryBytesWithLimit(entry, ref totalBytes);
            var json = System.Text.Encoding.UTF8.GetString(contentBytes).TrimStart('\uFEFF');
            ValidateAndInspectJson(safeFileName, json, ref profileNames, ref outputNamePresetCount);
            files.Add(new ValidatedPackageFile(safeFileName, contentBytes));
        }

        if (files.Count == 0)
        {
            throw new InvalidOperationException("インポートできる設定ファイルが ZIP 内に見つかりませんでした。");
        }

        return new ValidatedPackage(files, profileNames, outputNamePresetCount);
    }

    private static bool HasDirectorySegment(ZipArchiveEntry entry)
    {
        if (string.IsNullOrEmpty(entry.FullName))
        {
            return false;
        }

        return entry.FullName.Contains('/')
               || entry.FullName.Contains('\\')
               || !string.Equals(entry.FullName, entry.Name, StringComparison.Ordinal)
               || !string.Equals(Path.GetFileName(entry.Name), entry.Name, StringComparison.Ordinal);
    }

    private static byte[] ReadEntryBytesWithLimit(ZipArchiveEntry entry, ref long totalBytes)
    {
        if (entry.Length > MaxEntryBytes)
        {
            throw new InvalidOperationException($"設定ファイル '{entry.Name}' のサイズが上限 ({MaxEntryBytes / (1024 * 1024)} MB) を超えています。");
        }

        using var stream = entry.Open();
        using var memory = new MemoryStream();
        var buffer = new byte[8192];
        long entryBytes = 0;

        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            entryBytes += read;
            totalBytes += read;
            if (entryBytes > MaxEntryBytes)
            {
                throw new InvalidOperationException($"設定ファイル '{entry.Name}' の展開サイズが上限 ({MaxEntryBytes / (1024 * 1024)} MB) を超えています。");
            }

            if (totalBytes > MaxTotalBytes)
            {
                throw new InvalidOperationException($"設定 ZIP 全体の展開サイズが上限 ({MaxTotalBytes / (1024 * 1024)} MB) を超えています。");
            }

            memory.Write(buffer, 0, read);
        }

        return memory.ToArray();
    }

    private static void ValidateAndInspectJson(
        string fileName,
        string json,
        ref List<string> profileNames,
        ref int outputNamePresetCount)
    {
        try
        {
            if (fileName.Equals("profiles.json", StringComparison.OrdinalIgnoreCase))
            {
                var profiles = JsonSerializer.Deserialize<List<ProcessingProfile>>(json, ValidationJsonOptions)
                    ?? throw new InvalidOperationException("profiles.json の形式が不正です。");
                profileNames = profiles
                    .Select(profile => profile.Name)
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .OrderBy(name => name)
                    .ToList();
                return;
            }

            if (fileName.Equals("output_name_presets.json", StringComparison.OrdinalIgnoreCase))
            {
                var presets = JsonSerializer.Deserialize<List<string>>(json, ValidationJsonOptions)
                    ?? throw new InvalidOperationException("output_name_presets.json の形式が不正です。");
                outputNamePresetCount = presets.Count;
                return;
            }

            if (fileName.Equals("app_settings.json", StringComparison.OrdinalIgnoreCase))
            {
                _ = JsonSerializer.Deserialize<AppSettings>(json, ValidationJsonOptions)
                    ?? throw new InvalidOperationException("app_settings.json の形式が不正です。");
                return;
            }

            if (fileName.EndsWith(".tests.json", StringComparison.OrdinalIgnoreCase))
            {
                _ = JsonSerializer.Deserialize<List<RuleTestCase>>(json, ValidationJsonOptions)
                    ?? throw new InvalidOperationException($"{fileName} の形式が不正です。");
                return;
            }

            var rules = JsonSerializer.Deserialize<List<ReplacementRule>>(json, ValidationJsonOptions)
                ?? throw new InvalidOperationException($"{fileName} の形式が不正です。");
            _ = rules;
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"設定ファイル '{fileName}' の JSON 形式が不正です: {ex.Message}", ex);
        }
    }

    private static void WriteBytesAtomically(string destinationPath, byte[] bytes)
    {
        var directory = Path.GetDirectoryName(destinationPath)!;
        Directory.CreateDirectory(directory);
        var tempPath = Path.Combine(directory, $".{Path.GetFileName(destinationPath)}.{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllBytes(tempPath, bytes);
            AtomicFileHelper.CommitTempFile(tempPath, destinationPath);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                try
                {
                    File.Delete(tempPath);
                }
                catch
                {
                }
            }
        }
    }

    private static string EnsureTrailingSeparator(string path)
    {
        return path.EndsWith(Path.DirectorySeparatorChar)
            ? path
            : path + Path.DirectorySeparatorChar;
    }

    private static SettingsPackageImportResult CreateImportResult(string backupDirectory, ValidatedPackage package)
    {
        var importedFileNames = package.Files
            .Select(file => file.FileName)
            .OrderBy(name => name)
            .ToList();

        return new SettingsPackageImportResult
        {
            BackupDirectory = backupDirectory,
            ImportedFileCount = importedFileNames.Count,
            ImportedFileNames = importedFileNames,
            RuleFileNames = importedFileNames
                .Where(IsDictionaryRuleFile)
                .OrderBy(name => name)
                .ToList(),
            ImportedAppSettings = importedFileNames.Any(name => name.Equals("app_settings.json", StringComparison.OrdinalIgnoreCase)),
            ProfileNames = package.ProfileNames,
            OutputNamePresetCount = package.OutputNamePresetCount
        };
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

        if (Directory.Exists(_dataDirectory))
        {
            foreach (var path in Directory.EnumerateFiles(_dataDirectory, "replacement_rules*.json"))
            {
                names.Add(Path.GetFileName(path));
            }
        }

        return names;
    }

    private string BackupCurrentDataFiles()
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var baseBackupRoot = Path.Combine(_dataDirectory, "PackageImportBackups");
        var backupDirectory = CreateUniqueDirectory(baseBackupRoot, timestamp);

        foreach (var filePath in GetFilesToBackup())
        {
            File.Copy(filePath, Path.Combine(backupDirectory, Path.GetFileName(filePath)), overwrite: false);
        }

        return backupDirectory;
    }

    internal static string CreateUniqueDirectory(string parentDirectory, string baseName)
    {
        Directory.CreateDirectory(parentDirectory);
        var candidate = Path.Combine(parentDirectory, baseName);
        var suffix = 1;
        while (Directory.Exists(candidate))
        {
            candidate = Path.Combine(parentDirectory, $"{baseName}_{suffix}");
            suffix++;
        }

        Directory.CreateDirectory(candidate);
        return candidate;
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

    private static bool IsDictionaryRuleFile(string fileName)
    {
        return fileName.StartsWith("replacement_rules", StringComparison.OrdinalIgnoreCase)
               && fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
               && !fileName.EndsWith(".tests.json", StringComparison.OrdinalIgnoreCase);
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

    private sealed record ValidatedPackageFile(string FileName, byte[] ContentBytes);

    private sealed record ValidatedPackage(
        IReadOnlyList<ValidatedPackageFile> Files,
        List<string> ProfileNames,
        int OutputNamePresetCount);
}
