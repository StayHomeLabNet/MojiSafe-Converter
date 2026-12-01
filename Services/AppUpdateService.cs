using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace MojiSafe_Converter.Services;

public sealed class ReleaseAssetInfo
{
    public string Name { get; init; } = string.Empty;
    public string DownloadUrl { get; init; } = string.Empty;
    public long SizeBytes { get; init; }
}

public sealed class AppUpdateCheckResult
{
    public Version CurrentVersion { get; init; } = new(1, 0, 0);
    public Version LatestVersion { get; init; } = new(1, 0, 0);
    public string LatestTag { get; init; } = string.Empty;
    public bool IsUpdateAvailable { get; init; }
    public string ReleaseUrl { get; init; } = string.Empty;
    public string ReleaseNotes { get; init; } = string.Empty;
    public ReleaseAssetInfo? SelectedAsset { get; init; }
}

public sealed record PreparedUpdate(string StagingDirectory, string ScriptPath, string TargetExecutablePath);

public sealed class AppUpdateService
{
    public const string LatestReleaseApiUrl = "https://api.github.com/repos/StayHomeLabNet/MojiSafe-Converter/releases/latest";
    public const string ReleasesPageUrl = "https://github.com/StayHomeLabNet/MojiSafe-Converter/releases";
    public const long MaxDownloadBytes = 350L * 1024 * 1024;

    private static readonly HttpClient SharedHttpClient = CreateHttpClient();

    public static Version GetCurrentVersion()
    {
        var assembly = typeof(AppUpdateService).Assembly;
        var infoAttr = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
        if (infoAttr is not null && TryParseVersion(infoAttr.InformationalVersion, out var infoVersion))
        {
            return infoVersion;
        }

        var asmVersion = assembly.GetName().Version;
        return asmVersion is null ? new Version(1, 0, 0) : NormalizeVersion(asmVersion);
    }

    public static string FormatVersion(Version version)
    {
        var normalized = NormalizeVersion(version);
        return $"v{normalized.Major}.{normalized.Minor}.{normalized.Build}";
    }

    public static bool TryParseVersion(string? raw, out Version version)
    {
        version = new Version(0, 0, 0);
        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        var cleaned = raw.Trim();
        if (cleaned.StartsWith('v') || cleaned.StartsWith('V'))
        {
            cleaned = cleaned[1..];
        }

        var plusIndex = cleaned.IndexOf('+');
        if (plusIndex >= 0)
        {
            cleaned = cleaned[..plusIndex];
        }

        var dashIndex = cleaned.IndexOf('-');
        if (dashIndex >= 0)
        {
            cleaned = cleaned[..dashIndex];
        }

        if (!Version.TryParse(cleaned, out var parsed))
        {
            return false;
        }

        version = NormalizeVersion(parsed);
        return true;
    }

    public static bool IsTrustedDownloadUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return false;
        }

        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var host = uri.Host;
        return host.Equals("github.com", StringComparison.OrdinalIgnoreCase)
               || host.EndsWith(".github.com", StringComparison.OrdinalIgnoreCase)
               || host.Equals("githubusercontent.com", StringComparison.OrdinalIgnoreCase)
               || host.EndsWith(".githubusercontent.com", StringComparison.OrdinalIgnoreCase);
    }

    public static ReleaseAssetInfo? SelectBestAsset(IReadOnlyList<ReleaseAssetInfo> assets, Architecture architecture)
    {
        var trustedAssets = assets
            .Where(a => !string.IsNullOrWhiteSpace(a.Name) && IsTrustedDownloadUrl(a.DownloadUrl))
            .ToList();
        if (trustedAssets.Count == 0)
        {
            return null;
        }

        if (architecture == Architecture.Arm64)
        {
            var armExe = trustedAssets.FirstOrDefault(a =>
                a.Name.Equals("MojiSafe.ConverterARM64.exe", StringComparison.OrdinalIgnoreCase));
            if (armExe is not null)
            {
                return armExe;
            }
        }

        var x64Exe = trustedAssets.FirstOrDefault(a =>
            a.Name.Equals("MojiSafe.Converter.exe", StringComparison.OrdinalIgnoreCase)
            || a.Name.Equals("MojiSafe Converter.exe", StringComparison.OrdinalIgnoreCase));
        if (x64Exe is not null)
        {
            return x64Exe;
        }

        var x64Zip = trustedAssets.FirstOrDefault(a =>
            a.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)
            && a.Name.Contains("win-x64", StringComparison.OrdinalIgnoreCase));
        if (x64Zip is not null)
        {
            return x64Zip;
        }

        return trustedAssets.FirstOrDefault(a => a.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase));
    }

    public async Task<AppUpdateCheckResult> CheckForUpdatesAsync(CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, LatestReleaseApiUrl);
        using var response = await SharedHttpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return ParseLatestReleaseJson(json, GetCurrentVersion(), RuntimeInformation.ProcessArchitecture);
    }

    public static AppUpdateCheckResult ParseLatestReleaseJson(
        string json,
        Version currentVersion,
        Architecture architecture)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var tagName = root.TryGetProperty("tag_name", out var tagProp) ? tagProp.GetString() ?? string.Empty : string.Empty;
        if (!TryParseVersion(tagName, out var latestVersion))
        {
            throw new InvalidOperationException($"リリースバージョンの解析に失敗しました: {tagName}");
        }

        var htmlUrl = root.TryGetProperty("html_url", out var urlProp) ? urlProp.GetString() ?? ReleasesPageUrl : ReleasesPageUrl;
        if (!IsTrustedDownloadUrl(htmlUrl))
        {
            htmlUrl = ReleasesPageUrl;
        }

        var body = root.TryGetProperty("body", out var bodyProp) ? bodyProp.GetString() ?? string.Empty : string.Empty;
        var assets = new List<ReleaseAssetInfo>();
        if (root.TryGetProperty("assets", out var assetsProp) && assetsProp.ValueKind == JsonValueKind.Array)
        {
            foreach (var assetElement in assetsProp.EnumerateArray())
            {
                var name = assetElement.TryGetProperty("name", out var nameProp) ? nameProp.GetString() ?? string.Empty : string.Empty;
                var downloadUrl = assetElement.TryGetProperty("browser_download_url", out var dlProp) ? dlProp.GetString() ?? string.Empty : string.Empty;
                var size = assetElement.TryGetProperty("size", out var sizeProp) && sizeProp.TryGetInt64(out var parsedSize) ? parsedSize : 0;
                assets.Add(new ReleaseAssetInfo
                {
                    Name = name,
                    DownloadUrl = downloadUrl,
                    SizeBytes = size
                });
            }
        }

        var normalizedCurrent = NormalizeVersion(currentVersion);
        return new AppUpdateCheckResult
        {
            CurrentVersion = normalizedCurrent,
            LatestVersion = latestVersion,
            LatestTag = tagName,
            IsUpdateAvailable = latestVersion > normalizedCurrent,
            ReleaseUrl = htmlUrl,
            ReleaseNotes = body,
            SelectedAsset = SelectBestAsset(assets, architecture)
        };
    }

    public async Task<PreparedUpdate> DownloadAndPrepareUpdateAsync(
        AppUpdateCheckResult checkResult,
        string targetExecutablePath,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (checkResult.SelectedAsset is null)
        {
            throw new InvalidOperationException("更新用のダウンロードアセットが見つかりませんでした。");
        }

        var asset = checkResult.SelectedAsset;
        if (!IsTrustedDownloadUrl(asset.DownloadUrl))
        {
            throw new InvalidOperationException("信頼されていないダウンロードURLです。");
        }

        if (asset.SizeBytes > MaxDownloadBytes)
        {
            throw new InvalidOperationException("更新ファイルのサイズが上限を超えています。");
        }

        var stagingDirectory = Path.Combine(Path.GetTempPath(), "MojiSafeUpdate", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stagingDirectory);

        try
        {
            var downloadedPath = Path.Combine(stagingDirectory, Path.GetFileName(asset.Name));
            await DownloadFileAsync(asset.DownloadUrl, downloadedPath, asset.SizeBytes, progress, cancellationToken);

            string stagedExecutablePath;
            if (downloadedPath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                stagedExecutablePath = ExtractExecutableFromZip(downloadedPath, stagingDirectory);
            }
            else
            {
                VerifyExecutableHeader(downloadedPath);
                stagedExecutablePath = downloadedPath;
            }

            var scriptPath = Path.Combine(stagingDirectory, "apply_update.ps1");
            var script = BuildUpdaterScript(
                Environment.ProcessId,
                stagedExecutablePath,
                Path.GetFullPath(targetExecutablePath),
                stagingDirectory);
            await File.WriteAllTextAsync(scriptPath, script, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true), cancellationToken);

            return new PreparedUpdate(stagingDirectory, scriptPath, Path.GetFullPath(targetExecutablePath));
        }
        catch
        {
            TryDeleteDirectory(stagingDirectory);
            throw;
        }
    }

    public void LaunchUpdater(PreparedUpdate preparedUpdate)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"{preparedUpdate.ScriptPath}\"",
            UseShellExecute = true,
            WindowStyle = ProcessWindowStyle.Hidden
        });
    }

    private static async Task DownloadFileAsync(
        string downloadUrl,
        string destinationPath,
        long expectedSize,
        IProgress<int>? progress,
        CancellationToken cancellationToken)
    {
        using var response = await SharedHttpClient.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        var totalBytes = response.Content.Headers.ContentLength ?? expectedSize;
        if (totalBytes > MaxDownloadBytes)
        {
            throw new InvalidOperationException("更新ファイルのサイズが上限を超えています。");
        }

        await using var sourceStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        await using var targetStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);

        var buffer = new byte[81920];
        long downloaded = 0;
        var lastReportedPercent = -1;

        int read;
        while ((read = await sourceStream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            downloaded += read;
            if (downloaded > MaxDownloadBytes)
            {
                throw new InvalidOperationException("更新ファイルのダウンロードサイズが上限を超えました。");
            }

            await targetStream.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
            if (totalBytes > 0 && progress is not null)
            {
                var percent = (int)Math.Clamp((downloaded * 100L) / totalBytes, 0, 100);
                if (percent != lastReportedPercent)
                {
                    lastReportedPercent = percent;
                    progress.Report(percent);
                }
            }
        }
    }

    private static string ExtractExecutableFromZip(string zipPath, string stagingDirectory)
    {
        var extractDir = Path.Combine(stagingDirectory, "extracted");
        Directory.CreateDirectory(extractDir);
        var extractRoot = extractDir.EndsWith(Path.DirectorySeparatorChar)
            ? extractDir
            : extractDir + Path.DirectorySeparatorChar;

        using var archive = ZipFile.OpenRead(zipPath);
        long totalBytes = 0;
        string? foundExe = null;

        foreach (var entry in archive.Entries)
        {
            if (string.IsNullOrEmpty(entry.Name))
            {
                continue;
            }

            var destinationPath = Path.GetFullPath(Path.Combine(extractDir, entry.FullName));
            if (!destinationPath.StartsWith(extractRoot, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("更新ZIP内に不正なパスが含まれています。");
            }

            totalBytes += entry.Length;
            if (totalBytes > MaxDownloadBytes)
            {
                throw new InvalidOperationException("更新ZIPの展開サイズが上限を超えています。");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
            entry.ExtractToFile(destinationPath, overwrite: true);

            if (entry.Name.Equals("MojiSafe Converter.exe", StringComparison.OrdinalIgnoreCase)
                || entry.Name.Equals("MojiSafe.Converter.exe", StringComparison.OrdinalIgnoreCase))
            {
                foundExe = destinationPath;
            }
        }

        if (foundExe is null)
        {
            throw new InvalidOperationException("更新ZIP内に MojiSafe Converter.exe が見つかりませんでした。");
        }

        VerifyExecutableHeader(foundExe);
        return foundExe;
    }

    private static void VerifyExecutableHeader(string filePath)
    {
        using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length < 2)
        {
            throw new InvalidOperationException("ダウンロードされた更新ファイルが破損しています。");
        }

        var b0 = stream.ReadByte();
        var b1 = stream.ReadByte();
        if (b0 != 'M' || b1 != 'Z')
        {
            throw new InvalidOperationException("ダウンロードされたファイルは有効な実行ファイルではありません。");
        }
    }

    private static string BuildUpdaterScript(
        int processId,
        string stagedExecutablePath,
        string targetExecutablePath,
        string stagingDirectory)
    {
        static string EscapeSingleQuotes(string value) => value.Replace("'", "''", StringComparison.Ordinal);

        var escapedSource = EscapeSingleQuotes(stagedExecutablePath);
        var escapedTarget = EscapeSingleQuotes(targetExecutablePath);
        var escapedStaging = EscapeSingleQuotes(stagingDirectory);

        return $$"""
$ErrorActionPreference = 'Stop'
$pidToWait = {{processId}}
for ($i = 0; $i -lt 60; $i++) {
    if (-not (Get-Process -Id $pidToWait -ErrorAction SilentlyContinue)) {
        break
    }
    Start-Sleep -Milliseconds 500
}

$source = '{{escapedSource}}'
$target = '{{escapedTarget}}'
$staging = '{{escapedStaging}}'

$copied = $false
for ($attempt = 0; $attempt -lt 15; $attempt++) {
    try {
        Copy-Item -LiteralPath $source -Destination $target -Force
        $copied = $true
        break
    } catch {
        Start-Sleep -Milliseconds 400
    }
}

if (-not $copied) {
    throw "Failed to replace $target"
}

Start-Process -FilePath $target
Start-Sleep -Seconds 1
if (Test-Path -LiteralPath $staging) {
    Remove-Item -LiteralPath $staging -Recurse -Force -ErrorAction SilentlyContinue
}
""";
    }

    private static Version NormalizeVersion(Version version)
    {
        var major = Math.Max(0, version.Major);
        var minor = Math.Max(0, version.Minor);
        var build = Math.Max(0, version.Build);
        return new Version(major, minor, build);
    }

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("MojiSafe-Converter", "1.0.1"));
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        return client;
    }

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
        catch
        {
        }
    }
}
