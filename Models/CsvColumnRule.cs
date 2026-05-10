namespace MojiSafe_Converter.Models;

public sealed class CsvColumnRule
{
    public int ColumnIndex { get; set; }
    public bool DisableRuleReplacement { get; set; }
    public string AllowedCategories { get; set; } = string.Empty;
    public string FallbackMode { get; set; } = string.Empty;

    public List<string> GetAllowedCategoryList()
    {
        return AllowedCategories
            .Split([',', '、', '，'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public string GetEffectiveFallbackMode(string defaultFallbackMode)
    {
        return string.IsNullOrWhiteSpace(FallbackMode) ? defaultFallbackMode : FallbackMode;
    }
}
