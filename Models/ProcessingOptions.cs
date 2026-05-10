namespace MojiSafe_Converter.Models;

public sealed class ProcessingOptions
{
    public string InputFilePath { get; set; } = string.Empty;
    public string OutputFilePath { get; set; } = string.Empty;
    public string InputEncodingName { get; set; } = "UTF-8";
    public string OutputEncodingName { get; set; } = "cp932";
    public string FallbackMode { get; set; } = "[U+XXXX]";
    public string ExcelSheetName { get; set; } = string.Empty;
    public List<CsvColumnRule> CsvColumnRules { get; set; } = [];
}
