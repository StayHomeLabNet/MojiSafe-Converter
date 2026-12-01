using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafeConverter.Cli;

public static class Program
{
    private const int Success = 0;
    private const int ProcessingError = 1;
    private const int ArgumentError = 2;
    private const int PartialFailure = 3;
    private const int NoInputFiles = 4;
    private const int CheckWarning = 5;
    private const int CheckUnsafe = 6;

    private static int Main(string[] args)
    {
        return Run(args, Console.Out, Console.Error);
    }

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        try
        {
            if (args.Length == 0)
            {
                PrintHelp(output);
                return ArgumentError;
            }

            if (string.Equals(args[0], "help", StringComparison.OrdinalIgnoreCase))
            {
                return RunHelp(args[1..], output, error);
            }

            if (IsHelp(args[0]))
            {
                PrintHelp(output);
                return Success;
            }

            return args[0].ToLowerInvariant() switch
            {
                "convert" => RunConvert(args[1..], output),
                "check" => RunCheck(args[1..], output),
                "batch" => RunBatch(args[1..], output, error),
                _ => FailArguments($"Unknown command: {args[0]}", error)
            };
        }
        catch (ArgumentException ex)
        {
            return FailArguments(ex.Message, error);
        }
        catch (Exception ex)
        {
            error.WriteLine($"Error: {ex.Message}");
            return ProcessingError;
        }
    }

    private static int RunConvert(string[] args, TextWriter output)
    {
        if (args.Length == 0 || ContainsHelpOption(args))
        {
            PrintConvertHelp(output);
            return args.Length == 0 ? ArgumentError : Success;
        }

        var parsed = ParseConvertArguments(args);
        var profile = LoadProfile(parsed.ProfileName);
        var options = CreateOptions(
            profile,
            parsed.InputFilePath,
            parsed.OutputFilePath,
            parsed.InputEncodingName,
            parsed.OutputEncodingName,
            parsed.FallbackMode,
            parsed.ExcelSheetName);

        var rules = LoadActiveRules(parsed.RulePath ?? profile?.RuleFileName ?? "replacement_rules.json", options.OutputEncodingName);
        var result = parsed.Preview
            ? new FileProcessor().Preview(options, rules)
            : new FileProcessor().Process(options, rules);
        var report = new ProcessingReportService().CreateForConvert(options, result, parsed.Preview);

        PrintConvertResult(result, options, parsed.Preview, output);
        WriteReport(parsed.ReportPath, report);
        WriteJsonReport(parsed.JsonReportPath, CreateConvertReport(result, options, parsed.Preview));
        return Success;
    }

    private static int RunCheck(string[] args, TextWriter output)
    {
        if (args.Length == 0 || ContainsHelpOption(args))
        {
            PrintCheckHelp(output);
            return args.Length == 0 ? ArgumentError : Success;
        }

        var parsed = ParseCheckArguments(args);
        var profile = LoadProfile(parsed.ProfileName);
        var options = CreateOptions(
            profile,
            parsed.InputFilePath,
            outputFilePath: string.Empty,
            parsed.InputEncodingName,
            parsed.OutputEncodingName,
            parsed.FallbackMode,
            parsed.ExcelSheetName);

        var rules = LoadActiveRules(parsed.RulePath ?? profile?.RuleFileName ?? "replacement_rules.json", options.OutputEncodingName);
        var result = new FileProcessor().Preview(options, rules);
        var checkResult = new ConversionCheckService().Create(result);
        var report = new ProcessingReportService().CreateForCheck(options, result, checkResult);

        PrintCheckResult(checkResult, options, output);
        WriteReport(parsed.ReportPath, report);
        WriteJsonReport(parsed.JsonReportPath, CreateCheckReport(checkResult, result, options));

        return checkResult.Outcome switch
        {
            CheckOutcome.Safe => Success,
            CheckOutcome.Warning => CheckWarning,
            _ => CheckUnsafe
        };
    }

    private static int RunBatch(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Length == 0 || ContainsHelpOption(args))
        {
            PrintBatchHelp(output);
            return args.Length == 0 ? ArgumentError : Success;
        }

        var parsed = ParseBatchArguments(args);
        if (!Directory.Exists(parsed.InputFolderPath))
        {
            throw new ArgumentException($"Input folder not found: {parsed.InputFolderPath}");
        }

        var inputFiles = EnumerateTxtCsvFiles(parsed.InputFolderPath);
        if (inputFiles.Count == 0)
        {
            error.WriteLine("Error: No TXT or CSV files were found in the input folder.");
            return NoInputFiles;
        }

        var profile = LoadProfile(parsed.ProfileName);
        var options = CreateOptions(
            profile,
            inputFilePath: string.Empty,
            outputFilePath: string.Empty,
            parsed.InputEncodingName,
            parsed.OutputEncodingName,
            parsed.FallbackMode,
            parsed.ExcelSheetName);

        var rules = LoadActiveRules(parsed.RulePath ?? profile?.RuleFileName ?? "replacement_rules.json", options.OutputEncodingName);
        var namingOptions = new BatchOutputNamingOptions
        {
            Pattern = parsed.Pattern ?? "{name}_converted{ext}",
            PresetName = parsed.PresetName ?? string.Empty
        };

        var result = new FileProcessor().ProcessFolder(parsed.InputFolderPath, parsed.OutputFolderPath, options, rules, namingOptions);
        var report = new ProcessingReportService().CreateForBatch(parsed.InputFolderPath, parsed.OutputFolderPath, options, result, namingOptions);
        PrintBatchResult(result, parsed, options, namingOptions, output);
        WriteReport(parsed.ReportPath, report);
        WriteJsonReport(parsed.JsonReportPath, CreateBatchReport(result, parsed, options, namingOptions));

        return result.FailedFileCount switch
        {
            0 => Success,
            _ when result.SuccessFileCount > 0 => PartialFailure,
            _ => ProcessingError
        };
    }

    private static int RunHelp(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Length == 0)
        {
            PrintHelp(output);
            return Success;
        }

        return args[0].ToLowerInvariant() switch
        {
            "convert" => PrintConvertHelpAndReturn(output),
            "check" => PrintCheckHelpAndReturn(output),
            "batch" => PrintBatchHelpAndReturn(output),
            _ => FailArguments($"Unknown help topic: {args[0]}", error)
        };
    }

    private static ConvertArguments ParseConvertArguments(string[] args)
    {
        var positional = new List<string>();
        var parsed = new ConvertArguments();

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "--preview":
                    parsed.Preview = true;
                    break;
                case "--input-encoding":
                    parsed.InputEncodingName = ReadOptionValue(args, ref i, arg);
                    break;
                case "--output-encoding":
                    parsed.OutputEncodingName = ReadOptionValue(args, ref i, arg);
                    break;
                case "--fallback":
                    parsed.FallbackMode = ReadOptionValue(args, ref i, arg);
                    break;
                case "--rules":
                    parsed.RulePath = ReadOptionValue(args, ref i, arg);
                    break;
                case "--profile":
                    parsed.ProfileName = ReadOptionValue(args, ref i, arg);
                    break;
                case "--json-report":
                    parsed.JsonReportPath = ReadOptionValue(args, ref i, arg);
                    break;
                case "--report":
                    parsed.ReportPath = ReadOptionValue(args, ref i, arg);
                    break;
                case "--sheet":
                    parsed.ExcelSheetName = ReadOptionValue(args, ref i, arg);
                    break;
                default:
                    if (arg.StartsWith("--", StringComparison.Ordinal))
                    {
                        throw new ArgumentException($"Unknown option: {arg}");
                    }

                    positional.Add(arg);
                    break;
            }
        }

        if (positional.Count != 2)
        {
            throw new ArgumentException("convert requires an input file and an output file.");
        }

        parsed.InputFilePath = positional[0];
        parsed.OutputFilePath = positional[1];
        return parsed;
    }

    private static BatchArguments ParseBatchArguments(string[] args)
    {
        var positional = new List<string>();
        var parsed = new BatchArguments();

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "--input-encoding":
                    parsed.InputEncodingName = ReadOptionValue(args, ref i, arg);
                    break;
                case "--output-encoding":
                    parsed.OutputEncodingName = ReadOptionValue(args, ref i, arg);
                    break;
                case "--fallback":
                    parsed.FallbackMode = ReadOptionValue(args, ref i, arg);
                    break;
                case "--rules":
                    parsed.RulePath = ReadOptionValue(args, ref i, arg);
                    break;
                case "--profile":
                    parsed.ProfileName = ReadOptionValue(args, ref i, arg);
                    break;
                case "--pattern":
                    parsed.Pattern = ReadOptionValue(args, ref i, arg);
                    break;
                case "--preset":
                    parsed.PresetName = ReadOptionValue(args, ref i, arg);
                    break;
                case "--json-report":
                    parsed.JsonReportPath = ReadOptionValue(args, ref i, arg);
                    break;
                case "--report":
                    parsed.ReportPath = ReadOptionValue(args, ref i, arg);
                    break;
                case "--sheet":
                    parsed.ExcelSheetName = ReadOptionValue(args, ref i, arg);
                    break;
                default:
                    if (arg.StartsWith("--", StringComparison.Ordinal))
                    {
                        throw new ArgumentException($"Unknown option: {arg}");
                    }

                    positional.Add(arg);
                    break;
            }
        }

        if (positional.Count != 2)
        {
            throw new ArgumentException("batch requires an input folder and an output folder.");
        }

        parsed.InputFolderPath = positional[0];
        parsed.OutputFolderPath = positional[1];
        return parsed;
    }

    private static CheckArguments ParseCheckArguments(string[] args)
    {
        var positional = new List<string>();
        var parsed = new CheckArguments();

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "--input-encoding":
                    parsed.InputEncodingName = ReadOptionValue(args, ref i, arg);
                    break;
                case "--output-encoding":
                    parsed.OutputEncodingName = ReadOptionValue(args, ref i, arg);
                    break;
                case "--fallback":
                    parsed.FallbackMode = ReadOptionValue(args, ref i, arg);
                    break;
                case "--rules":
                    parsed.RulePath = ReadOptionValue(args, ref i, arg);
                    break;
                case "--profile":
                    parsed.ProfileName = ReadOptionValue(args, ref i, arg);
                    break;
                case "--json-report":
                    parsed.JsonReportPath = ReadOptionValue(args, ref i, arg);
                    break;
                case "--report":
                    parsed.ReportPath = ReadOptionValue(args, ref i, arg);
                    break;
                case "--sheet":
                    parsed.ExcelSheetName = ReadOptionValue(args, ref i, arg);
                    break;
                default:
                    if (arg.StartsWith("--", StringComparison.Ordinal))
                    {
                        throw new ArgumentException($"Unknown option: {arg}");
                    }

                    positional.Add(arg);
                    break;
            }
        }

        if (positional.Count != 1)
        {
            throw new ArgumentException("check requires an input file.");
        }

        parsed.InputFilePath = positional[0];
        return parsed;
    }

    private static string ReadOptionValue(string[] args, ref int index, string optionName)
    {
        if (index + 1 >= args.Length || args[index + 1].StartsWith("--", StringComparison.Ordinal))
        {
            throw new ArgumentException($"{optionName} requires a value.");
        }

        index++;
        return args[index];
    }

    private static ProcessingProfile? LoadProfile(string? profileName)
    {
        if (string.IsNullOrWhiteSpace(profileName))
        {
            return null;
        }

        var profiles = new ProfileRepository().Load();
        var profile = profiles.FirstOrDefault(x => string.Equals(x.Name, profileName, StringComparison.OrdinalIgnoreCase));
        if (profile is null)
        {
            throw new ArgumentException($"Profile not found: {profileName}");
        }

        return profile;
    }

    private static ProcessingOptions CreateOptions(
        ProcessingProfile? profile,
        string inputFilePath,
        string outputFilePath,
        string? inputEncodingName,
        string? outputEncodingName,
        string? fallbackMode,
        string? excelSheetName)
    {
        return new ProcessingOptions
        {
            InputFilePath = inputFilePath,
            OutputFilePath = outputFilePath,
            InputEncodingName = inputEncodingName ?? profile?.InputEncodingName ?? "UTF-8",
            OutputEncodingName = outputEncodingName ?? profile?.OutputEncodingName ?? "shift_jis",
            FallbackMode = fallbackMode ?? profile?.FallbackMode ?? "[U+XXXX]",
            ExcelSheetName = excelSheetName ?? profile?.ExcelSheetName ?? string.Empty,
            CsvColumnRules = CloneCsvColumnRules(profile?.CsvColumnRules)
        };
    }

    private static List<ReplacementRule> LoadActiveRules(string rulePath, string outputEncodingName)
    {
        var userRules = LoadRules(rulePath);
        return new RulePresetService().MergePresetAndUserRules(outputEncodingName, userRules);
    }

    private static List<ReplacementRule> LoadRules(string rulePath)
    {
        if (Path.IsPathRooted(rulePath) || rulePath.Contains(Path.DirectorySeparatorChar) || rulePath.Contains(Path.AltDirectorySeparatorChar))
        {
            if (!File.Exists(rulePath))
            {
                throw new FileNotFoundException("Rule file not found.", rulePath);
            }

            var json = File.ReadAllText(rulePath);
            return JsonSerializer.Deserialize<List<ReplacementRule>>(json, JsonOptions()) ?? [];
        }

        return new RuleRepository(rulePath).Load();
    }

    private static void PrintConvertResult(ProcessingResult result, ProcessingOptions options, bool preview, TextWriter output)
    {
        output.WriteLine(preview ? "Preview complete." : "Conversion complete.");
        output.WriteLine($"Input: {options.InputFilePath}");
        output.WriteLine($"Output: {(preview ? "(not written)" : options.OutputFilePath)}");
        output.WriteLine($"Input encoding: {options.InputEncodingName}");
        output.WriteLine($"Output encoding: {options.OutputEncodingName}");
        output.WriteLine($"Fallback: {options.FallbackMode}");
        if (!string.IsNullOrWhiteSpace(options.ExcelSheetName))
        {
            output.WriteLine($"Worksheet: {options.ExcelSheetName}");
        }
        output.WriteLine($"Replacements: {result.Logs.Count(x => x.Status == "ReplacedByRule")}");
        output.WriteLine($"Unmappable: {result.Summary.Sum(x => x.Count)}");
        output.WriteLine($"Changed lines: {result.DiffLines.Count}");

        if (!preview && !string.IsNullOrWhiteSpace(result.LogFilePath))
        {
            output.WriteLine($"Log: {result.LogFilePath}");
        }
    }

    private static void PrintBatchResult(
        ProcessingResult result,
        BatchArguments parsed,
        ProcessingOptions options,
        BatchOutputNamingOptions namingOptions,
        TextWriter output)
    {
        output.WriteLine("Batch complete.");
        output.WriteLine($"Input folder: {parsed.InputFolderPath}");
        output.WriteLine($"Output folder: {parsed.OutputFolderPath}");
        output.WriteLine($"Input encoding: {options.InputEncodingName}");
        output.WriteLine($"Output encoding: {options.OutputEncodingName}");
        output.WriteLine($"Fallback: {options.FallbackMode}");
        if (!string.IsNullOrWhiteSpace(options.ExcelSheetName))
        {
            output.WriteLine($"Worksheet: {options.ExcelSheetName}");
        }
        output.WriteLine($"Pattern: {namingOptions.Pattern}");
        output.WriteLine($"Preset: {(string.IsNullOrWhiteSpace(namingOptions.PresetName) ? "(none)" : namingOptions.PresetName)}");
        output.WriteLine($"Processed: {result.ProcessedFileCount}");
        output.WriteLine($"Success: {result.SuccessFileCount}");
        output.WriteLine($"Failed: {result.FailedFileCount}");
        output.WriteLine($"Replacements: {result.Logs.Count(x => x.Status == "ReplacedByRule")}");
        output.WriteLine($"Unmappable: {result.Summary.Sum(x => x.Count)}");

        if (!string.IsNullOrWhiteSpace(result.BatchErrorFilePath))
        {
            output.WriteLine($"Batch errors: {result.BatchErrorFilePath}");
        }
    }

    private static void PrintCheckResult(ConversionCheckResult checkResult, ProcessingOptions options, TextWriter output)
    {
        output.WriteLine("Check complete.");
        output.WriteLine($"Input: {options.InputFilePath}");
        output.WriteLine($"Input encoding: {options.InputEncodingName}");
        output.WriteLine($"Output encoding: {options.OutputEncodingName}");
        output.WriteLine($"Fallback: {options.FallbackMode}");
        if (!string.IsNullOrWhiteSpace(options.ExcelSheetName))
        {
            output.WriteLine($"Worksheet: {options.ExcelSheetName}");
        }
        output.WriteLine($"Outcome: {checkResult.Outcome}");
        output.WriteLine($"Replacements: {checkResult.ReplacementCount}");
        output.WriteLine($"Unmappable types: {checkResult.UnmappableTypeCount}");
        output.WriteLine($"Unmappable occurrences: {checkResult.UnmappableOccurrenceCount}");
        output.WriteLine($"Changed lines: {checkResult.ChangedLineCount}");
    }

    private static object CreateConvertReport(ProcessingResult result, ProcessingOptions options, bool preview)
    {
        return new
        {
            command = "convert",
            preview,
            input = options.InputFilePath,
            output = preview ? null : options.OutputFilePath,
            inputEncoding = options.InputEncodingName,
            outputEncoding = options.OutputEncodingName,
            fallback = options.FallbackMode,
            worksheet = string.IsNullOrWhiteSpace(options.ExcelSheetName) ? null : options.ExcelSheetName,
            replacements = result.Logs.Count(x => x.Status == "ReplacedByRule"),
            unmappable = result.Summary.Sum(x => x.Count),
            changedLines = result.DiffLines.Count,
            logFilePath = preview ? null : result.LogFilePath,
            summary = result.Summary
        };
    }

    private static object CreateBatchReport(
        ProcessingResult result,
        BatchArguments parsed,
        ProcessingOptions options,
        BatchOutputNamingOptions namingOptions)
    {
        return new
        {
            command = "batch",
            inputFolder = parsed.InputFolderPath,
            outputFolder = parsed.OutputFolderPath,
            inputEncoding = options.InputEncodingName,
            outputEncoding = options.OutputEncodingName,
            fallback = options.FallbackMode,
            worksheet = string.IsNullOrWhiteSpace(options.ExcelSheetName) ? null : options.ExcelSheetName,
            namingPattern = namingOptions.Pattern,
            presetName = namingOptions.PresetName,
            processed = result.ProcessedFileCount,
            success = result.SuccessFileCount,
            failed = result.FailedFileCount,
            replacements = result.Logs.Count(x => x.Status == "ReplacedByRule"),
            unmappable = result.Summary.Sum(x => x.Count),
            logFilePath = result.LogFilePath,
            batchErrorFilePath = result.BatchErrorFilePath,
            batchSummary = result.BatchSummary,
            summary = result.Summary
        };
    }

    private static object CreateCheckReport(ConversionCheckResult checkResult, ProcessingResult result, ProcessingOptions options)
    {
        return new
        {
            command = "check",
            input = options.InputFilePath,
            inputEncoding = options.InputEncodingName,
            outputEncoding = options.OutputEncodingName,
            fallback = options.FallbackMode,
            worksheet = string.IsNullOrWhiteSpace(options.ExcelSheetName) ? null : options.ExcelSheetName,
            outcome = checkResult.Outcome.ToString(),
            replacements = checkResult.ReplacementCount,
            unmappableTypes = checkResult.UnmappableTypeCount,
            unmappableOccurrences = checkResult.UnmappableOccurrenceCount,
            changedLines = checkResult.ChangedLineCount,
            summary = result.Summary
        };
    }

    private static void WriteJsonReport(string? reportPath, object report)
    {
        if (string.IsNullOrWhiteSpace(reportPath))
        {
            return;
        }

        var json = JsonSerializer.Serialize(report, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });

        var directory = Path.GetDirectoryName(Path.GetFullPath(reportPath));
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(reportPath, json, new UTF8Encoding(false));
    }

    private static void WriteReport(string? reportPath, ProcessingReportDocument report)
    {
        if (string.IsNullOrWhiteSpace(reportPath))
        {
            return;
        }

        new ProcessingReportService().Write(reportPath, report);
    }

    private static int FailArguments(string message, TextWriter error)
    {
        error.WriteLine($"Argument error: {message}");
        error.WriteLine("Run 'MojiSafeConverter.Cli help' for usage.");
        return ArgumentError;
    }

    private static readonly HashSet<string> ValueOptions = new(StringComparer.Ordinal)
    {
        "--input-encoding",
        "--output-encoding",
        "--fallback",
        "--rules",
        "--profile",
        "--json-report",
        "--report",
        "--sheet",
        "--pattern",
        "--preset"
    };

    private static bool ContainsHelpOption(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (arg == "--")
            {
                return false;
            }

            if (IsHelpOption(arg))
            {
                return true;
            }

            if (ValueOptions.Contains(arg) && i + 1 < args.Length && !IsHelpOption(args[i + 1]))
            {
                i++;
            }
        }

        return false;
    }

    private static bool IsHelpOption(string value)
    {
        return string.Equals(value, "--help", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "-h", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "/?", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsHelp(string value)
    {
        return string.Equals(value, "help", StringComparison.OrdinalIgnoreCase)
            || IsHelpOption(value);
    }

    private static void PrintHelp(TextWriter output)
    {
        output.WriteLine("MojiSafeConverter.Cli");
        output.WriteLine();
        output.WriteLine("Usage:");
        output.WriteLine("  MojiSafeConverter.Cli convert <input> <output> [options]");
        output.WriteLine("  MojiSafeConverter.Cli check <input> [options]");
        output.WriteLine("  MojiSafeConverter.Cli batch <input-folder> <output-folder> [options]");
        output.WriteLine();
        output.WriteLine("Commands:");
        output.WriteLine("  convert    Convert one TXT / CSV file, or one XLSX worksheet.");
        output.WriteLine("  check      Diagnose whether a file can be converted safely.");
        output.WriteLine("  batch      Convert TXT / CSV files in one folder.");
        output.WriteLine("  help       Show this help.");
        output.WriteLine();
        output.WriteLine("Exit codes:");
        output.WriteLine("  0  Success");
        output.WriteLine("  1  Processing error");
        output.WriteLine("  2  Argument error");
        output.WriteLine("  3  Partial failure in batch mode");
        output.WriteLine("  4  No TXT / CSV files found for batch mode");
        output.WriteLine("  5  Check completed with replacements");
        output.WriteLine("  6  Check found unmappable characters");
    }

    private static void PrintConvertHelp(TextWriter output)
    {
        output.WriteLine("Usage:");
        output.WriteLine("  MojiSafeConverter.Cli convert <input> <output> [options]");
        output.WriteLine();
        output.WriteLine("Options:");
        output.WriteLine("  --input-encoding <name>    Default: UTF-8, or the selected profile value.");
        output.WriteLine("  --output-encoding <name>   Default: shift_jis, or the selected profile value.");
        output.WriteLine("  --fallback <mode>          [U+XXXX], ?, 〓, or Drop. Default: [U+XXXX].");
        output.WriteLine("  --rules <path-or-name>     Rule JSON path, or a Data folder file name.");
        output.WriteLine("  --profile <name>           Load encodings, fallback, rules, and CSV column settings.");
        output.WriteLine("  --sheet <name>             Worksheet name when the input file is .xlsx.");
        output.WriteLine("  --preview                  Run without writing the output file or log.");
        output.WriteLine("  --report <path>            Write a Markdown, HTML, or JSON report.");
        output.WriteLine("  --json-report <path>       Write a JSON summary report.");
    }

    private static void PrintCheckHelp(TextWriter output)
    {
        output.WriteLine("Usage:");
        output.WriteLine("  MojiSafeConverter.Cli check <input> [options]");
        output.WriteLine();
        output.WriteLine("Options:");
        output.WriteLine("  --input-encoding <name>    Default: UTF-8, or the selected profile value.");
        output.WriteLine("  --output-encoding <name>   Default: shift_jis, or the selected profile value.");
        output.WriteLine("  --fallback <mode>          [U+XXXX], ?, 〓, or Drop. Default: [U+XXXX].");
        output.WriteLine("  --rules <path-or-name>     Rule JSON path, or a Data folder file name.");
        output.WriteLine("  --profile <name>           Load encodings, fallback, rules, and CSV column settings.");
        output.WriteLine("  --sheet <name>             Worksheet name when the input file is .xlsx.");
        output.WriteLine("  --report <path>            Write a Markdown, HTML, or JSON report.");
        output.WriteLine("  --json-report <path>       Write a JSON diagnosis report.");
    }

    private static void PrintBatchHelp(TextWriter output)
    {
        output.WriteLine("Usage:");
        output.WriteLine("  MojiSafeConverter.Cli batch <input-folder> <output-folder> [options]");
        output.WriteLine();
        output.WriteLine("Options:");
        output.WriteLine("  --input-encoding <name>    Default: UTF-8, or the selected profile value.");
        output.WriteLine("  --output-encoding <name>   Default: shift_jis, or the selected profile value.");
        output.WriteLine("  --fallback <mode>          [U+XXXX], ?, 〓, or Drop. Default: [U+XXXX].");
        output.WriteLine("  --rules <path-or-name>     Rule JSON path, or a Data folder file name.");
        output.WriteLine("  --profile <name>           Load encodings, fallback, rules, and CSV column settings.");
        output.WriteLine("  --sheet <name>             Worksheet name stored in the selected profile.");
        output.WriteLine("  --pattern <pattern>        Output naming rule. Default: {name}_converted{ext}");
        output.WriteLine("  --preset <name>            Output preset name used by the naming rule.");
        output.WriteLine("  --report <path>            Write a Markdown, HTML, or JSON report.");
        output.WriteLine("  --json-report <path>       Write a JSON summary report.");
    }

    private static int PrintConvertHelpAndReturn(TextWriter output)
    {
        PrintConvertHelp(output);
        return Success;
    }

    private static int PrintBatchHelpAndReturn(TextWriter output)
    {
        PrintBatchHelp(output);
        return Success;
    }

    private static int PrintCheckHelpAndReturn(TextWriter output)
    {
        PrintCheckHelp(output);
        return Success;
    }

    private static JsonSerializerOptions JsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    private static List<CsvColumnRule> CloneCsvColumnRules(IReadOnlyList<CsvColumnRule>? rules)
    {
        return rules?.Select(rule => new CsvColumnRule
        {
            ColumnIndex = rule.ColumnIndex,
            DisableRuleReplacement = rule.DisableRuleReplacement,
            AllowedCategories = rule.AllowedCategories,
            FallbackMode = rule.FallbackMode
        }).ToList() ?? [];
    }

    private static List<string> EnumerateTxtCsvFiles(string inputFolderPath)
    {
        return Directory
            .EnumerateFiles(inputFolderPath)
            .Where(path => Path.GetExtension(path).Equals(".txt", StringComparison.OrdinalIgnoreCase)
                           || Path.GetExtension(path).Equals(".csv", StringComparison.OrdinalIgnoreCase))
            .OrderBy(path => path)
            .ToList();
    }

    private sealed class ConvertArguments
    {
        public string InputFilePath { get; set; } = string.Empty;
        public string OutputFilePath { get; set; } = string.Empty;
        public string? InputEncodingName { get; set; }
        public string? OutputEncodingName { get; set; }
        public string? FallbackMode { get; set; }
        public string? RulePath { get; set; }
        public string? ProfileName { get; set; }
        public string? ReportPath { get; set; }
        public string? JsonReportPath { get; set; }
        public string? ExcelSheetName { get; set; }
        public bool Preview { get; set; }
    }

    private sealed class BatchArguments
    {
        public string InputFolderPath { get; set; } = string.Empty;
        public string OutputFolderPath { get; set; } = string.Empty;
        public string? InputEncodingName { get; set; }
        public string? OutputEncodingName { get; set; }
        public string? FallbackMode { get; set; }
        public string? RulePath { get; set; }
        public string? ProfileName { get; set; }
        public string? Pattern { get; set; }
        public string? PresetName { get; set; }
        public string? ReportPath { get; set; }
        public string? JsonReportPath { get; set; }
        public string? ExcelSheetName { get; set; }
    }

    private sealed class CheckArguments
    {
        public string InputFilePath { get; set; } = string.Empty;
        public string? InputEncodingName { get; set; }
        public string? OutputEncodingName { get; set; }
        public string? FallbackMode { get; set; }
        public string? RulePath { get; set; }
        public string? ProfileName { get; set; }
        public string? ReportPath { get; set; }
        public string? JsonReportPath { get; set; }
        public string? ExcelSheetName { get; set; }
    }
}
