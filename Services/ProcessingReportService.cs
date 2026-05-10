using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class ProcessingReportService
{
    public ProcessingReportDocument CreateForConvert(ProcessingOptions options, ProcessingResult result, bool preview)
    {
        return new ProcessingReportDocument
        {
            Mode = "convert",
            Outcome = preview ? "preview" : "completed",
            IsPreview = preview,
            InputPath = options.InputFilePath,
            OutputPath = preview ? string.Empty : options.OutputFilePath,
            WorksheetName = options.ExcelSheetName,
            InputEncodingName = options.InputEncodingName,
            OutputEncodingName = options.OutputEncodingName,
            FallbackMode = options.FallbackMode,
            ProcessedFileCount = result.ProcessedFileCount,
            SuccessFileCount = result.SuccessFileCount,
            FailedFileCount = result.FailedFileCount,
            LogCount = result.Logs.Count,
            ReplacementCount = result.Logs.Count(x => x.Status == "ReplacedByRule"),
            UnmappableTypeCount = result.Summary.Count,
            UnmappableOccurrenceCount = result.Summary.Sum(x => x.Count),
            ChangedLineCount = result.DiffLines.Count,
            LogFilePath = result.LogFilePath,
            Summary = result.Summary.ToList(),
            BatchSummary = result.BatchSummary.ToList()
        };
    }

    public ProcessingReportDocument CreateForCheck(ProcessingOptions options, ProcessingResult result, ConversionCheckResult checkResult)
    {
        return new ProcessingReportDocument
        {
            Mode = "check",
            Outcome = checkResult.Outcome.ToString(),
            IsPreview = true,
            InputPath = options.InputFilePath,
            WorksheetName = options.ExcelSheetName,
            InputEncodingName = options.InputEncodingName,
            OutputEncodingName = options.OutputEncodingName,
            FallbackMode = options.FallbackMode,
            ProcessedFileCount = result.ProcessedFileCount,
            SuccessFileCount = result.SuccessFileCount,
            FailedFileCount = result.FailedFileCount,
            LogCount = result.Logs.Count,
            ReplacementCount = checkResult.ReplacementCount,
            UnmappableTypeCount = checkResult.UnmappableTypeCount,
            UnmappableOccurrenceCount = checkResult.UnmappableOccurrenceCount,
            ChangedLineCount = checkResult.ChangedLineCount,
            Summary = result.Summary.ToList(),
            BatchSummary = result.BatchSummary.ToList()
        };
    }

    public ProcessingReportDocument CreateForBatch(
        string inputFolderPath,
        string outputFolderPath,
        ProcessingOptions options,
        ProcessingResult result,
        BatchOutputNamingOptions namingOptions)
    {
        return new ProcessingReportDocument
        {
            Mode = "batch",
            Outcome = result.FailedFileCount == 0 ? "completed" : result.SuccessFileCount > 0 ? "partial_failure" : "failed",
            InputFolderPath = inputFolderPath,
            OutputFolderPath = outputFolderPath,
            WorksheetName = options.ExcelSheetName,
            InputEncodingName = options.InputEncodingName,
            OutputEncodingName = options.OutputEncodingName,
            FallbackMode = options.FallbackMode,
            NamingPattern = namingOptions.Pattern,
            PresetName = namingOptions.PresetName,
            ProcessedFileCount = result.ProcessedFileCount,
            SuccessFileCount = result.SuccessFileCount,
            FailedFileCount = result.FailedFileCount,
            LogCount = result.Logs.Count,
            ReplacementCount = result.Logs.Count(x => x.Status == "ReplacedByRule"),
            UnmappableTypeCount = result.Summary.Count,
            UnmappableOccurrenceCount = result.Summary.Sum(x => x.Count),
            ChangedLineCount = result.DiffLines.Count,
            LogFilePath = result.LogFilePath,
            BatchErrorFilePath = result.BatchErrorFilePath,
            Summary = result.Summary.ToList(),
            BatchSummary = result.BatchSummary.ToList()
        };
    }

    public void Write(string filePath, ProcessingReportDocument document)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var content = extension switch
        {
            ".json" => RenderJson(document),
            ".html" or ".htm" => RenderHtml(document),
            ".md" or ".markdown" => RenderMarkdown(document),
            _ => throw new InvalidOperationException("Report format must be .json, .md, or .html.")
        };

        File.WriteAllText(filePath, content, new UTF8Encoding(false));
    }

    public string RenderJson(ProcessingReportDocument document)
    {
        return JsonSerializer.Serialize(document, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }

    public string RenderMarkdown(ProcessingReportDocument document)
    {
        var builder = new StringBuilder();
        builder.AppendLine("# Conversion Report");
        builder.AppendLine();
        builder.AppendLine($"- Created (UTC): {document.CreatedAtUtc:yyyy-MM-dd HH:mm:ss}");
        builder.AppendLine($"- Mode: {document.Mode}");
        builder.AppendLine($"- Outcome: {document.Outcome}");
        if (!string.IsNullOrWhiteSpace(document.InputPath))
        {
            builder.AppendLine($"- Input: `{document.InputPath}`");
        }

        if (!string.IsNullOrWhiteSpace(document.OutputPath))
        {
            builder.AppendLine($"- Output: `{document.OutputPath}`");
        }

        if (!string.IsNullOrWhiteSpace(document.InputFolderPath))
        {
            builder.AppendLine($"- Input folder: `{document.InputFolderPath}`");
        }

        if (!string.IsNullOrWhiteSpace(document.OutputFolderPath))
        {
            builder.AppendLine($"- Output folder: `{document.OutputFolderPath}`");
        }

        if (!string.IsNullOrWhiteSpace(document.WorksheetName))
        {
            builder.AppendLine($"- Worksheet: `{document.WorksheetName}`");
        }

        builder.AppendLine($"- Input encoding: `{document.InputEncodingName}`");
        builder.AppendLine($"- Output encoding: `{document.OutputEncodingName}`");
        builder.AppendLine($"- Fallback: `{document.FallbackMode}`");
        builder.AppendLine();
        builder.AppendLine("## Summary");
        builder.AppendLine();
        builder.AppendLine($"- Processed files: {document.ProcessedFileCount}");
        builder.AppendLine($"- Success: {document.SuccessFileCount}");
        builder.AppendLine($"- Failed: {document.FailedFileCount}");
        builder.AppendLine($"- Log entries: {document.LogCount}");
        builder.AppendLine($"- Rule replacements: {document.ReplacementCount}");
        builder.AppendLine($"- Unmappable character types: {document.UnmappableTypeCount}");
        builder.AppendLine($"- Unmappable occurrences: {document.UnmappableOccurrenceCount}");
        builder.AppendLine($"- Changed lines: {document.ChangedLineCount}");

        if (!string.IsNullOrWhiteSpace(document.NamingPattern))
        {
            builder.AppendLine($"- Naming pattern: `{document.NamingPattern}`");
        }

        if (!string.IsNullOrWhiteSpace(document.PresetName))
        {
            builder.AppendLine($"- Preset: `{document.PresetName}`");
        }

        if (!string.IsNullOrWhiteSpace(document.LogFilePath))
        {
            builder.AppendLine($"- Log file: `{document.LogFilePath}`");
        }

        if (!string.IsNullOrWhiteSpace(document.BatchErrorFilePath))
        {
            builder.AppendLine($"- Batch errors: `{document.BatchErrorFilePath}`");
        }

        if (document.Summary.Count > 0)
        {
            builder.AppendLine();
            builder.AppendLine("## Unmappable Characters");
            builder.AppendLine();
            builder.AppendLine("| Character | Code Point | Count | Suggested Replacement |");
            builder.AppendLine("| --- | --- | ---: | --- |");
            foreach (var entry in document.Summary.Take(20))
            {
                builder.AppendLine($"| `{EscapePipes(entry.CharacterDisplay)}` | `{entry.UnicodeCodePoint}` | {entry.Count} | `{EscapePipes(entry.SuggestedReplacement)}` |");
            }
        }

        var failedItems = document.BatchSummary.Where(x => !string.Equals(x.Status, "Success", StringComparison.OrdinalIgnoreCase) && !string.Equals(x.Status, "成功", StringComparison.OrdinalIgnoreCase)).ToList();
        if (failedItems.Count > 0)
        {
            builder.AppendLine();
            builder.AppendLine("## Batch Failures");
            builder.AppendLine();
            builder.AppendLine("| Input | Output | Status | Error |");
            builder.AppendLine("| --- | --- | --- | --- |");
            foreach (var item in failedItems.Take(20))
            {
                builder.AppendLine($"| `{EscapePipes(item.InputFilePath)}` | `{EscapePipes(item.OutputFilePath)}` | `{EscapePipes(item.Status)}` | `{EscapePipes(item.ErrorMessage)}` |");
            }
        }

        return builder.ToString();
    }

    public string RenderHtml(ProcessingReportDocument document)
    {
        var builder = new StringBuilder();
        builder.AppendLine("<!DOCTYPE html>");
        builder.AppendLine("<html lang=\"en\">");
        builder.AppendLine("<head>");
        builder.AppendLine("<meta charset=\"utf-8\">");
        builder.AppendLine("<title>Conversion Report</title>");
        builder.AppendLine("<style>body{font-family:Segoe UI,Arial,sans-serif;margin:24px;line-height:1.5}table{border-collapse:collapse;width:100%;margin-top:12px}th,td{border:1px solid #ccc;padding:6px 8px;text-align:left}th{background:#f3f3f3}code{background:#f6f6f6;padding:1px 4px}</style>");
        builder.AppendLine("</head>");
        builder.AppendLine("<body>");
        builder.AppendLine("<h1>Conversion Report</h1>");
        builder.AppendLine("<ul>");
        builder.AppendLine($"<li>Created (UTC): {document.CreatedAtUtc:yyyy-MM-dd HH:mm:ss}</li>");
        builder.AppendLine($"<li>Mode: {Html(document.Mode)}</li>");
        builder.AppendLine($"<li>Outcome: {Html(document.Outcome)}</li>");
        AppendListItem(builder, "Input", document.InputPath);
        AppendListItem(builder, "Output", document.OutputPath);
        AppendListItem(builder, "Input folder", document.InputFolderPath);
        AppendListItem(builder, "Output folder", document.OutputFolderPath);
        AppendListItem(builder, "Worksheet", document.WorksheetName);
        AppendListItem(builder, "Input encoding", document.InputEncodingName);
        AppendListItem(builder, "Output encoding", document.OutputEncodingName);
        AppendListItem(builder, "Fallback", document.FallbackMode);
        builder.AppendLine("</ul>");
        builder.AppendLine("<h2>Summary</h2>");
        builder.AppendLine("<table><tbody>");
        AppendTableRow(builder, "Processed files", document.ProcessedFileCount.ToString());
        AppendTableRow(builder, "Success", document.SuccessFileCount.ToString());
        AppendTableRow(builder, "Failed", document.FailedFileCount.ToString());
        AppendTableRow(builder, "Log entries", document.LogCount.ToString());
        AppendTableRow(builder, "Rule replacements", document.ReplacementCount.ToString());
        AppendTableRow(builder, "Unmappable character types", document.UnmappableTypeCount.ToString());
        AppendTableRow(builder, "Unmappable occurrences", document.UnmappableOccurrenceCount.ToString());
        AppendTableRow(builder, "Changed lines", document.ChangedLineCount.ToString());
        if (!string.IsNullOrWhiteSpace(document.NamingPattern))
        {
            AppendTableRow(builder, "Naming pattern", document.NamingPattern);
        }

        if (!string.IsNullOrWhiteSpace(document.PresetName))
        {
            AppendTableRow(builder, "Preset", document.PresetName);
        }

        if (!string.IsNullOrWhiteSpace(document.LogFilePath))
        {
            AppendTableRow(builder, "Log file", document.LogFilePath);
        }

        if (!string.IsNullOrWhiteSpace(document.BatchErrorFilePath))
        {
            AppendTableRow(builder, "Batch errors", document.BatchErrorFilePath);
        }

        builder.AppendLine("</tbody></table>");

        if (document.Summary.Count > 0)
        {
            builder.AppendLine("<h2>Unmappable Characters</h2>");
            builder.AppendLine("<table><thead><tr><th>Character</th><th>Code Point</th><th>Count</th><th>Suggested Replacement</th></tr></thead><tbody>");
            foreach (var entry in document.Summary.Take(20))
            {
                builder.AppendLine($"<tr><td><code>{Html(entry.CharacterDisplay)}</code></td><td><code>{Html(entry.UnicodeCodePoint)}</code></td><td>{entry.Count}</td><td><code>{Html(entry.SuggestedReplacement)}</code></td></tr>");
            }

            builder.AppendLine("</tbody></table>");
        }

        var failedItems = document.BatchSummary.Where(x => !string.Equals(x.Status, "Success", StringComparison.OrdinalIgnoreCase) && !string.Equals(x.Status, "成功", StringComparison.OrdinalIgnoreCase)).ToList();
        if (failedItems.Count > 0)
        {
            builder.AppendLine("<h2>Batch Failures</h2>");
            builder.AppendLine("<table><thead><tr><th>Input</th><th>Output</th><th>Status</th><th>Error</th></tr></thead><tbody>");
            foreach (var item in failedItems.Take(20))
            {
                builder.AppendLine($"<tr><td><code>{Html(item.InputFilePath)}</code></td><td><code>{Html(item.OutputFilePath)}</code></td><td>{Html(item.Status)}</td><td>{Html(item.ErrorMessage)}</td></tr>");
            }

            builder.AppendLine("</tbody></table>");
        }

        builder.AppendLine("</body>");
        builder.AppendLine("</html>");
        return builder.ToString();
    }

    private static void AppendListItem(StringBuilder builder, string label, string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            builder.AppendLine($"<li>{Html(label)}: <code>{Html(value)}</code></li>");
        }
    }

    private static void AppendTableRow(StringBuilder builder, string label, string value)
    {
        builder.AppendLine($"<tr><th>{Html(label)}</th><td>{Html(value)}</td></tr>");
    }

    private static string EscapePipes(string value)
    {
        return value.Replace("|", "\\|", StringComparison.Ordinal);
    }

    private static string Html(string value)
    {
        return System.Net.WebUtility.HtmlEncode(value);
    }
}
