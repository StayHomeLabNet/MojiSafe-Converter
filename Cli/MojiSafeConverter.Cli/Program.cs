using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafeConverter.Cli;

internal static class Program
{
    private const int Success = 0;
    private const int ProcessingError = 1;
    private const int ArgumentError = 2;

    private static int Main(string[] args)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        try
        {
            if (args.Length == 0)
            {
                PrintHelp();
                return ArgumentError;
            }

            if (string.Equals(args[0], "help", StringComparison.OrdinalIgnoreCase))
            {
                return RunHelp(args[1..]);
            }

            if (IsHelp(args[0]))
            {
                PrintHelp();
                return Success;
            }

            return args[0].ToLowerInvariant() switch
            {
                "convert" => RunConvert(args[1..]),
                _ => FailArguments($"Unknown command: {args[0]}")
            };
        }
        catch (ArgumentException ex)
        {
            return FailArguments(ex.Message);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return ProcessingError;
        }
    }

    private static int RunConvert(string[] args)
    {
        if (args.Length == 0 || args.Any(IsHelp))
        {
            PrintConvertHelp();
            return args.Length == 0 ? ArgumentError : Success;
        }

        var parsed = ParseConvertArguments(args);
        var profile = LoadProfile(parsed.ProfileName);

        var options = new ProcessingOptions
        {
            InputFilePath = parsed.InputFilePath,
            OutputFilePath = parsed.OutputFilePath,
            InputEncodingName = parsed.InputEncodingName ?? profile?.InputEncodingName ?? "UTF-8",
            OutputEncodingName = parsed.OutputEncodingName ?? profile?.OutputEncodingName ?? "shift_jis",
            FallbackMode = parsed.FallbackMode ?? profile?.FallbackMode ?? "[U+XXXX]"
        };

        var ruleFileName = parsed.RulePath ?? profile?.RuleFileName ?? "replacement_rules.json";
        var rules = LoadRules(ruleFileName);
        var result = parsed.Preview
            ? new FileProcessor().Preview(options, rules)
            : new FileProcessor().Process(options, rules);

        PrintResult(result, options, parsed.Preview);
        return Success;
    }

    private static int RunHelp(string[] args)
    {
        if (args.Length == 0)
        {
            PrintHelp();
            return Success;
        }

        return args[0].ToLowerInvariant() switch
        {
            "convert" => PrintConvertHelpAndReturn(),
            _ => FailArguments($"Unknown help topic: {args[0]}")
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

    private static void PrintResult(ProcessingResult result, ProcessingOptions options, bool preview)
    {
        Console.WriteLine(preview ? "Preview complete." : "Conversion complete.");
        Console.WriteLine($"Input: {options.InputFilePath}");
        Console.WriteLine($"Output: {(preview ? "(not written)" : options.OutputFilePath)}");
        Console.WriteLine($"Input encoding: {options.InputEncodingName}");
        Console.WriteLine($"Output encoding: {options.OutputEncodingName}");
        Console.WriteLine($"Fallback: {options.FallbackMode}");
        Console.WriteLine($"Replacements: {result.Logs.Count(x => x.Status == "ReplacedByRule")}");
        Console.WriteLine($"Unmappable: {result.Summary.Sum(x => x.Count)}");
        Console.WriteLine($"Changed lines: {result.DiffLines.Count}");

        if (!preview && !string.IsNullOrWhiteSpace(result.LogFilePath))
        {
            Console.WriteLine($"Log: {result.LogFilePath}");
        }
    }

    private static int FailArguments(string message)
    {
        Console.Error.WriteLine($"Argument error: {message}");
        Console.Error.WriteLine("Run 'MojiSafeConverter.Cli help' for usage.");
        return ArgumentError;
    }

    private static bool IsHelp(string value)
    {
        return string.Equals(value, "help", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "--help", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "-h", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "/?", StringComparison.OrdinalIgnoreCase);
    }

    private static void PrintHelp()
    {
        Console.WriteLine("MojiSafeConverter.Cli");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  MojiSafeConverter.Cli convert <input> <output> [options]");
        Console.WriteLine();
        Console.WriteLine("Commands:");
        Console.WriteLine("  convert    Convert one TXT or CSV file.");
        Console.WriteLine("  help       Show this help.");
    }

    private static void PrintConvertHelp()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  MojiSafeConverter.Cli convert <input> <output> [options]");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  --input-encoding <name>    Default: UTF-8, or the selected profile value.");
        Console.WriteLine("  --output-encoding <name>   Default: shift_jis, or the selected profile value.");
        Console.WriteLine("  --fallback <mode>          [U+XXXX], ?, 〓, or Drop. Default: [U+XXXX].");
        Console.WriteLine("  --rules <path-or-name>     Rule JSON path, or a Data folder file name.");
        Console.WriteLine("  --profile <name>           Load encodings, fallback, and rules from a profile.");
        Console.WriteLine("  --preview                  Run without writing the output file or log.");
    }

    private static int PrintConvertHelpAndReturn()
    {
        PrintConvertHelp();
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

    private sealed class ConvertArguments
    {
        public string InputFilePath { get; set; } = string.Empty;
        public string OutputFilePath { get; set; } = string.Empty;
        public string? InputEncodingName { get; set; }
        public string? OutputEncodingName { get; set; }
        public string? FallbackMode { get; set; }
        public string? RulePath { get; set; }
        public string? ProfileName { get; set; }
        public bool Preview { get; set; }
    }
}
