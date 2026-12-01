using System.Buffers;
using System.Text;

namespace MojiSafe_Converter.Services;

public sealed class EncodingChecker
{
    public Encoding GetEncoding(string name, bool strict)
    {
        return EncodingCatalog.GetEncoding(name, strict);
    }

    public bool CanEncode(string value, Encoding strictEncoding)
    {
        try
        {
            strictEncoding.GetBytes(value);
            return true;
        }
        catch (EncoderFallbackException)
        {
            return false;
        }
    }

    public static string NormalizeEncodingName(string name)
    {
        return EncodingCatalog.NormalizeDisplayName(name);
    }

    public static bool IsSingleScalar(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        var status = Rune.DecodeFromUtf16(value.AsSpan(), out _, out var consumed);
        return status == OperationStatus.Done && consumed == value.Length;
    }

    public static string ToCodePoint(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var status = Rune.DecodeFromUtf16(value.AsSpan(), out var rune, out _);
        if (status == OperationStatus.Done)
        {
            return $"U+{rune.Value:X4}";
        }

        var codePoint = value[0];
        return $"U+{codePoint:X4}";
    }
}
