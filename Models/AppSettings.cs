namespace MojiSafe_Converter.Models;

public sealed class AppSettings
{
    public bool ConfirmBeforeRun { get; set; } = true;
    public string Language { get; set; } = "ja";
}
