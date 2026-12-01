namespace MojiSafe_Converter.Services;

public static class CsvSecurityHelper
{
    public static string SanitizeFormulaValue(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        if (IsFormulaTrigger(value[0]))
        {
            return "'" + value;
        }

        var trimmed = value.AsSpan().TrimStart(" \t\r\n");
        if (!trimmed.IsEmpty && IsFormulaTrigger(trimmed[0]))
        {
            return "'" + value;
        }

        return value;
    }

    public static string EscapeSafeCsv(string? value)
    {
        var sanitized = SanitizeFormulaValue(value);
        return EscapeCsvRaw(sanitized);
    }

    public static string EscapeCsvRaw(string? value)
    {
        var text = value ?? string.Empty;
        return "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }

    private static bool IsFormulaTrigger(char ch)
    {
        return ch is '=' or '+' or '-' or '@' or '\t' or '\r';
    }
}
