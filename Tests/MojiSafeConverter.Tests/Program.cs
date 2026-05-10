using System.IO.Compression;
using System.Text;
using System.Text.Json;
using CliProgram = MojiSafeConverter.Cli.Program;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var tests = new (string Name, Action Test)[]
{
    ("String rules use Priority then Source.Length", TestStringReplacementOrder),
    ("Regex rules run before string rules and can normalize patterns", TestRegexRuleReplacement),
    ("Rule simulator reports each replacement stage", TestRuleSimulationStages),
    ("CSV input/output keeps quoting and applies rules", TestCsvInputOutput),
    ("XLSX input reads the selected worksheet and writes CSV output", TestXlsxInputOutput),
    ("Fallback keeps unmappable characters traceable", TestFallbackForUnmappableCharacters),
    ("Surrogate pairs are replaced and logged as one scalar", TestSurrogatePairReplacementAndFallback),
    ("Strict encoding check detects unmappable text", TestEncodingChecker),
    ("Input encoding detector recognizes BOM and cp932", TestEncodingDetector),
    ("Localization service loads language dictionaries", TestLocalizationService),
    ("Rule CSV import/export preserves and merges rules", TestRuleCsvImportExport),
    ("Rule CSV import accepts regex rules", TestRuleCsvImportRegexRule),
    ("Rule repository preserves deleted default rules", TestRuleRepositoryPreservesDeletions),
    ("Settings package preview reads counts before import", TestSettingsPackagePreview),
    ("Settings package export/import restores files", TestSettingsPackageExportImport),
    ("Output name presets keep order while removing duplicates", TestOutputNamePresetOrder),
    ("Backup restore restores settings snapshot", TestBackupRestore),
    ("Rule history diff reports added deleted and detailed updates", TestRuleHistoryDiffApprovalDetails),
    ("Folder batch processing reports success and failure summaries", TestFolderBatchSummary),
    ("CSV column rules support disable category filter and fallback override", TestCsvColumnRules),
    ("Conversion check service classifies safe warning and unsafe results", TestConversionCheckService),
    ("Processing report service writes Markdown HTML and JSON reports", TestProcessingReportService),
    ("CLI batch writes JSON report and succeeds", TestCliBatchJsonReport),
    ("CLI convert writes Markdown report", TestCliConvertMarkdownReport),
    ("CLI batch returns no-input exit code for empty folder", TestCliBatchNoInputFiles),
    ("CLI check returns warning and unsafe exit codes", TestCliCheckExitCodes),
    ("CLI convert accepts --sheet for XLSX input", TestCliConvertXlsxSheet),
    ("Rule conflict service reports overlaps and interactions", TestRuleConflicts),
    ("Replacement suggestion service returns known mappings and NFKC suggestions", TestReplacementSuggestions),
    ("Rule test service returns pass and fail results", TestRuleTestService),
    ("Rule test repository saves cases per rule file", TestRuleTestRepository),
    ("Batch output naming supports tokens", TestBatchOutputNaming)
};

var failures = new List<string>();
foreach (var (name, test) in tests)
{
    try
    {
        test();
        Console.WriteLine($"PASS {name}");
    }
    catch (Exception ex)
    {
        failures.Add($"{name}: {ex.Message}");
        Console.WriteLine($"FAIL {name}");
        Console.WriteLine(ex);
    }
}

if (failures.Count > 0)
{
    Console.WriteLine();
    Console.WriteLine($"{failures.Count} test(s) failed.");
    foreach (var failure in failures)
    {
        Console.WriteLine($"- {failure}");
    }

    Environment.Exit(1);
}

Console.WriteLine();
Console.WriteLine($"All {tests.Length} tests passed.");

static void TestStringReplacementOrder()
{
    var logs = new List<ReplacementLogEntry>();
    var output = new TextReplacer().Replace(
        "ABCD AB",
        [StringRule("AB", "short", 20), StringRule("ABCD", "long", 20), StringRule("long", "priority-wins", 10)],
        Options(outputEncoding: "UTF-8"),
        EncodingCatalog.GetEncoding("UTF-8", strict: true),
        "memory.txt",
        1,
        0,
        logs);

    AssertEqual("long short", output, "same-priority string rules should prefer longer Source after lower priorities run first");
    AssertTrue(logs.Count >= 2, "string replacements should be logged");
}

static void TestRegexRuleReplacement()
{
    var logs = new List<ReplacementLogEntry>();
    var output = new TextReplacer().Replace(
        "03ー1234ー5678  A   B",
        [RegexRule(@"(\d{2,4})[ー−‐](\d{2,4})[ー−‐](\d{4})", "$1-$2-$3", 5), RegexRule(@"[ ]{2,}", " ", 10)],
        Options(outputEncoding: "UTF-8"),
        EncodingCatalog.GetEncoding("UTF-8", strict: true),
        "memory.txt",
        1,
        0,
        logs);

    AssertEqual("03-1234-5678 A B", output, "regex rules should normalize patterns before fallback");
    AssertTrue(logs.Any(l => l.RuleType == RuleTypes.Regex), "regex replacements should be logged");
}

static void TestRuleSimulationStages()
{
    var bullet = "\u2022";
    var euro = "\u20AC";
    var result = new TextReplacer().Simulate(
        $"Dispatched {bullet} {euro}",
        [StringRule("Dispatched", "Processing", 10), CharacterRule(bullet, "\u30fb")],
        Options(outputEncoding: "shift_jis"),
        EncodingCatalog.GetEncoding("shift_jis", strict: true));

    AssertEqual($"Processing {bullet} {euro}", result.AfterStringReplacement, "simulator should expose string replacement stage");
    AssertEqual($"Processing \u30fb {euro}", result.AfterCharacterReplacement, "simulator should expose character replacement stage before fallback");
    AssertEqual("Processing \u30fb [U+20AC]", result.AfterFallback, "simulator should expose fallback stage");
}

static void TestCsvInputOutput()
{
    using var temp = new TempDirectory();
    var input = Path.Combine(temp.Path, "input.csv");
    var output = Path.Combine(temp.Path, "output.csv");
    File.WriteAllText(input, "\"A,B\",\"髙橋\",\"plain\"", new UTF8Encoding(false));

    var result = new FileProcessor().Process(
        new ProcessingOptions
        {
            InputFilePath = input,
            OutputFilePath = output,
            InputEncodingName = "UTF-8",
            OutputEncodingName = "UTF-8",
            FallbackMode = "[U+XXXX]"
        },
        [StringRule("A,B", "Alpha", 10), CharacterRule("髙", "高")]);

    var text = File.ReadAllText(output, new UTF8Encoding(false)).Trim();
    AssertEqual("\"Alpha\",\"高橋\",\"plain\"", text, "CSV fields should be quoted and escaped on output");
    AssertTrue(result.Logs.Any(l => l.Original == "A,B"), "string replacement should be logged from CSV field");
    AssertTrue(result.Logs.Any(l => l.Original == "髙"), "character replacement should be logged from CSV field");
}

static void TestFallbackForUnmappableCharacters()
{
    var logs = new List<ReplacementLogEntry>();
    var output = new TextReplacer().Replace(
        "price €",
        [],
        Options(outputEncoding: "shift_jis"),
        EncodingCatalog.GetEncoding("shift_jis", strict: true),
        "memory.txt",
        1,
        0,
        logs);

    AssertEqual("price [U+20AC]", output, "unmappable characters should use code point fallback");
    AssertTrue(logs.Any(l => l.Status == "UnmappableFallback" && l.UnicodeCodePoint == "U+20AC"), "fallback should be logged with Unicode code point");
}

static void TestXlsxInputOutput()
{
    using var temp = new TempDirectory();
    var input = Path.Combine(temp.Path, "input.xlsx");
    var output = Path.Combine(temp.Path, "output.csv");
    CreateWorkbook(
        input,
        ("Summary", new[]
        {
            new[] { "skip" }
        }),
        ("Orders", new[]
        {
            new[] { "Name", "Note" },
            new[] { "髙橋", "A,B" }
        }));

    var result = new FileProcessor().Process(
        new ProcessingOptions
        {
            InputFilePath = input,
            OutputFilePath = output,
            OutputEncodingName = "UTF-8",
            FallbackMode = "[U+XXXX]",
            ExcelSheetName = "Orders"
        },
        [CharacterRule("髙", "高"), StringRule("A,B", "Alpha", 10)]);

    var text = File.ReadAllText(output, new UTF8Encoding(false)).Replace("\r\n", "\n").Trim();
    AssertEqual("\"Name\",\"Note\"\n\"高橋\",\"Alpha\"", text, "XLSX processing should read the selected sheet and emit CSV output");
    AssertTrue(result.Logs.Any(l => l.Original == "髙"), "XLSX processing should log replacements");
}

static void TestSurrogatePairReplacementAndFallback()
{
    var grinningFace = char.ConvertFromUtf32(0x1F600);
    var cjkExtensionB = char.ConvertFromUtf32(0x20000);
    var replacementLogs = new List<ReplacementLogEntry>();
    var replaced = new TextReplacer().Replace(
        $"A{grinningFace}B",
        [CharacterRule(grinningFace, ":)")],
        Options(outputEncoding: "UTF-8"),
        EncodingCatalog.GetEncoding("UTF-8", strict: true),
        "memory.txt",
        1,
        0,
        replacementLogs);

    AssertEqual("A:)B", replaced, "surrogate-pair character rule should replace the whole scalar");
    AssertTrue(replacementLogs.Count(l => l.Original == grinningFace && l.UnicodeCodePoint == "U+1F600") == 1, "emoji replacement should be logged once");

    var fallbackLogs = new List<ReplacementLogEntry>();
    var fallback = new TextReplacer().Replace(
        $"A{cjkExtensionB}B",
        [],
        Options(outputEncoding: "shift_jis"),
        EncodingCatalog.GetEncoding("shift_jis", strict: true),
        "memory.txt",
        1,
        0,
        fallbackLogs);

    AssertEqual("A[U+20000]B", fallback, "unmappable surrogate pair should use a scalar code point fallback");
    AssertTrue(fallbackLogs.Count(l => l.UnicodeCodePoint == "U+20000") == 1, "CJK extension character should be logged once");
}

static void TestEncodingChecker()
{
    var checker = new EncodingChecker();
    var strictShiftJis = checker.GetEncoding("shift_jis", strict: true);
    AssertTrue(checker.CanEncode("ABC", strictShiftJis), "ASCII should encode to shift_jis");
    AssertFalse(checker.CanEncode("€", strictShiftJis), "euro sign should not encode to shift_jis with exception fallback");
}

static void TestEncodingDetector()
{
    using var temp = new TempDirectory();
    var utf8Bom = Path.Combine(temp.Path, "utf8bom.txt");
    File.WriteAllText(utf8Bom, "hello", new UTF8Encoding(true));
    AssertEqual("UTF-8 BOM", new EncodingDetector().Detect(utf8Bom).DisplayName, "BOM should be detected");

    var cp932 = Path.Combine(temp.Path, "cp932.txt");
    File.WriteAllBytes(cp932, Encoding.GetEncoding(932).GetBytes("日本語"));
    AssertTrue(new EncodingDetector().Detect(cp932).Confidence >= 40, "cp932-like input should produce a useful guess");
}

static void TestLocalizationService()
{
    var service = new LocalizationService();
    service.Load("en");
    AssertEqual("MojiSafe Converter", service.Text("App.Title"), "English localization should load app title");
    service.Load("ja");
    AssertEqual("MojiSafe Converter", service.Text("App.Title"), "Japanese localization should load app title");
}

static void TestRuleCsvImportExport()
{
    using var temp = new TempDirectory();
    var path = Path.Combine(temp.Path, "rules.csv");
    var rules = new List<ReplacementRule> { CharacterRule("髙", "高") };
    var service = new RuleCsvService();
    service.Export(path, rules);

    var merged = new List<ReplacementRule>();
    var result = service.ImportAndMerge(path, merged);
    AssertEqual("1", result.AddedCount.ToString(), "CSV import should add exported rule");
    AssertEqual("髙", merged[0].Source, "CSV import should preserve Source");
}

static void TestRuleCsvImportRegexRule()
{
    using var temp = new TempDirectory();
    var path = Path.Combine(temp.Path, "regex_rules.csv");
    File.WriteAllText(
        path,
        string.Join(Environment.NewLine,
        [
            "Source,Target,Category,Note,Enabled,RuleType,MatchType,Priority",
            "\"[ ]{2,}\",\" \",\"space\",\"collapse\",true,\"Regex\",\"Contains\",10"
        ]),
        new UTF8Encoding(true));

    var merged = new List<ReplacementRule>();
    var result = new RuleCsvService().ImportAndMerge(path, merged);
    AssertEqual("1", result.AddedCount.ToString(), "CSV import should add regex rules");
    AssertEqual(RuleTypes.Regex, merged[0].RuleType, "CSV import should preserve regex rule type");
}

static void TestRuleRepositoryPreservesDeletions()
{
    var ruleFileName = $"replacement_rules_delete_test_{Guid.NewGuid():N}.json";
    var repo = new RuleRepository(ruleFileName);
    var rules = new List<ReplacementRule> { CharacterRule("髙", "高") };

    try
    {
        repo.Save(rules);
        var loaded = repo.Load();

        AssertEqual("1", loaded.Count.ToString(), "loading an existing dictionary should not re-add deleted default rules");
        AssertEqual("髙", loaded[0].Source, "the saved rule should remain");
    }
    finally
    {
        if (File.Exists(repo.FilePath))
        {
            File.Delete(repo.FilePath);
        }
    }
}

static void TestSettingsPackagePreview()
{
    using var temp = new TempDirectory();
    var zip = Path.Combine(temp.Path, "settings.zip");
    using (var archive = ZipFile.Open(zip, ZipArchiveMode.Create))
    {
        AddJson(archive, "profiles.json", JsonSerializer.Serialize(new[] { new ProcessingProfile { Name = "ClientA" } }));
        AddJson(archive, "output_name_presets.json", JsonSerializer.Serialize(new[] { "", "" }));
        AddJson(archive, "replacement_rules.json", JsonSerializer.Serialize(new[] { CharacterRule("髙", "高") }));
    }

    var preview = new SettingsPackageService().PreviewImport(zip);
    AssertTrue(preview.ProfileNames.Contains("ClientA"), "settings preview should list profile names");
    AssertEqual("2", preview.OutputNamePresetCount.ToString(), "settings preview should count output presets");
    AssertTrue(preview.RuleFileNames.Contains("replacement_rules.json"), "settings preview should list rule files");
}

static void TestSettingsPackageExportImport()
{
    var data = Path.Combine(AppContext.BaseDirectory, "Data");
    Directory.CreateDirectory(data);
    File.WriteAllText(Path.Combine(data, "profiles.json"), JsonSerializer.Serialize(new[] { new ProcessingProfile { Name = "Exported" } }));
    File.WriteAllText(Path.Combine(data, "output_name_presets.json"), JsonSerializer.Serialize(new[] { "" }));
    File.WriteAllText(Path.Combine(data, "replacement_rules.json"), JsonSerializer.Serialize(new[] { CharacterRule("髙", "高") }));

    using var temp = new TempDirectory();
    var zip = Path.Combine(temp.Path, "settings.zip");
    var service = new SettingsPackageService();
    service.Export(zip);
    File.WriteAllText(Path.Combine(data, "profiles.json"), "[]");
    var imported = service.Import(zip);

    AssertTrue(imported.ImportedFileNames.Contains("profiles.json"), "settings import should restore profiles");
    AssertTrue(File.ReadAllText(Path.Combine(data, "profiles.json")).Contains("Exported"), "settings import should overwrite current settings");
}

static void TestOutputNamePresetOrder()
{
    var repo = new OutputNamePresetRepository();
    repo.Save(["comments", "orders", "comments", " "]);
    var presets = repo.Load();
    AssertEqual("2", presets.Count.ToString(), "preset repository should remove duplicates and blanks");
    AssertEqual("comments", presets[0], "preset repository should preserve first occurrence order");
    AssertEqual("orders", presets[1], "preset repository should preserve second unique value");
}

static void TestBackupRestore()
{
    using var temp = new TempDirectory();
    var backupPath = Path.Combine(temp.Path, "replacement_rules_20260418_120000.json");
    File.WriteAllText(backupPath, JsonSerializer.Serialize(new[] { CharacterRule("髙", "高") }));
    var rules = new RuleBackupService().LoadBackup(backupPath);
    AssertEqual("髙", rules[0].Source, "backup service should load rules from backup JSON");
}

static void TestRuleHistoryDiff()
{
    var oldRules = new List<ReplacementRule> { CharacterRule("髙", "高"), CharacterRule("﨑", "崎"), CharacterRule("邊", "辺") };
    var newRules = new List<ReplacementRule> { CharacterRule("髙", "髙"), CharacterRule("﨑", "崎"), CharacterRule("濵", "浜") };
    var diff = new RuleHistoryDiffService().Compare(oldRules, newRules);
    AssertTrue(diff.Any(x => x.ChangeType == "追加" && x.Source == "濵"), "diff should report added rules");
    AssertTrue(diff.Any(x => x.ChangeType == "削除" && x.Source == "邊"), "diff should report deleted rules");
    AssertTrue(diff.Any(x => x.ChangeType == "Target変更" && x.Source == "髙"), "diff should report target changes");
}

static void TestFolderBatchSummary()
{
    using var temp = new TempDirectory();
    var input = Path.Combine(temp.Path, "in");
    var output = Path.Combine(temp.Path, "out");
    Directory.CreateDirectory(input);
    Directory.CreateDirectory(output);
    File.WriteAllText(Path.Combine(input, "ok.txt"), "髙橋", new UTF8Encoding(false));

    var processor = new FileProcessor();
    var success = processor.ProcessFolder(input, output, Options(), [CharacterRule("髙", "高")], new BatchOutputNamingOptions { Pattern = "{name}_converted{ext}" });
    AssertEqual("1", success.SuccessFileCount.ToString(), "batch summary should count successful files");
    AssertTrue(success.BatchSummary.Any(entry => entry.ReplacementCount == 1), "batch summary should include replacement counts");

    var failed = processor.ProcessFolder(input, input, Options(), [], new BatchOutputNamingOptions { Pattern = "{name}{ext}" });
    AssertEqual("0", failed.SuccessFileCount.ToString(), "batch summary should count no successes when input equals output");
    AssertEqual("1", failed.FailedFileCount.ToString(), "batch summary should count failed files");
}

static void TestCsvColumnRules()
{
    using var temp = new TempDirectory();
    var input = Path.Combine(temp.Path, "columns.csv");
    var output = Path.Combine(temp.Path, "columns_out.csv");
    File.WriteAllText(input, "\"A,B\",\"髙€\",\"髙€\"", new UTF8Encoding(false));

    var stringRule = StringRule("A,B", "Alpha", 10);
    stringRule.Category = "name";
    var characterRule = CharacterRule("髙", "高");
    characterRule.Category = "name";

    new FileProcessor().Process(
        new ProcessingOptions
        {
            InputFilePath = input,
            OutputFilePath = output,
            InputEncodingName = "UTF-8",
            OutputEncodingName = "shift_jis",
            FallbackMode = "[U+XXXX]",
            CsvColumnRules =
            [
                new CsvColumnRule { ColumnIndex = 0, DisableRuleReplacement = true },
                new CsvColumnRule { ColumnIndex = 1, AllowedCategories = "name", FallbackMode = "?" },
                new CsvColumnRule { ColumnIndex = 2, AllowedCategories = "symbol" }
            ]
        },
        [stringRule, characterRule]);

    var text = File.ReadAllText(output, Encoding.GetEncoding(932)).Trim();
    AssertEqual("\"A,B\",\"高?\",\"髙[U+20AC]\"", text, "column rules should disable replacements, filter categories, and override fallback per column");
}

static void TestCliBatchJsonReport()
{
    using var temp = new TempDirectory();
    var input = Path.Combine(temp.Path, "in");
    var output = Path.Combine(temp.Path, "out");
    var rulesPath = Path.Combine(temp.Path, "rules.json");
    var reportPath = Path.Combine(temp.Path, "report.json");
    Directory.CreateDirectory(input);
    File.WriteAllText(Path.Combine(input, "sample.csv"), "\"髙\"", new UTF8Encoding(false));
    File.WriteAllText(rulesPath, JsonSerializer.Serialize(new[] { CharacterRule("髙", "高") }));

    using var stdout = new StringWriter();
    using var stderr = new StringWriter();
    var exitCode = CliProgram.Run(
        ["batch", input, output, "--output-encoding", "UTF-8", "--rules", rulesPath, "--json-report", reportPath],
        stdout,
        stderr);

    AssertEqual("0", exitCode.ToString(), "CLI batch should succeed");
    AssertTrue(File.Exists(Path.Combine(output, "sample_converted.csv")), "CLI batch should write converted files");
    AssertTrue(File.Exists(reportPath), "CLI batch should write a JSON report");
    var report = File.ReadAllText(reportPath);
    AssertTrue(report.Contains("\"command\": \"batch\""), "JSON report should include the batch command");
    AssertTrue(report.Contains("\"success\": 1"), "JSON report should include success count");
}

static void TestCliConvertMarkdownReport()
{
    using var temp = new TempDirectory();
    var input = Path.Combine(temp.Path, "input.csv");
    var output = Path.Combine(temp.Path, "output.csv");
    var rulesPath = Path.Combine(temp.Path, "rules.json");
    var reportPath = Path.Combine(temp.Path, "report.md");
    File.WriteAllText(input, "\"髙橋\"", new UTF8Encoding(false));
    File.WriteAllText(rulesPath, JsonSerializer.Serialize(new[] { CharacterRule("髙", "高") }));

    using var stdout = new StringWriter();
    using var stderr = new StringWriter();
    var exitCode = CliProgram.Run(
        ["convert", input, output, "--output-encoding", "UTF-8", "--rules", rulesPath, "--report", reportPath],
        stdout,
        stderr);

    AssertEqual("0", exitCode.ToString(), "CLI convert should succeed with a Markdown report");
    AssertTrue(File.Exists(reportPath), "CLI convert should write a Markdown report");
    AssertTrue(File.ReadAllText(reportPath).Contains("# Conversion Report"), "Markdown report should contain the title");
}

static void TestCliBatchNoInputFiles()
{
    using var temp = new TempDirectory();
    var input = Path.Combine(temp.Path, "empty");
    var output = Path.Combine(temp.Path, "out");
    Directory.CreateDirectory(input);

    using var stdout = new StringWriter();
    using var stderr = new StringWriter();
    var exitCode = CliProgram.Run(["batch", input, output], stdout, stderr);

    AssertEqual("4", exitCode.ToString(), "CLI batch should return the no-input exit code for an empty folder");
    AssertTrue(stderr.ToString().Contains("No TXT or CSV files"), "CLI batch should explain why it exited");
}

static void TestConversionCheckService()
{
    var service = new ConversionCheckService();

    var safe = service.Create(new ProcessingResult());
    AssertEqual(CheckOutcome.Safe.ToString(), safe.Outcome.ToString(), "empty result should be safe");

    var warning = service.Create(new ProcessingResult
    {
        Logs = [new ReplacementLogEntry { Status = "ReplacedByRule" }],
        DiffLines = [new DiffLineEntry()]
    });
    AssertEqual(CheckOutcome.Warning.ToString(), warning.Outcome.ToString(), "rule replacements without unmappable text should be warning");

    var unsafeResult = service.Create(new ProcessingResult
    {
        Logs = [new ReplacementLogEntry { Status = "UnmappableFallback" }],
        Summary = [new UnmappableSummaryEntry { Count = 2 }]
    });
    AssertEqual(CheckOutcome.Unsafe.ToString(), unsafeResult.Outcome.ToString(), "unmappable text should be unsafe");
}

static void TestProcessingReportService()
{
    using var temp = new TempDirectory();
    var service = new ProcessingReportService();
    var report = service.CreateForConvert(
        new ProcessingOptions
        {
            InputFilePath = "input.csv",
            OutputFilePath = "output.csv",
            InputEncodingName = "UTF-8",
            OutputEncodingName = "shift_jis",
            FallbackMode = "[U+XXXX]"
        },
        new ProcessingResult
        {
            Logs =
            [
                new ReplacementLogEntry { Status = "ReplacedByRule" },
                new ReplacementLogEntry { Status = "UnmappableFallback" }
            ],
            Summary =
            [
                new UnmappableSummaryEntry { CharacterDisplay = "€", UnicodeCodePoint = "U+20AC", Count = 1, SuggestedReplacement = "EUR" }
            ],
            DiffLines = [new DiffLineEntry()]
        },
        preview: false);

    var markdownPath = Path.Combine(temp.Path, "report.md");
    var htmlPath = Path.Combine(temp.Path, "report.html");
    var jsonPath = Path.Combine(temp.Path, "report.json");
    service.Write(markdownPath, report);
    service.Write(htmlPath, report);
    service.Write(jsonPath, report);

    AssertTrue(File.ReadAllText(markdownPath).Contains("# Conversion Report"), "Markdown report should be created");
    AssertTrue(File.ReadAllText(htmlPath).Contains("<html"), "HTML report should be created");
    AssertTrue(File.ReadAllText(jsonPath).Contains("\"Mode\": \"convert\""), "JSON report should be created");
}

static void TestCliCheckExitCodes()
{
    using var temp = new TempDirectory();
    var warningInput = Path.Combine(temp.Path, "warning.csv");
    var unsafeInput = Path.Combine(temp.Path, "unsafe.csv");
    var rulesPath = Path.Combine(temp.Path, "rules.json");
    File.WriteAllText(warningInput, "\"髙\"", new UTF8Encoding(false));
    File.WriteAllText(unsafeInput, "\"€\"", new UTF8Encoding(false));
    File.WriteAllText(rulesPath, JsonSerializer.Serialize(new[] { CharacterRule("髙", "高") }));

    using var warningOut = new StringWriter();
    using var warningErr = new StringWriter();
    var warningCode = CliProgram.Run(
        ["check", warningInput, "--output-encoding", "shift_jis", "--rules", rulesPath],
        warningOut,
        warningErr);
    AssertEqual("5", warningCode.ToString(), "CLI check should return the warning exit code when replacements are needed");
    AssertTrue(warningOut.ToString().Contains("Outcome: Warning"), "CLI check should print the warning outcome");

    using var unsafeOut = new StringWriter();
    using var unsafeErr = new StringWriter();
    var unsafeCode = CliProgram.Run(
        ["check", unsafeInput, "--output-encoding", "shift_jis"],
        unsafeOut,
        unsafeErr);
    AssertEqual("6", unsafeCode.ToString(), "CLI check should return the unsafe exit code when unmappable characters remain");
    AssertTrue(unsafeOut.ToString().Contains("Outcome: Unsafe"), "CLI check should print the unsafe outcome");
}

static void TestCliConvertXlsxSheet()
{
    using var temp = new TempDirectory();
    var input = Path.Combine(temp.Path, "input.xlsx");
    var output = Path.Combine(temp.Path, "output.csv");
    var rulesPath = Path.Combine(temp.Path, "rules.json");
    CreateWorkbook(
        input,
        ("First", new[]
        {
            new[] { "skip" }
        }),
        ("Export", new[]
        {
            new[] { "髙橋" }
        }));
    File.WriteAllText(rulesPath, JsonSerializer.Serialize(new[] { CharacterRule("髙", "高") }));

    using var stdout = new StringWriter();
    using var stderr = new StringWriter();
    var exitCode = CliProgram.Run(
        ["convert", input, output, "--output-encoding", "UTF-8", "--rules", rulesPath, "--sheet", "Export"],
        stdout,
        stderr);

    AssertEqual("0", exitCode.ToString(), "CLI convert should support XLSX worksheet selection");
    AssertEqual("\"高橋\"", File.ReadAllText(output, new UTF8Encoding(false)).Trim(), "CLI convert should write the selected worksheet as CSV");
    AssertTrue(stdout.ToString().Contains("Worksheet: Export"), "CLI convert should report the selected worksheet");
}

static void TestRuleConflicts()
{
    var conflicts = new RuleConflictService().FindConflicts(
    [
        StringRule("ヶ所", "ケ所", 10),
        CharacterRule("ヶ", "ケ"),
        StringRule("ABCD", "X", 20),
        StringRule("AB", "Y", 20),
        CharacterRule("髙", "高"),
        CharacterRule("髙", "高")
    ]);

    AssertTrue(conflicts.Any(c => c.ConflictType == "文字列 + 1文字"), "string/character interaction should be reported");
    AssertTrue(conflicts.Any(c => c.ConflictType == "文字列同士"), "overlapping string rules should be reported");
    AssertTrue(conflicts.Any(c => c.ConflictType == "重複"), "duplicate rules should be reported");
}

static void TestBatchOutputNaming()
{
    var output = new BatchOutputPathService().CreateOutputPath(
        @"C:\out",
        @"C:\in\orders.csv",
        new BatchOutputNamingOptions { Pattern = "{preset}_{name}{ext}", PresetName = "comments" });

    AssertEqual(@"C:\out\comments_orders.csv", output, "batch output naming should replace preset, name, and extension tokens");
}

static void TestReplacementSuggestions()
{
    var service = new ReplacementSuggestionService();
    AssertEqual("高", service.Suggest("髙"), "known variant character should return mapped suggestion");
    AssertEqual("(株)", service.Suggest("㈱"), "known symbol should return mapped suggestion");
    AssertEqual("1", service.Suggest("①"), "NFKC-compatible character should return normalized suggestion");
    AssertEqual(string.Empty, service.Suggest("𠮷"), "unsupported character without safe rule should return empty suggestion");
}

static void TestRuleTestService()
{
    var rules = new List<ReplacementRule> { CharacterRule("髙", "高") };
    var service = new RuleTestService();
    var results = service.RunAll(
    [
        new RuleTestCase { Name = "pass", Input = "髙橋", ExpectedOutput = "高橋", OutputEncodingName = "UTF-8", FallbackMode = "[U+XXXX]", Enabled = true },
        new RuleTestCase { Name = "fail", Input = "髙橋", ExpectedOutput = "髙橋", OutputEncodingName = "UTF-8", FallbackMode = "[U+XXXX]", Enabled = true }
    ], rules);

    AssertEqual("2", results.Count.ToString(), "rule test service should run enabled cases");
    AssertTrue(results.Any(r => r.Name == "pass" && r.Passed), "matching expected output should pass");
    AssertTrue(results.Any(r => r.Name == "fail" && !r.Passed), "different expected output should fail");
}

static void TestRuleTestRepository()
{
    var ruleFileName = $"replacement_rules_tests_{Guid.NewGuid():N}.json";
    var repository = new RuleTestRepository(ruleFileName);
    try
    {
        repository.Save([new RuleTestCase { Name = "phone", Input = "03ー1234ー5678", ExpectedOutput = "03-1234-5678" }]);
        var loaded = repository.Load();
        AssertEqual("1", loaded.Count.ToString(), "repository should persist test cases");
        AssertEqual("phone", loaded[0].Name, "repository should preserve names");
    }
    finally
    {
        if (File.Exists(repository.FilePath))
        {
            File.Delete(repository.FilePath);
        }
    }
}

static void TestRuleHistoryDiffApprovalDetails()
{
    var oldRules = new List<ReplacementRule>
    {
        CharacterRule("髙", "高"),
        CharacterRule("—", "-"),
        CharacterRule("邊", "辺")
    };
    var changedRule = CharacterRule("—", "―");
    changedRule.Priority = 5;
    changedRule.Category = "記号詳細";
    changedRule.Enabled = false;
    changedRule.Note = "normalized dash";
    var newRules = new List<ReplacementRule>
    {
        CharacterRule("髙", "高"),
        changedRule,
        CharacterRule("㈱", "(株)")
    };

    var diff = new RuleHistoryDiffService().Compare(oldRules, newRules);
    AssertTrue(diff.Any(x => x.ChangeType == "追加" && x.Source == "㈱"), "diff should report added rules");
    AssertTrue(diff.Any(x => x.ChangeType == "削除" && x.Source == "邊"), "diff should report deleted rules");

    var updated = diff.SingleOrDefault(x => x.ChangeType == "変更" && x.Source == "—");
    AssertTrue(updated is not null, "diff should report updated rules");
    AssertTrue(updated!.Details.Contains("Target", StringComparison.Ordinal), "diff should include target in details");
    AssertTrue(updated.Details.Contains("Priority", StringComparison.Ordinal), "diff should include priority in details");
    AssertTrue(updated.Details.Contains("Enabled", StringComparison.Ordinal), "diff should include enabled in details");
    AssertTrue(updated.Details.Contains("Category", StringComparison.Ordinal), "diff should include category in details");
    AssertTrue(updated.Details.Contains("Note", StringComparison.Ordinal), "diff should include note in details");
}

static ProcessingOptions Options(string outputEncoding = "UTF-8")
{
    return new ProcessingOptions
    {
        InputEncodingName = "UTF-8",
        OutputEncodingName = outputEncoding,
        FallbackMode = "[U+XXXX]"
    };
}

static ReplacementRule StringRule(string source, string target, int priority)
{
    return new ReplacementRule
    {
        Source = source,
        Target = target,
        Category = "test",
        Note = "",
        Enabled = true,
        RuleType = RuleTypes.String,
        MatchType = MatchTypes.Contains,
        Priority = priority
    };
}


static ReplacementRule CharacterRule(string source, string target)
{
    return new ReplacementRule
    {
        Source = source,
        Target = target,
        Category = "test",
        Note = "",
        Enabled = true,
        RuleType = RuleTypes.Character,
        MatchType = MatchTypes.Contains,
        Priority = 100
    };
}

static ReplacementRule RegexRule(string source, string target, int priority)
{
    return new ReplacementRule
    {
        Source = source,
        Target = target,
        Category = "regex",
        Note = "",
        Enabled = true,
        RuleType = RuleTypes.Regex,
        MatchType = MatchTypes.Contains,
        Priority = priority
    };
}

static void AddJson(ZipArchive archive, string name, string json)
{
    var entry = archive.CreateEntry(name);
    using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
    writer.Write(json);
}

static void CreateWorkbook(string path, params (string SheetName, string[][] Rows)[] sheets)
{
    using var archive = ZipFile.Open(path, ZipArchiveMode.Create);
    AddXml(archive, "[Content_Types].xml",
        """
        <?xml version="1.0" encoding="UTF-8"?>
        <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
          <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
          <Default Extension="xml" ContentType="application/xml"/>
          <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
          <Override PartName="/xl/sharedStrings.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml"/>
        """ + string.Concat(Enumerable.Range(1, sheets.Length).Select(index =>
            $"""  <Override PartName="/xl/worksheets/sheet{index}.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>""" + Environment.NewLine))
        + """
        </Types>
        """);

    AddXml(archive, "_rels/.rels",
        """
        <?xml version="1.0" encoding="UTF-8"?>
        <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
          <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
        </Relationships>
        """);

    AddXml(archive, "xl/workbook.xml",
        """
        <?xml version="1.0" encoding="UTF-8"?>
        <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
          <sheets>
        """ + string.Concat(Enumerable.Range(1, sheets.Length).Select(index =>
            $"""    <sheet name="{EscapeXml(sheets[index - 1].SheetName)}" sheetId="{index}" r:id="rId{index}"/>""" + Environment.NewLine))
        + """
          </sheets>
        </workbook>
        """);

    AddXml(archive, "xl/_rels/workbook.xml.rels",
        """
        <?xml version="1.0" encoding="UTF-8"?>
        <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
        """ + string.Concat(Enumerable.Range(1, sheets.Length).Select(index =>
            $"""  <Relationship Id="rId{index}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet{index}.xml"/>""" + Environment.NewLine))
        + """
        </Relationships>
        """);

    var sharedStrings = new List<string>();
    foreach (var (sheetName, rows) in sheets)
    {
        _ = sheetName;
        foreach (var row in rows)
        {
            foreach (var value in row)
            {
                if (!sharedStrings.Contains(value, StringComparer.Ordinal))
                {
                    sharedStrings.Add(value);
                }
            }
        }
    }

    AddXml(archive, "xl/sharedStrings.xml",
        """
        <?xml version="1.0" encoding="UTF-8"?>
        <sst xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
        """ + string.Concat(sharedStrings.Select(value =>
            $"""  <si><t>{EscapeXml(value)}</t></si>""" + Environment.NewLine))
        + """
        </sst>
        """);

    for (var sheetIndex = 0; sheetIndex < sheets.Length; sheetIndex++)
    {
        var (_, rows) = sheets[sheetIndex];
        AddXml(archive, $"xl/worksheets/sheet{sheetIndex + 1}.xml",
            """
            <?xml version="1.0" encoding="UTF-8"?>
            <worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
              <sheetData>
            """ + string.Concat(rows.Select((row, rowIndex) =>
                $"""    <row r="{rowIndex + 1}">{string.Concat(row.Select((value, columnIndex) => $"""<c r="{ColumnReference(columnIndex)}{rowIndex + 1}" t="s"><v>{sharedStrings.IndexOf(value)}</v></c>"""))}</row>""" + Environment.NewLine))
            + """
              </sheetData>
            </worksheet>
            """);
    }
}

static void AddXml(ZipArchive archive, string name, string xml)
{
    var entry = archive.CreateEntry(name);
    using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
    writer.Write(xml.Replace("\r\n", "\n").Replace("\n", Environment.NewLine));
}

static string EscapeXml(string value)
{
    return value
        .Replace("&", "&amp;", StringComparison.Ordinal)
        .Replace("<", "&lt;", StringComparison.Ordinal)
        .Replace(">", "&gt;", StringComparison.Ordinal)
        .Replace("\"", "&quot;", StringComparison.Ordinal);
}

static string ColumnReference(int columnIndex)
{
    var current = columnIndex + 1;
    var chars = new Stack<char>();
    while (current > 0)
    {
        current--;
        chars.Push((char)('A' + (current % 26)));
        current /= 26;
    }

    return new string(chars.ToArray());
}

static void AssertTrue(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertFalse(bool condition, string message)
{
    AssertTrue(!condition, message);
}

static void AssertEqual(string expected, string actual, string message)
{
    if (!string.Equals(expected, actual, StringComparison.Ordinal))
    {
        throw new InvalidOperationException($"{message}. Expected '{expected}', actual '{actual}'.");
    }
}

sealed class TempDirectory : IDisposable
{
    public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MojiSafeConverterTests", Guid.NewGuid().ToString("N"));

    public TempDirectory()
    {
        Directory.CreateDirectory(Path);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
        catch
        {
        }
    }
}
