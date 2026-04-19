using System.Buffers;
using System.Globalization;
using System.Text;

namespace MojiSafe_Converter.Services;

public static class TextDisplayHelper
{
    public static string ToVisibleText(string value)
    {
        if (value.Length == 0)
        {
            return "(empty)";
        }

        var builder = new StringBuilder(value.Length);
        var index = 0;
        while (index < value.Length)
        {
            var status = Rune.DecodeFromUtf16(value.AsSpan(index), out var rune, out var consumed);
            if (status != OperationStatus.Done)
            {
                builder.Append(ToVisibleInvalidChar(value[index]));
                index++;
                continue;
            }

            builder.Append(ToVisibleRune(rune));
            index += consumed;
        }

        return builder.ToString();
    }

    private static string ToVisibleRune(Rune rune)
    {
        return Rune.GetUnicodeCategory(rune) switch
        {
            UnicodeCategory.Control => $"[{EncodingChecker.ToCodePoint(rune.ToString())}]",
            UnicodeCategory.Format => $"[{EncodingChecker.ToCodePoint(rune.ToString())}]",
            UnicodeCategory.SpaceSeparator when rune.Value != ' ' => $"[{EncodingChecker.ToCodePoint(rune.ToString())}]",
            _ => rune.ToString()
        };
    }

    private static string ToVisibleInvalidChar(char ch)
    {
        return char.GetUnicodeCategory(ch) switch
        {
            UnicodeCategory.Control => $"[U+{(int)ch:X4}]",
            UnicodeCategory.Format => $"[U+{(int)ch:X4}]",
            UnicodeCategory.SpaceSeparator when ch != ' ' => $"[U+{(int)ch:X4}]",
            _ => ch.ToString()
        };
    }
}
