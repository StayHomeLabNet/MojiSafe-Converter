namespace MojiSafe_Converter.Models;

public sealed class BatchOutputNamingOptions
{
    public string Pattern { get; set; } = "{name}_converted{ext}";
    public string PresetName { get; set; } = string.Empty;
}
