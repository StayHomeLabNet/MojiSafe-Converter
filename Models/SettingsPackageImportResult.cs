namespace MojiSafe_Converter.Models;

public sealed class SettingsPackageImportResult
{
    public string BackupDirectory { get; set; } = string.Empty;
    public int ImportedFileCount { get; set; }
    public List<string> ImportedFileNames { get; set; } = [];
    public List<string> ProfileNames { get; set; } = [];
    public List<string> RuleFileNames { get; set; } = [];
    public int OutputNamePresetCount { get; set; }
    public bool ImportedAppSettings { get; set; }
}
