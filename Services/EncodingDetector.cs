using System.Text;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class EncodingDetector
{
    private static readonly string[] ScoredCandidates =
    [
        "cp932",
        "EUC-JP",
        "GB18030",
        "Big5",
        "EUC-KR",
        "windows-1252",
        "ISO-8859-1"
    ];

    public const int MaxSampleBytes = 256 * 1024;

    public EncodingDetectionResult Detect(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("入力ファイルが見つかりません。", filePath);
        }

        var (bytes, wasTruncated) = ReadSampleBytes(filePath, MaxSampleBytes);
        if (bytes.Length == 0)
        {
            return new EncodingDetectionResult
            {
                DisplayName = "UTF-8",
                Confidence = 50,
                Reason = "空ファイルのため UTF-8 として扱います。"
            };
        }

        var bomResult = DetectBom(bytes);
        if (bomResult is not null)
        {
            return bomResult;
        }

        var unicodeResult = DetectUnicodeByNullPattern(bytes);
        if (unicodeResult is not null)
        {
            return unicodeResult;
        }

        if (LooksLikeIso2022Jp(bytes))
        {
            return new EncodingDetectionResult
            {
                DisplayName = "ISO-2022-JP",
                Confidence = 95,
                Reason = "ISO-2022-JP のエスケープシーケンスを検出しました。"
            };
        }

        if (TryDecode(bytes, "UTF-8", wasTruncated, out _))
        {
            var nonAsciiCount = bytes.Count(b => b >= 0x80);
            return new EncodingDetectionResult
            {
                DisplayName = "UTF-8",
                Confidence = nonAsciiCount > 0 ? 90 : 60,
                Reason = nonAsciiCount > 0
                    ? "UTF-8 として厳密にデコードできました。"
                    : "ASCII のみのため複数の文字コードで読めます。既定として UTF-8 を選択しました。"
            };
        }

        var best = ScoredCandidates
            .Select(candidate => ScoreCandidate(bytes, candidate, wasTruncated))
            .Where(result => result.Score >= 0)
            .OrderByDescending(result => result.Score)
            .FirstOrDefault();

        if (best.DisplayName is not null)
        {
            return new EncodingDetectionResult
            {
                DisplayName = best.DisplayName,
                Confidence = Math.Clamp(best.Score, 40, 90),
                Reason = best.Reason
            };
        }

        return new EncodingDetectionResult
        {
            DisplayName = "cp932",
            Confidence = 30,
            Reason = "明確な判定ができませんでした。日本語Windows運用を想定して cp932 を選択しました。"
        };
    }

    private static (byte[] Bytes, bool WasTruncated) ReadSampleBytes(string filePath, int maxBytes)
    {
        using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        var targetLength = (int)Math.Min(stream.Length, maxBytes);
        var buffer = new byte[targetLength];
        var offset = 0;
        while (offset < targetLength)
        {
            var read = stream.Read(buffer, offset, targetLength - offset);
            if (read <= 0)
            {
                break;
            }

            offset += read;
        }

        if (offset < buffer.Length)
        {
            Array.Resize(ref buffer, offset);
        }

        return (buffer, stream.Length > offset);
    }

    private static EncodingDetectionResult? DetectBom(byte[] bytes)
    {
        if (StartsWith(bytes, [0x00, 0x00, 0xFE, 0xFF]))
        {
            return Bom("UTF-32 BE");
        }

        if (StartsWith(bytes, [0xFF, 0xFE, 0x00, 0x00]))
        {
            return Bom("UTF-32 LE");
        }

        if (StartsWith(bytes, [0xEF, 0xBB, 0xBF]))
        {
            return Bom("UTF-8 BOM");
        }

        if (StartsWith(bytes, [0xFE, 0xFF]))
        {
            return Bom("UTF-16 BE");
        }

        if (StartsWith(bytes, [0xFF, 0xFE]))
        {
            return Bom("UTF-16 LE");
        }

        return null;

        static EncodingDetectionResult Bom(string displayName)
        {
            return new EncodingDetectionResult
            {
                DisplayName = displayName,
                Confidence = 100,
                Reason = "BOM を検出しました。"
            };
        }
    }

    private static EncodingDetectionResult? DetectUnicodeByNullPattern(byte[] bytes)
    {
        if (bytes.Length < 8)
        {
            return null;
        }

        var sampleLength = Math.Min(bytes.Length, 4096);
        var evenNulls = 0;
        var oddNulls = 0;
        for (var i = 0; i < sampleLength; i++)
        {
            if (bytes[i] != 0)
            {
                continue;
            }

            if (i % 2 == 0)
            {
                evenNulls++;
            }
            else
            {
                oddNulls++;
            }
        }

        var pairs = sampleLength / 2;
        if (pairs > 0 && oddNulls > pairs * 0.6 && evenNulls < pairs * 0.1)
        {
            return new EncodingDetectionResult
            {
                DisplayName = "UTF-16 LE",
                Confidence = 80,
                Reason = "BOM はありませんが、UTF-16 LE らしい NULL バイト配置を検出しました。"
            };
        }

        if (pairs > 0 && evenNulls > pairs * 0.6 && oddNulls < pairs * 0.1)
        {
            return new EncodingDetectionResult
            {
                DisplayName = "UTF-16 BE",
                Confidence = 80,
                Reason = "BOM はありませんが、UTF-16 BE らしい NULL バイト配置を検出しました。"
            };
        }

        return null;
    }

    private static bool LooksLikeIso2022Jp(byte[] bytes)
    {
        for (var i = 0; i < bytes.Length - 2; i++)
        {
            if (bytes[i] != 0x1B)
            {
                continue;
            }

            if (bytes[i + 1] == 0x24 && bytes[i + 2] is 0x40 or 0x42)
            {
                return true;
            }

            if (bytes[i + 1] == 0x28 && bytes[i + 2] is 0x42 or 0x49 or 0x4A)
            {
                return true;
            }
        }

        return false;
    }

    private static (string? DisplayName, int Score, string Reason) ScoreCandidate(byte[] bytes, string displayName, bool allowTrailingIncompleteChar)
    {
        if (!TryDecode(bytes, displayName, allowTrailingIncompleteChar, out var text))
        {
            return (null, -1, string.Empty);
        }

        var replacementCount = text.Count(ch => ch == '\uFFFD');
        if (replacementCount > 0)
        {
            return (displayName, 0, $"{displayName} では置換文字が発生しました。");
        }

        var controlCount = text.Count(IsUnexpectedControl);
        var japaneseCount = text.Count(IsJapanese);
        var printableCount = text.Count(ch => !char.IsControl(ch) || ch is '\r' or '\n' or '\t');
        var length = Math.Max(text.Length, 1);
        var japaneseScore = (int)Math.Round((double)japaneseCount / length * 80);
        var printableScore = (int)Math.Round((double)printableCount / length * 20);
        var penalty = Math.Min(40, controlCount * 5);
        var score = 35 + japaneseScore + printableScore - penalty;

        if (displayName is "windows-1252" or "ISO-8859-1" && japaneseCount == 0)
        {
            score = Math.Min(score, 55);
        }

        return (displayName, Math.Clamp(score, 0, 90), $"{displayName} としてデコードでき、文字分布から最も自然と判定しました。");
    }

    private static bool TryDecode(byte[] bytes, string displayName, bool allowTrailingIncompleteChar, out string text)
    {
        var encoding = EncodingCatalog.GetEncoding(displayName, strict: true);
        var maxTrim = allowTrailingIncompleteChar ? Math.Min(3, Math.Max(0, bytes.Length - 1)) : 0;
        for (var trim = 0; trim <= maxTrim; trim++)
        {
            try
            {
                text = encoding.GetString(bytes, 0, bytes.Length - trim);
                return true;
            }
            catch (DecoderFallbackException)
            {
            }
            catch (ArgumentException)
            {
            }
        }

        text = string.Empty;
        return false;
    }

    private static bool StartsWith(byte[] bytes, byte[] prefix)
    {
        return bytes.Length >= prefix.Length && prefix.Where((value, index) => bytes[index] == value).Count() == prefix.Length;
    }

    private static bool IsUnexpectedControl(char ch)
    {
        return char.IsControl(ch) && ch is not '\r' and not '\n' and not '\t';
    }

    private static bool IsJapanese(char ch)
    {
        return ch is >= '\u3040' and <= '\u30FF'
            or >= '\u3400' and <= '\u9FFF'
            or >= '\uF900' and <= '\uFAFF'
            or >= '\uFF61' and <= '\uFF9F';
    }
}
