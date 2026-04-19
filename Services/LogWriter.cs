using System.Text;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class LogWriter
{
    public string Write(string outputFilePath, IReadOnlyList<ReplacementLogEntry> logs)
    {
        var logPath = CreateLogFilePath(outputFilePath);
        using var writer = new StreamWriter(logPath, false, new UTF8Encoding(true));
        writer.WriteLine("FilePath,LineNumber,ColumnIndex,CharIndex,Original,OriginalDisplay,Replacement,ReplacementDisplay,UnicodeCodePoint,ContextBefore,ContextAfter,Status,RuleType,RuleSource,RuleCategory,RuleNote,MatchType,Priority");
        foreach (var log in logs)
        {
            writer.WriteLine(string.Join(",", new[]
            {
                Escape(log.FilePath),
                log.LineNumber.ToString(),
                log.ColumnIndex.ToString(),
                log.CharIndex.ToString(),
                Escape(log.Original),
                Escape(log.OriginalDisplay),
                Escape(log.Replacement),
                Escape(log.ReplacementDisplay),
                Escape(log.UnicodeCodePoint),
                Escape(log.ContextBefore),
                Escape(log.ContextAfter),
                Escape(log.Status),
                Escape(log.RuleType),
                Escape(log.RuleSource),
                Escape(log.RuleCategory),
                Escape(log.RuleNote),
                Escape(log.MatchType),
                log.Priority.ToString()
            }));
        }

        return logPath;
    }

    public string WriteBatchErrors(string outputFolderPath, IReadOnlyList<BatchSummaryEntry> batchSummary)
    {
        var errors = batchSummary.Where(x => x.Status == "失敗").ToList();
        if (errors.Count == 0)
        {
            return string.Empty;
        }

        Directory.CreateDirectory(outputFolderPath);
        var errorPath = CreateBatchErrorFilePath(outputFolderPath);
        using var writer = new StreamWriter(errorPath, false, new UTF8Encoding(true));
        writer.WriteLine("Status,InputFilePath,OutputFilePath,ReplacementCount,UnmappableCount,LogCount,ErrorMessage");
        foreach (var error in errors)
        {
            writer.WriteLine(string.Join(",", new[]
            {
                Escape(error.Status),
                Escape(error.InputFilePath),
                Escape(error.OutputFilePath),
                error.ReplacementCount.ToString(),
                error.UnmappableCount.ToString(),
                error.LogCount.ToString(),
                Escape(error.ErrorMessage)
            }));
        }

        return errorPath;
    }

    private static string CreateLogFilePath(string outputFilePath)
    {
        var directory = Path.GetDirectoryName(outputFilePath) ?? string.Empty;
        var fileName = Path.GetFileName(outputFilePath);
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var logPath = Path.Combine(directory, $"{fileName}.replacement_log_{timestamp}.csv");

        var suffix = 1;
        while (File.Exists(logPath))
        {
            logPath = Path.Combine(directory, $"{fileName}.replacement_log_{timestamp}_{suffix}.csv");
            suffix++;
        }

        return logPath;
    }

    private static string CreateBatchErrorFilePath(string outputFolderPath)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var errorPath = Path.Combine(outputFolderPath, $"batch_errors_{timestamp}.csv");

        var suffix = 1;
        while (File.Exists(errorPath))
        {
            errorPath = Path.Combine(outputFolderPath, $"batch_errors_{timestamp}_{suffix}.csv");
            suffix++;
        }

        return errorPath;
    }

    private static string Escape(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
