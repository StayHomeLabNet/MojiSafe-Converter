namespace MojiSafe_Converter.Models;

public sealed class ProcessingProfile
{
    public string Name { get; set; } = "Default";
    public string RuleFileName { get; set; } = "replacement_rules.json";
    public string InputEncodingName { get; set; } = "UTF-8";
    public string OutputEncodingName { get; set; } = "shift_jis";
    public string PresetName { get; set; } = "shift_jis";
    public string FallbackMode { get; set; } = "[U+XXXX]";
    public string ExcelSheetName { get; set; } = string.Empty;
    public List<CsvColumnRule> CsvColumnRules { get; set; } = [];
}
