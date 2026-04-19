namespace MojiSafe_Converter.Models;

public sealed class BackupHistoryEntry
{
    public string BackupType { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public string Path { get; set; } = string.Empty;
    public bool IsDictionaryBackup { get; set; }
    public bool IsSettingsBackup { get; set; }
}

public enum BackupHistoryAction
{
    None,
    RestoreDictionary,
    RestoreSettings
}
