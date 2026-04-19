using System.Text;

namespace MojiSafe_Converter.Services;

public sealed record EncodingDefinition(string DisplayName, string EncodingName, bool EmitBom);

public static class EncodingCatalog
{
    public static IReadOnlyList<EncodingDefinition> All { get; } =
    [
        new("UTF-8", "utf-8", false),
        new("UTF-8 BOM", "utf-8", true),
        new("UTF-16 LE", "utf-16LE", true),
        new("UTF-16 BE", "utf-16BE", true),
        new("UTF-32 LE", "utf-32LE", true),
        new("UTF-32 BE", "utf-32BE", true),
        new("cp932", "shift_jis", false),
        new("shift_jis", "shift_jis", false),
        new("EUC-JP", "euc-jp", false),
        new("ISO-2022-JP", "iso-2022-jp", false),
        new("windows-1252", "windows-1252", false),
        new("ISO-8859-1", "iso-8859-1", false),
        new("GB18030", "gb18030", false),
        new("Big5", "big5", false),
        new("EUC-KR", "euc-kr", false)
    ];

    public static string[] DisplayNames => All.Select(e => e.DisplayName).ToArray();

    public static Encoding GetEncoding(string displayName, bool strict)
    {
        var definition = Find(displayName);
        if (IsUtfEncoding(definition.EncodingName))
        {
            return CreateUnicodeEncoding(definition, strict);
        }

        return strict
            ? Encoding.GetEncoding(definition.EncodingName, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)
            : Encoding.GetEncoding(definition.EncodingName);
    }

    public static string NormalizeDisplayName(string value)
    {
        return Find(value).DisplayName;
    }

    public static string PresetNameForOutputEncoding(string outputEncodingName)
    {
        return NormalizeDisplayName(outputEncodingName).Replace(" ", "_").Replace("-", "_").ToLowerInvariant();
    }

    private static EncodingDefinition Find(string value)
    {
        var normalized = value.Trim();
        var match = All.FirstOrDefault(e => string.Equals(e.DisplayName, normalized, StringComparison.OrdinalIgnoreCase))
            ?? All.FirstOrDefault(e => string.Equals(e.EncodingName, normalized, StringComparison.OrdinalIgnoreCase));
        if (match is not null)
        {
            return match;
        }

        return normalized.ToLowerInvariant() switch
        {
            "utf8" => All[0],
            "utf-8-bom" => All[1],
            "unicode" => All[2],
            "utf-16" => All[2],
            "utf-16le" => All[2],
            "bigendianunicode" => All[3],
            "utf-16be" => All[3],
            "utf-32" => All[4],
            "utf-32le" => All[4],
            "utf-32be" => All[5],
            "cp932" => All[6],
            "windows-31j" => All[6],
            "shift-jis" => All[7],
            "sjis" => All[7],
            "51932" => All[8],
            "50220" => All[9],
            "1252" => All[10],
            "28591" => All[11],
            "54936" => All[12],
            "950" => All[13],
            "51949" => All[14],
            _ => new EncodingDefinition(value, value, false)
        };
    }

    private static bool IsUtfEncoding(string encodingName)
    {
        return encodingName is "utf-8" or "utf-16LE" or "utf-16BE" or "utf-32LE" or "utf-32BE";
    }

    private static Encoding CreateUnicodeEncoding(EncodingDefinition definition, bool strict)
    {
        var encoderFallback = strict ? EncoderFallback.ExceptionFallback : EncoderFallback.ReplacementFallback;
        var decoderFallback = strict ? DecoderFallback.ExceptionFallback : DecoderFallback.ReplacementFallback;

        return definition.EncodingName switch
        {
            "utf-8" => new UTF8Encoding(definition.EmitBom, throwOnInvalidBytes: strict),
            "utf-16LE" => new UnicodeEncoding(bigEndian: false, byteOrderMark: definition.EmitBom, throwOnInvalidBytes: strict),
            "utf-16BE" => new UnicodeEncoding(bigEndian: true, byteOrderMark: definition.EmitBom, throwOnInvalidBytes: strict),
            "utf-32LE" => new UTF32Encoding(bigEndian: false, byteOrderMark: definition.EmitBom, throwOnInvalidCharacters: strict),
            "utf-32BE" => new UTF32Encoding(bigEndian: true, byteOrderMark: definition.EmitBom, throwOnInvalidCharacters: strict),
            _ => Encoding.GetEncoding(definition.EncodingName, encoderFallback, decoderFallback)
        };
    }
}
