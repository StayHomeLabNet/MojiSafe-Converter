using System.Text;
using Microsoft.VisualBasic.FileIO;
using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class ProcessingResult
{
    public List<ReplacementLogEntry> Logs { get; init; } = [];
    public List<UnmappableSummaryEntry> Summary { get; init; } = [];
    public List<DiffLineEntry> DiffLines { get; init; } = [];
    public List<BatchSummaryEntry> BatchSummary { get; init; } = [];
    public string LogFilePath { get; init; } = string.Empty;
    public string BatchErrorFilePath { get; init; } = string.Empty;
    public bool IsPreview { get; init; }
    public int ProcessedFileCount { get; init; }
    public int SuccessFileCount { get; init; }
    public int FailedFileCount { get; init; }
}

public sealed class FileProcessor
{
    private readonly EncodingChecker _encodingChecker = new();
    private readonly TextReplacer _textReplacer = new();
    private readonly LogSummaryService _summaryService = new();
    private readonly LogWriter _logWriter = new();
    private readonly BatchOutputPathService _batchOutputPathService = new();
    private readonly ExcelWorkbookService _excelWorkbookService = new();

    public ProcessingResult Process(
        ProcessingOptions options,
        IReadOnlyList<ReplacementRule> rules,
        IProgress<ProcessingProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        return ProcessCore(options, rules, previewOnly: false, progress, cancellationToken);
    }

    public ProcessingResult Preview(
        ProcessingOptions options,
        IReadOnlyList<ReplacementRule> rules,
        IProgress<ProcessingProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        return ProcessCore(options, rules, previewOnly: true, progress, cancellationToken);
    }

    public ProcessingResult ProcessFolder(
        string inputFolderPath,
        string outputFolderPath,
        ProcessingOptions baseOptions,
        IReadOnlyList<ReplacementRule> rules,
        BatchOutputNamingOptions? namingOptions = null,
        IProgress<ProcessingProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        namingOptions ??= new BatchOutputNamingOptions();
        if (!Directory.Exists(inputFolderPath))
        {
            throw new DirectoryNotFoundException("入力フォルダが見つかりません。");
        }

        Directory.CreateDirectory(outputFolderPath);

        var files = Directory
            .EnumerateFiles(inputFolderPath)
            .Where(path => Path.GetExtension(path).Equals(".txt", StringComparison.OrdinalIgnoreCase)
                           || Path.GetExtension(path).Equals(".csv", StringComparison.OrdinalIgnoreCase))
            .OrderBy(path => path)
            .ToList();

        if (files.Count == 0)
        {
            throw new InvalidOperationException("入力フォルダに TXT / CSV ファイルが見つかりません。");
        }

        var allLogs = new List<ReplacementLogEntry>();
        var allDiffLines = new List<DiffLineEntry>();
        var logPaths = new List<string>();
        var batchSummary = new List<BatchSummaryEntry>();

        for (var fileIndex = 0; fileIndex < files.Count; fileIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var inputFilePath = files[fileIndex];
            progress?.Report(new ProcessingProgress
            {
                Stage = "一括処理中",
                CurrentFilePath = inputFilePath,
                Current = fileIndex + 1,
                Total = files.Count,
                IsIndeterminate = false
            });

            var outputFilePath = _batchOutputPathService.CreateOutputPath(outputFolderPath, inputFilePath, namingOptions);
            var options = new ProcessingOptions
            {
                InputFilePath = inputFilePath,
                OutputFilePath = outputFilePath,
                InputEncodingName = baseOptions.InputEncodingName,
                OutputEncodingName = baseOptions.OutputEncodingName,
                FallbackMode = baseOptions.FallbackMode,
                ExcelSheetName = baseOptions.ExcelSheetName
            };

            try
            {
                var result = Process(options, rules, cancellationToken: cancellationToken);
                allLogs.AddRange(result.Logs);
                allDiffLines.AddRange(result.DiffLines);
                if (!string.IsNullOrEmpty(result.LogFilePath))
                {
                    logPaths.Add(result.LogFilePath);
                }

                batchSummary.Add(CreateBatchSummaryEntry(inputFilePath, outputFilePath, result.Logs, errorMessage: string.Empty));
            }
            catch (Exception ex)
            {
                if (ex is OperationCanceledException)
                {
                    throw;
                }

                batchSummary.Add(new BatchSummaryEntry
                {
                    Status = "失敗",
                    InputFilePath = inputFilePath,
                    OutputFilePath = outputFilePath,
                    ErrorMessage = ex.Message
                });
            }
        }

        progress?.Report(new ProcessingProgress
        {
            Stage = "一括処理完了",
            Current = files.Count,
            Total = files.Count,
            IsIndeterminate = false
        });

        var batchErrorFilePath = _logWriter.WriteBatchErrors(outputFolderPath, batchSummary);

        return new ProcessingResult
        {
            Logs = allLogs,
            Summary = _summaryService.CreateSummary(allLogs),
            DiffLines = allDiffLines,
            BatchSummary = batchSummary,
            LogFilePath = string.Join("; ", logPaths),
            BatchErrorFilePath = batchErrorFilePath,
            IsPreview = false,
            ProcessedFileCount = files.Count,
            SuccessFileCount = batchSummary.Count(x => x.Status == "成功"),
            FailedFileCount = batchSummary.Count(x => x.Status == "失敗")
        };
    }

    private ProcessingResult ProcessCore(
        ProcessingOptions options,
        IReadOnlyList<ReplacementRule> rules,
        bool previewOnly,
        IProgress<ProcessingProgress>? progress,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!previewOnly && string.Equals(Path.GetFullPath(options.InputFilePath), Path.GetFullPath(options.OutputFilePath), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("元ファイルと出力ファイルが同じです。別名で保存してください。");
        }

        if (!File.Exists(options.InputFilePath))
        {
            throw new FileNotFoundException("入力ファイルが見つかりません。", options.InputFilePath);
        }

        if (!previewOnly)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(options.OutputFilePath))!);
        }

        var inputEncoding = _encodingChecker.GetEncoding(options.InputEncodingName, strict: false);
        var outputEncoding = _encodingChecker.GetEncoding(options.OutputEncodingName, strict: false);
        var strictOutputEncoding = _encodingChecker.GetEncoding(options.OutputEncodingName, strict: true);
        var logs = new List<ReplacementLogEntry>();
        var diffLines = new List<DiffLineEntry>();

        progress?.Report(new ProcessingProgress
        {
            Stage = previewOnly ? "プレビュー中" : "変換中",
            CurrentFilePath = options.InputFilePath,
            IsIndeterminate = true
        });

        var extension = Path.GetExtension(options.InputFilePath).ToLowerInvariant();
        var targetOutputPath = previewOnly ? string.Empty : Path.GetFullPath(options.OutputFilePath);
        var tempOutputPath = previewOnly ? string.Empty : CreateTempOutputPath(targetOutputPath);
        try
        {
            if (extension == ".csv")
            {
                ProcessCsv(options, tempOutputPath, rules, inputEncoding, outputEncoding, strictOutputEncoding, logs, diffLines, previewOnly, progress, cancellationToken);
            }
            else if (extension == ".xlsx")
            {
                ProcessExcel(options, tempOutputPath, rules, outputEncoding, strictOutputEncoding, logs, diffLines, previewOnly, progress, cancellationToken);
            }
            else
            {
                ProcessText(options, tempOutputPath, rules, inputEncoding, outputEncoding, strictOutputEncoding, logs, diffLines, previewOnly, progress, cancellationToken);
            }

            cancellationToken.ThrowIfCancellationRequested();
            if (!previewOnly)
            {
                AtomicFileHelper.CommitTempFile(tempOutputPath, targetOutputPath);
            }
        }
        finally
        {
            if (!string.IsNullOrEmpty(tempOutputPath) && File.Exists(tempOutputPath))
            {
                try
                {
                    File.Delete(tempOutputPath);
                }
                catch
                {
                }
            }
        }

        var logPath = previewOnly ? string.Empty : _logWriter.Write(options.OutputFilePath, logs);
        progress?.Report(new ProcessingProgress
        {
            Stage = previewOnly ? "プレビュー完了" : "変換完了",
            CurrentFilePath = options.InputFilePath,
            IsIndeterminate = true
        });

        return new ProcessingResult
        {
            Logs = logs,
            Summary = _summaryService.CreateSummary(logs),
            DiffLines = diffLines,
            LogFilePath = logPath,
            IsPreview = previewOnly,
            ProcessedFileCount = 1,
            SuccessFileCount = 1
        };
    }

    private static BatchSummaryEntry CreateBatchSummaryEntry(
        string inputFilePath,
        string outputFilePath,
        IReadOnlyList<ReplacementLogEntry> logs,
        string errorMessage)
    {
        return new BatchSummaryEntry
        {
            Status = string.IsNullOrEmpty(errorMessage) ? "成功" : "失敗",
            InputFilePath = inputFilePath,
            OutputFilePath = outputFilePath,
            ReplacementCount = logs.Count(l => l.Status == "ReplacedByRule"),
            UnmappableCount = logs.Count(l => l.Status is "UnmappableFallback" or "Dropped"),
            LogCount = logs.Count,
            ErrorMessage = errorMessage
        };
    }

    private static string CreateTempOutputPath(string targetOutputPath)
    {
        var directory = Path.GetDirectoryName(targetOutputPath)!;
        var fileName = Path.GetFileName(targetOutputPath);
        return Path.Combine(directory, $".{fileName}.{Guid.NewGuid():N}.tmp");
    }

    private void ProcessText(
        ProcessingOptions options,
        string writeOutputPath,
        IReadOnlyList<ReplacementRule> rules,
        Encoding inputEncoding,
        Encoding outputEncoding,
        Encoding strictOutputEncoding,
        IList<ReplacementLogEntry> logs,
        IList<DiffLineEntry> diffLines,
        bool previewOnly,
        IProgress<ProcessingProgress>? progress,
        CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(options.InputFilePath, inputEncoding, detectEncodingFromByteOrderMarks: true);
        using var writer = previewOnly ? TextWriter.Null : new StreamWriter(writeOutputPath, false, outputEncoding);

        var lineNumber = 1;
        while (reader.ReadLine() is { } line)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var replaced = _textReplacer.Replace(line, rules, options, strictOutputEncoding, options.InputFilePath, lineNumber, 0, logs);
            AddDiffLineIfChanged(diffLines, options.InputFilePath, lineNumber, line, replaced);
            writer.WriteLine(replaced);
            if (lineNumber % 200 == 0)
            {
                progress?.Report(new ProcessingProgress
                {
                    Stage = previewOnly ? "プレビュー中" : "変換中",
                    CurrentFilePath = options.InputFilePath,
                    Current = lineNumber,
                    IsIndeterminate = true
                });
            }

            lineNumber++;
        }
    }

    private void ProcessCsv(
        ProcessingOptions options,
        string writeOutputPath,
        IReadOnlyList<ReplacementRule> rules,
        Encoding inputEncoding,
        Encoding outputEncoding,
        Encoding strictOutputEncoding,
        IList<ReplacementLogEntry> logs,
        IList<DiffLineEntry> diffLines,
        bool previewOnly,
        IProgress<ProcessingProgress>? progress,
        CancellationToken cancellationToken)
    {
        var columnRules = options.CsvColumnRules
            .Where(rule => rule.ColumnIndex >= 0)
            .GroupBy(rule => rule.ColumnIndex)
            .ToDictionary(group => group.Key, group => group.First());
        var ruleCache = new Dictionary<int, IReadOnlyList<ReplacementRule>>();
        var optionCache = new Dictionary<int, ProcessingOptions>();

        using var parser = new TextFieldParser(options.InputFilePath, inputEncoding)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = false
        };
        parser.SetDelimiters(",");

        using var writer = previewOnly ? TextWriter.Null : new StreamWriter(writeOutputPath, false, outputEncoding);
        var lineNumber = 1;
        while (!parser.EndOfData)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var fields = parser.ReadFields() ?? [];
            var replacedFields = new string[fields.Length];
            for (var i = 0; i < fields.Length; i++)
            {
                var columnRule = columnRules.TryGetValue(i, out var currentColumnRule) ? currentColumnRule : null;
                var effectiveRules = ResolveColumnRules(i, rules, columnRule, ruleCache);
                var effectiveOptions = ResolveColumnOptions(i, options, columnRule, optionCache);
                replacedFields[i] = _textReplacer.Replace(fields[i], effectiveRules, effectiveOptions, strictOutputEncoding, options.InputFilePath, lineNumber, i, logs);
            }

            var originalLine = string.Join(",", fields.Select(EscapeCsv));
            var replacedLine = string.Join(",", replacedFields.Select(EscapeCsv));
            AddDiffLineIfChanged(diffLines, options.InputFilePath, lineNumber, originalLine, replacedLine);
            writer.WriteLine(replacedLine);
            if (lineNumber % 200 == 0)
            {
                progress?.Report(new ProcessingProgress
                {
                    Stage = previewOnly ? "プレビュー中" : "変換中",
                    CurrentFilePath = options.InputFilePath,
                    Current = lineNumber,
                    IsIndeterminate = true
                });
            }

            lineNumber++;
        }
    }

    private void ProcessExcel(
        ProcessingOptions options,
        string writeOutputPath,
        IReadOnlyList<ReplacementRule> rules,
        Encoding outputEncoding,
        Encoding strictOutputEncoding,
        IList<ReplacementLogEntry> logs,
        IList<DiffLineEntry> diffLines,
        bool previewOnly,
        IProgress<ProcessingProgress>? progress,
        CancellationToken cancellationToken)
    {
        var sheetName = _excelWorkbookService.ResolveSheetName(options.InputFilePath, options.ExcelSheetName);
        var rows = _excelWorkbookService.ReadSheetRows(options.InputFilePath, sheetName);
        var effectiveOptions = new ProcessingOptions
        {
            InputFilePath = options.InputFilePath,
            OutputFilePath = options.OutputFilePath,
            InputEncodingName = options.InputEncodingName,
            OutputEncodingName = options.OutputEncodingName,
            FallbackMode = options.FallbackMode,
            ExcelSheetName = sheetName,
            CsvColumnRules = options.CsvColumnRules
        };

        var columnRules = effectiveOptions.CsvColumnRules
            .Where(rule => rule.ColumnIndex >= 0)
            .GroupBy(rule => rule.ColumnIndex)
            .ToDictionary(group => group.Key, group => group.First());
        var ruleCache = new Dictionary<int, IReadOnlyList<ReplacementRule>>();
        var optionCache = new Dictionary<int, ProcessingOptions>();

        using var writer = previewOnly ? TextWriter.Null : new StreamWriter(writeOutputPath, false, outputEncoding);
        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var fields = rows[rowIndex];
            var replacedFields = new string[fields.Length];
            for (var i = 0; i < fields.Length; i++)
            {
                var columnRule = columnRules.TryGetValue(i, out var currentColumnRule) ? currentColumnRule : null;
                var effectiveRules = ResolveColumnRules(i, rules, columnRule, ruleCache);
                var currentOptions = ResolveColumnOptions(i, effectiveOptions, columnRule, optionCache);
                replacedFields[i] = _textReplacer.Replace(fields[i], effectiveRules, currentOptions, strictOutputEncoding, options.InputFilePath, rowIndex + 1, i, logs);
            }

            var originalLine = string.Join(",", fields.Select(EscapeCsv));
            var replacedLine = string.Join(",", replacedFields.Select(EscapeCsv));
            AddDiffLineIfChanged(diffLines, options.InputFilePath, rowIndex + 1, originalLine, replacedLine);
            writer.WriteLine(replacedLine);

            if ((rowIndex + 1) % 200 == 0)
            {
                progress?.Report(new ProcessingProgress
                {
                    Stage = previewOnly ? "プレビュー中" : "変換中",
                    CurrentFilePath = options.InputFilePath,
                    Current = rowIndex + 1,
                    IsIndeterminate = true
                });
            }
        }
    }

    private static void AddDiffLineIfChanged(IList<DiffLineEntry> diffLines, string filePath, int lineNumber, string originalText, string replacedText)
    {
        if (originalText == replacedText)
        {
            return;
        }

        diffLines.Add(new DiffLineEntry
        {
            FilePath = filePath,
            LineNumber = lineNumber,
            OriginalText = TextDisplayHelper.ToVisibleText(originalText),
            ReplacedText = TextDisplayHelper.ToVisibleText(replacedText)
        });
    }

    private static string EscapeCsv(string field)
    {
        return "\"" + field.Replace("\"", "\"\"") + "\"";
    }

    private static IReadOnlyList<ReplacementRule> ResolveColumnRules(
        int columnIndex,
        IReadOnlyList<ReplacementRule> rules,
        CsvColumnRule? columnRule,
        IDictionary<int, IReadOnlyList<ReplacementRule>> cache)
    {
        if (cache.TryGetValue(columnIndex, out var cached))
        {
            return cached;
        }

        IReadOnlyList<ReplacementRule> filteredRules;
        if (columnRule is null)
        {
            filteredRules = rules;
        }
        else if (columnRule.DisableRuleReplacement)
        {
            filteredRules = [];
        }
        else
        {
            var allowedCategories = columnRule.GetAllowedCategoryList();
            filteredRules = allowedCategories.Count == 0
                ? rules
                : rules.Where(rule => allowedCategories.Contains(rule.Category, StringComparer.OrdinalIgnoreCase)).ToList();
        }

        cache[columnIndex] = filteredRules;
        return filteredRules;
    }

    private static ProcessingOptions ResolveColumnOptions(
        int columnIndex,
        ProcessingOptions options,
        CsvColumnRule? columnRule,
        IDictionary<int, ProcessingOptions> cache)
    {
        if (cache.TryGetValue(columnIndex, out var cached))
        {
            return cached;
        }

        if (columnRule is null || string.IsNullOrWhiteSpace(columnRule.FallbackMode))
        {
            cache[columnIndex] = options;
            return options;
        }

        var effectiveOptions = new ProcessingOptions
        {
            InputFilePath = options.InputFilePath,
            OutputFilePath = options.OutputFilePath,
            InputEncodingName = options.InputEncodingName,
            OutputEncodingName = options.OutputEncodingName,
            FallbackMode = columnRule.GetEffectiveFallbackMode(options.FallbackMode),
            ExcelSheetName = options.ExcelSheetName,
            CsvColumnRules = options.CsvColumnRules
        };
        cache[columnIndex] = effectiveOptions;
        return effectiveOptions;
    }
}
