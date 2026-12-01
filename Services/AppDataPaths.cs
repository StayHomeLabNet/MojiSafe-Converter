namespace MojiSafe_Converter.Services;

public static class AppDataPaths
{
    private static readonly Lazy<string> CachedDataDirectory = new(ResolveDefaultDataDirectory);

    public static string DataDirectory => CachedDataDirectory.Value;

    public static string ResolveDataDirectory(
        string baseDirectory,
        string localAppDataRoot,
        Func<string, bool>? isWritableProbe = null)
    {
        var envOverride = Environment.GetEnvironmentVariable("MOJISAFE_DATA_DIR");
        if (!string.IsNullOrWhiteSpace(envOverride))
        {
            var customPath = Path.GetFullPath(envOverride);
            Directory.CreateDirectory(customPath);
            return customPath;
        }

        var portableDataDirectory = Path.Combine(baseDirectory, "Data");
        var checkWritable = isWritableProbe ?? CanWriteToDirectory;
        if (!IsUncShare(portableDataDirectory) && !IsUnderProgramFiles(portableDataDirectory) && checkWritable(portableDataDirectory))
        {
            return portableDataDirectory;
        }

        var fallbackDirectory = Path.Combine(localAppDataRoot, "MojiSafeConverter", "Data");
        Directory.CreateDirectory(fallbackDirectory);
        SeedInitialDataFiles(portableDataDirectory, fallbackDirectory);
        return fallbackDirectory;
    }

    private static string ResolveDefaultDataDirectory()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localAppData))
        {
            localAppData = Path.GetTempPath();
        }

        return ResolveDataDirectory(AppContext.BaseDirectory, localAppData);
    }

    private static bool IsUncShare(string path)
    {
        try
        {
            return new Uri(Path.GetFullPath(path)).IsUnc;
        }
        catch
        {
            return false;
        }
    }

    private static bool IsUnderProgramFiles(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

        return (!string.IsNullOrWhiteSpace(programFiles) && fullPath.StartsWith(programFiles, StringComparison.OrdinalIgnoreCase))
               || (!string.IsNullOrWhiteSpace(programFilesX86) && fullPath.StartsWith(programFilesX86, StringComparison.OrdinalIgnoreCase));
    }

    private static bool CanWriteToDirectory(string directoryPath)
    {
        try
        {
            Directory.CreateDirectory(directoryPath);
            var probePath = Path.Combine(directoryPath, $".write_probe_{Guid.NewGuid():N}.tmp");
            using (File.Create(probePath, 1, FileOptions.DeleteOnClose))
            {
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    private static void SeedInitialDataFiles(string sourceDataDirectory, string targetDataDirectory)
    {
        if (!Directory.Exists(sourceDataDirectory))
        {
            return;
        }

        try
        {
            foreach (var sourceFile in Directory.EnumerateFiles(sourceDataDirectory, "*.json"))
            {
                var targetFile = Path.Combine(targetDataDirectory, Path.GetFileName(sourceFile));
                if (!File.Exists(targetFile))
                {
                    File.Copy(sourceFile, targetFile, overwrite: false);
                }
            }
        }
        catch
        {
            // Ignore seed copy errors; repositories will initialize defaults as needed.
        }
    }
}
