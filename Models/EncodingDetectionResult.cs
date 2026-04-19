namespace MojiSafe_Converter.Models;

public sealed class EncodingDetectionResult
{
    public string DisplayName { get; init; } = "UTF-8";
    public int Confidence { get; init; }
    public string Reason { get; init; } = string.Empty;
}
