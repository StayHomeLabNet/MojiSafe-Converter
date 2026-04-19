using System.Text.Encodings.Web;
using System.Text.Json;

namespace MojiSafe_Converter.Services;

public sealed class LocalizationService
{
    private readonly string _directory = Path.Combine(AppContext.BaseDirectory, "Data", "Localization");
    private Dictionary<string, string> _strings = [];

    public string CurrentLanguage { get; private set; } = "ja";

    public IReadOnlyList<(string Code, string DisplayName)> SupportedLanguages { get; } =
    [
        ("ja", "日本語"),
        ("en", "English")
    ];

    public static LocalizationService LoadFromSettings()
    {
        var service = new LocalizationService();
        service.Load(new AppSettingsRepository().Load().Language);
        return service;
    }

    public void Load(string language)
    {
        CurrentLanguage = SupportedLanguages.Any(x => x.Code == language) ? language : "ja";
        EnsureDefaultFiles();
        var path = Path.Combine(_directory, $"Strings.{CurrentLanguage}.json");
        if (!File.Exists(path))
        {
            path = Path.Combine(_directory, "Strings.ja.json");
        }

        try
        {
            var json = File.ReadAllText(path);
            _strings = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [];
        }
        catch
        {
            _strings = DefaultJapanese();
        }
    }

    public string Text(string key)
    {
        return _strings.TryGetValue(key, out var value) ? value : key;
    }

    public string Format(string key, params object[] args)
    {
        return string.Format(Text(key), args);
    }

    private void EnsureDefaultFiles()
    {
        Directory.CreateDirectory(_directory);
        WriteDefaultIfMissing("Strings.ja.json", DefaultJapanese());
        WriteDefaultIfMissing("Strings.en.json", DefaultEnglish());
    }

    private void WriteDefaultIfMissing(string fileName, Dictionary<string, string> values)
    {
        var path = Path.Combine(_directory, fileName);
        if (File.Exists(path) && !ContainsMojibake(path))
        {
            MergeMissingKeys(path, values);
            return;
        }

        var json = JsonSerializer.Serialize(values, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        File.WriteAllText(path, json);
    }

    private static void MergeMissingKeys(string path, Dictionary<string, string> defaultValues)
    {
        try
        {
            var current = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path)) ?? [];
            var changed = false;
            foreach (var (key, value) in defaultValues)
            {
                if (current.ContainsKey(key))
                {
                    continue;
                }

                current[key] = value;
                changed = true;
            }

            if (!changed)
            {
                return;
            }

            var json = JsonSerializer.Serialize(current, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            File.WriteAllText(path, json);
        }
        catch
        {
            var json = JsonSerializer.Serialize(defaultValues, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            File.WriteAllText(path, json);
        }
    }

    private static bool ContainsMojibake(string path)
    {
        try
        {
            var text = File.ReadAllText(path);
            return text.Contains('繧')
                || text.Contains('縺')
                || text.Contains('蜈')
                || text.Contains('譁')
                || text.Contains('螳')
                || text.Contains('霎');
        }
        catch
        {
            return true;
        }
    }

    private static Dictionary<string, string> DefaultJapanese()
    {
        return new Dictionary<string, string>
        {
            ["App.Title"] = "MojiSafe Converter",
            ["Common.Add"] = "追加",
            ["Common.Edit"] = "編集",
            ["Common.Delete"] = "削除",
            ["Common.Save"] = "保存",
            ["Common.Select"] = "選択",
            ["Common.Cancel"] = "キャンセル",
            ["Common.Close"] = "閉じる",
            ["Common.Clear"] = "クリア",
            ["Common.Run"] = "実行",
            ["Common.Ok"] = "OK",
            ["Common.ExportCsv"] = "CSV出力",
            ["Common.InputError"] = "入力エラー",
            ["Common.Warning"] = "警告",
            ["Main.InputFile"] = "入力ファイル",
            ["Main.OutputFile"] = "出力ファイル",
            ["Main.InputEncoding"] = "入力文字コード",
            ["Main.OutputEncoding"] = "出力文字コード",
            ["Main.Fallback"] = "未対応文字処理",
            ["Main.Profile"] = "プロファイル",
            ["Main.Language"] = "言語",
            ["Main.DetectEncoding"] = "自動判定",
            ["Main.ChangeOutputName"] = "名前変更",
            ["Main.Preview"] = "プレビュー",
            ["Main.Run"] = "実行",
            ["Main.BatchRun"] = "フォルダ一括処理",
            ["Main.SaveProfile"] = "プロファイル保存",
            ["Main.CloneProfile"] = "プロファイル複製",
            ["Main.ReloadRules"] = "辞書再読込",
            ["Main.EditRules"] = "辞書一覧編集",
            ["Main.ExportSettings"] = "設定エクスポート",
            ["Main.ImportSettings"] = "設定インポート",
            ["Main.BackupHistory"] = "バックアップ履歴",
            ["Main.OpenProfileLocation"] = "プロファイルの場所を開く",
            ["Main.ConfirmBeforeRun"] = "実行前に確認する",
            ["Main.AddRuleFromSummary"] = "選択文字から辞書追加",
            ["Main.BatchAddRuleFromSummary"] = "選択文字を一括辞書追加",
            ["Main.Waiting"] = "待機中",
            ["Main.RuleStatus.Empty"] = "辞書: 0 件",
            ["Main.RuleStatus.Format"] = "プロファイル: {0} / プリセット: {1} / ユーザー辞書: {2} 件 / 有効ルール: {3} 件",
            ["Main.RuleStatus.EncodingFormat"] = "プロファイル: {0} / 文字コード: {1} -> {2} / ユーザー辞書: {3} 件 / 有効ルール: {4} 件",
            ["Main.Tab.Logs"] = "変換ログ",
            ["Main.Tab.Summary"] = "未対応文字一覧",
            ["Main.Tab.Diff"] = "差分ビュー",
            ["Main.Tab.BatchSummary"] = "一括処理結果",
            ["Main.Diff.Original"] = "元テキスト",
            ["Main.Diff.Replaced"] = "変換後テキスト",
            ["Main.LogFilter.All"] = "(すべて)",
            ["Main.LogFilter.Original"] = "Original",
            ["Main.LogFilter.Status"] = "Status",
            ["Main.LogFilter.RuleType"] = "RuleType",
            ["Main.LogFilter.RuleCategory"] = "RuleCategory",
            ["Main.LogFilter.StatusText"] = "表示: {0} / 全体: {1}",
            ["Main.Progress.BatchCount"] = "{0}: {1} 件中 {2} 件目{3}",
            ["Main.Profile.Title"] = "プロファイル",
            ["Main.Profile.CloneTitle"] = "プロファイル複製",
            ["Main.Profile.Saved"] = "現在のプロファイル設定を保存しました。",
            ["Main.Profile.ClonePrompt"] = "新しいプロファイル名を入力してください。",
            ["Main.Profile.Duplicate"] = "同じ名前のプロファイルが既にあります。",
            ["Main.Profile.Cloned"] = "プロファイルを複製しました。",
            ["Main.Dialog.InputTitle"] = "入力ファイルを選択",
            ["Main.Dialog.OutputTitle"] = "出力ファイルを選択",
            ["Main.Dialog.TxtCsvFilter"] = "TXT / CSV (*.txt;*.csv)|*.txt;*.csv|All files (*.*)|*.*",
            ["Main.Input.DropTxtCsvOnly"] = "TXT / CSV ファイルだけドロップできます。",
            ["Main.Folder.InputDescription"] = "TXT / CSV を含む入力フォルダを選択してください。",
            ["Main.Folder.OutputDescription"] = "変換後ファイルを保存する出力フォルダを選択してください。",
            ["Main.Batch.DuplicateOutput"] = "命名ルールの結果、同じ出力ファイル名になる入力が {0} 件あります。\r\n{1}",
            ["Main.Batch.OutputNamingTitle"] = "一括処理の出力名",
            ["Main.Batch.Starting"] = "一括処理を開始しています...",
            ["Main.Batch.ErrorList"] = " / エラー一覧: {0}",
            ["Main.Batch.Completed"] = "一括処理完了: 成功 {0} 件 / 失敗 {1} 件 / 置換 {2} 件 / 未対応 {3} 件 / 出力先: {4}{5}",
            ["Main.Batch.Canceled"] = "一括処理をキャンセルしました。",
            ["Main.Batch.ErrorTitle"] = "一括処理エラー",
            ["Main.Processing.PreviewStarting"] = "プレビューを開始しています...",
            ["Main.Processing.RunStarting"] = "変換を開始しています...",
            ["Main.Processing.PreviewDone"] = "プレビュー完了: ログ {0} 件 / 未対応 {1} 種類 / ファイル保存なし",
            ["Main.Processing.RunDone"] = "完了: ログ {0} 件 / 未対応 {1} 種類 / ログ出力: {2}",
            ["Main.Processing.PreviewCanceled"] = "プレビューをキャンセルしました。",
            ["Main.Processing.RunCanceled"] = "変換をキャンセルしました。",
            ["Main.Processing.ErrorTitle"] = "変換エラー",
            ["Main.Processing.CancelRequested"] = "キャンセル要求を送信しました。現在の行またはファイルの処理後に停止します。",
            ["Confirmation.Process"] = "処理",
            ["Confirmation.BatchProcess"] = "フォルダ一括処理",
            ["Confirmation.Input"] = "入力",
            ["Confirmation.Output"] = "出力",
            ["Confirmation.OutputNamingRule"] = "出力名ルール",
            ["Confirmation.OutputNamePreset"] = "出力名プリセット",
            ["Confirmation.NotUsed"] = "(未使用)",
            ["Confirmation.InputFileCount"] = "入力ファイル数",
            ["Confirmation.Count"] = "{0} 件",
            ["Confirmation.InputEncoding"] = "入力文字コード",
            ["Confirmation.OutputEncoding"] = "出力文字コード",
            ["Confirmation.Profile"] = "プロファイル",
            ["Confirmation.NotSelected"] = "(未選択)",
            ["Confirmation.UserRules"] = "ユーザー辞書",
            ["Confirmation.ActiveRules"] = "有効ルール",
            ["Confirmation.Overwrite"] = "上書き有無",
            ["Confirmation.YesCount"] = "あり ({0} 件)",
            ["Confirmation.None"] = "なし",
            ["RuleForm.AddTitle"] = "ルール追加",
            ["RuleForm.EditTitle"] = "ルール編集",
            ["RuleForm.Source"] = "元文字 / 元文字列",
            ["RuleForm.Target"] = "置換先",
            ["RuleForm.Category"] = "カテゴリ",
            ["RuleForm.Note"] = "メモ",
            ["RuleForm.Enabled"] = "有効",
            ["RuleForm.SourceRequired"] = "元文字 / 元文字列を入力してください。",
            ["RuleForm.CharacterLength"] = "Character ルールの元文字は1文字にしてください。",
            ["BatchAddRules.Title"] = "未対応文字の一括ルール追加",
            ["BatchAddRules.CategoryRequired"] = "カテゴリを入力してください。",
            ["BatchAddRules.NoTargets"] = "追加対象がありません。",
            ["BatchOutputNaming.Title"] = "一括処理の出力名",
            ["BatchOutputNaming.Pattern"] = "命名ルール",
            ["BatchOutputNaming.Preset"] = "プリセット",
            ["BatchOutputNaming.Help"] = "使用可能: {name} 元ファイル名, {ext} 拡張子, {preset} 出力名プリセット, {yyyyMMdd}, {yyyyMMdd_HHmmss}",
            ["BatchOutputNaming.PatternRequired"] = "命名ルールを入力してください。",
            ["BatchOutputNaming.InvalidChars"] = "命名ルールにファイル名として使えない文字が含まれています。",
            ["BackupHistory.Title"] = "バックアップ履歴",
            ["BackupHistory.Status"] = "履歴: {0} 件",
            ["BackupHistory.RestoreDictionary"] = "辞書復元",
            ["BackupHistory.RestoreSettings"] = "設定復元",
            ["BackupHistory.CompareDictionary"] = "辞書差分",
            ["BackupHistory.OpenLocation"] = "場所を開く",
            ["BackupHistory.SelectDictionary"] = "辞書バックアップを選択してください。",
            ["BackupHistory.SelectSettings"] = "設定インポート退避を選択してください。",
            ["BackupHistory.SelectTwoDictionary"] = "比較する辞書バックアップを2件選択してください。",
            ["BackupHistory.SelectHistory"] = "履歴を選択してください。",
            ["RuleHistoryDiff.Title"] = "辞書変更履歴",
            ["RuleHistoryDiff.Status"] = "比較元: {0} / 比較先: {1} / 差分: {2} 件",
            ["RuleHistoryDiff.EmptyStatus"] = "差分: 0 件",
            ["RuleSimulation.Title"] = "ルール適用シミュレーター",
            ["RuleSimulation.Input"] = "入力文字列",
            ["RuleSimulation.AfterString"] = "文字列置換後",
            ["RuleSimulation.AfterCharacter"] = "1文字置換後",
            ["RuleSimulation.AfterFallback"] = "フォールバック後",
            ["RuleSimulation.Logs"] = "ログ",
            ["RuleSimulation.Status"] = "ログ: {0} 件",
            ["RuleSimulation.ErrorTitle"] = "シミュレーションエラー",
            ["RunConfirmation.Title"] = "実行前の最終確認",
            ["RunConfirmation.Message"] = "以下の内容で変換を実行します。よろしいですか？",
            ["RunConfirmation.Item"] = "項目",
            ["RunConfirmation.Value"] = "内容",
            ["OutputName.Title"] = "出力名変更",
            ["OutputName.NameWithoutExtension"] = "出力ファイル名（拡張子なし）",
            ["OutputName.Preset"] = "プリセット",
            ["OutputName.UsePreset"] = "プリセット使用",
            ["OutputName.SavePreset"] = "プリセット保存",
            ["OutputName.DeletePreset"] = "プリセット削除",
            ["OutputName.SetDefault"] = "既定にする",
            ["OutputName.MoveUp"] = "上へ",
            ["OutputName.MoveDown"] = "下へ",
            ["OutputName.PresetSaved"] = "プリセットを保存しました。",
            ["OutputName.SelectPresetToDelete"] = "削除するプリセットを選択してください。",
            ["OutputName.DeletePresetConfirm"] = "プリセット「{0}」を削除しますか？",
            ["OutputName.PresetDeleted"] = "プリセットを削除しました。",
            ["OutputName.AlreadyDefault"] = "このプリセットは既に既定です。",
            ["OutputName.DefaultSet"] = "既定のプリセットに設定しました。",
            ["OutputName.SelectPreset"] = "プリセットを選択してください。",
            ["OutputName.NameRequired"] = "出力ファイル名を入力してください。",
            ["OutputName.InvalidName"] = "ファイル名に使えない文字が含まれています。",
            ["OutputName.PresetTitle"] = "出力名プリセット",
            ["RuleConflict.Title"] = "ルール衝突チェック",
            ["RuleConflict.None"] = "衝突候補は見つかりませんでした。",
            ["RuleConflict.Count"] = "衝突候補: {0} 件",
            ["RuleHistoryDiff.Column.Change"] = "変更",
            ["RuleHistoryDiff.Column.OldTarget"] = "変更前Target",
            ["RuleHistoryDiff.Column.NewTarget"] = "変更後Target",
            ["RuleHistoryDiff.Column.OldPriority"] = "旧Priority",
            ["RuleHistoryDiff.Column.NewPriority"] = "新Priority",
            ["RuleHistoryDiff.Column.OldEnabled"] = "旧Enabled",
            ["RuleHistoryDiff.Column.NewEnabled"] = "新Enabled",
            ["RuleEditor.Title"] = "辞書一覧編集",
            ["RuleEditor.Search"] = "検索",
            ["RuleEditor.FilterStatus"] = "表示: {0} / 全体: {1}",
            ["RuleEditor.All"] = "(すべて)",
            ["RuleEditor.EnableCategory"] = "カテゴリ有効化",
            ["RuleEditor.DisableCategory"] = "カテゴリ無効化",
            ["RuleEditor.ImportCsv"] = "CSVインポート",
            ["RuleEditor.ExportCsv"] = "CSVエクスポート",
            ["RuleEditor.CheckConflicts"] = "衝突チェック",
            ["RuleEditor.Simulator"] = "シミュレーター",
            ["RuleEditor.RestoreBackup"] = "バックアップ復元",
            ["RuleEditor.ConfirmTitle"] = "確認",
            ["RuleEditor.DeleteConfirm"] = "選択したルールを削除しますか？",
            ["RuleEditor.CsvImportTitle"] = "辞書CSVをインポート",
            ["RuleEditor.CsvExportTitle"] = "辞書CSVをエクスポート",
            ["RuleEditor.CsvImportWarning"] = "CSVインポート警告",
            ["RuleEditor.CsvImportDone"] = "CSVインポート完了: 追加 {0} 件 / 更新 {1} 件 / スキップ {2} 件",
            ["RuleEditor.CsvExportDone"] = "CSVエクスポートが完了しました。",
            ["RuleEditor.MoreErrors"] = "...ほか {0} 件",
            ["RuleEditor.SelectBackup"] = "復元する辞書バックアップを選択",
            ["RuleEditor.RestoreConfirm"] = "現在の一覧をバックアップ「{0}」の {1} 件で置き換えますか？\r\n保存を押すまで辞書ファイルには反映されません。",
            ["RuleEditor.RestoreLoaded"] = "バックアップを読み込みました。保存すると辞書に反映されます。",
            ["RuleEditor.RestoreError"] = "バックアップ復元エラー",
            ["RuleEditor.SelectCategory"] = "カテゴリを選択してから実行してください。",
            ["RuleEditor.NoCategoryRules"] = "対象カテゴリのルールがありません。",
            ["RuleEditor.EnableAction"] = "有効化",
            ["RuleEditor.DisableAction"] = "無効化",
            ["RuleEditor.CategoryConfirm"] = "カテゴリ「{0}」のルール {1} 件を{2}しますか？",
            ["RuleEditor.CategoryDone"] = "カテゴリ「{0}」のルール {1} 件を{2}しました。保存すると辞書に反映されます。",
            ["RuleEditor.CategoryChangeTitle"] = "カテゴリ一括変更",
            ["Message.EncodingDetect.Title"] = "文字コード自動判定",
            ["Message.EncodingDetect.ErrorTitle"] = "文字コード自動判定エラー",
            ["Message.EncodingDetect.Apply"] = "推定: {0} の可能性が高いです。\r\n信頼度: {1}%\r\n{2}\r\n\r\n入力文字コードに適用しますか？",
            ["Message.EncodingDetect.Applied"] = "入力文字コードを {0} に設定しました。",
            ["Message.EncodingDetect.SelectInput"] = "入力ファイルを選択してから自動判定してください。"
        };
    }

    private static Dictionary<string, string> DefaultEnglish()
    {
        return new Dictionary<string, string>
        {
            ["App.Title"] = "MojiSafe Converter",
            ["Common.Add"] = "Add",
            ["Common.Edit"] = "Edit",
            ["Common.Delete"] = "Delete",
            ["Common.Save"] = "Save",
            ["Common.Select"] = "Browse",
            ["Common.Cancel"] = "Cancel",
            ["Common.Close"] = "Close",
            ["Common.Clear"] = "Clear",
            ["Common.Run"] = "Run",
            ["Common.Ok"] = "OK",
            ["Common.ExportCsv"] = "Export CSV",
            ["Common.InputError"] = "Input error",
            ["Common.Warning"] = "Warning",
            ["Main.InputFile"] = "Input file",
            ["Main.OutputFile"] = "Output file",
            ["Main.InputEncoding"] = "Input encoding",
            ["Main.OutputEncoding"] = "Output encoding",
            ["Main.Fallback"] = "Unmappable handling",
            ["Main.Profile"] = "Profile",
            ["Main.Language"] = "Language",
            ["Main.DetectEncoding"] = "Detect",
            ["Main.ChangeOutputName"] = "Rename",
            ["Main.Preview"] = "Preview",
            ["Main.Run"] = "Run",
            ["Main.BatchRun"] = "Batch folder",
            ["Main.SaveProfile"] = "Save profile",
            ["Main.CloneProfile"] = "Clone profile",
            ["Main.ReloadRules"] = "Reload rules",
            ["Main.EditRules"] = "Edit rules",
            ["Main.ExportSettings"] = "Export settings",
            ["Main.ImportSettings"] = "Import settings",
            ["Main.BackupHistory"] = "Backup history",
            ["Main.OpenProfileLocation"] = "Open profile folder",
            ["Main.ConfirmBeforeRun"] = "Confirm before run",
            ["Main.AddRuleFromSummary"] = "Add rule from selected",
            ["Main.BatchAddRuleFromSummary"] = "Add selected as rules",
            ["Main.Waiting"] = "Waiting",
            ["Main.RuleStatus.Empty"] = "Rules: 0",
            ["Main.RuleStatus.Format"] = "Profile: {0} / Preset: {1} / User rules: {2} / Active rules: {3}",
            ["Main.RuleStatus.EncodingFormat"] = "Profile: {0} / Encoding: {1} -> {2} / User rules: {3} / Active rules: {4}",
            ["Main.Tab.Logs"] = "Replacement log",
            ["Main.Tab.Summary"] = "Unmappable characters",
            ["Main.Tab.Diff"] = "Diff view",
            ["Main.Tab.BatchSummary"] = "Batch result",
            ["Main.Diff.Original"] = "Original text",
            ["Main.Diff.Replaced"] = "Converted text",
            ["Main.LogFilter.All"] = "(All)",
            ["Main.LogFilter.Original"] = "Original",
            ["Main.LogFilter.Status"] = "Status",
            ["Main.LogFilter.RuleType"] = "RuleType",
            ["Main.LogFilter.RuleCategory"] = "RuleCategory",
            ["Main.LogFilter.StatusText"] = "Showing: {0} / Total: {1}",
            ["Main.Progress.BatchCount"] = "{0}: {2} of {1}{3}",
            ["Main.Profile.Title"] = "Profile",
            ["Main.Profile.CloneTitle"] = "Clone profile",
            ["Main.Profile.Saved"] = "Current profile settings were saved.",
            ["Main.Profile.ClonePrompt"] = "Enter a new profile name.",
            ["Main.Profile.Duplicate"] = "A profile with the same name already exists.",
            ["Main.Profile.Cloned"] = "Profile was cloned.",
            ["Main.Dialog.InputTitle"] = "Select input file",
            ["Main.Dialog.OutputTitle"] = "Select output file",
            ["Main.Dialog.TxtCsvFilter"] = "TXT / CSV (*.txt;*.csv)|*.txt;*.csv|All files (*.*)|*.*",
            ["Main.Input.DropTxtCsvOnly"] = "Only TXT / CSV files can be dropped.",
            ["Main.Folder.InputDescription"] = "Select an input folder containing TXT / CSV files.",
            ["Main.Folder.OutputDescription"] = "Select an output folder for converted files.",
            ["Main.Batch.DuplicateOutput"] = "The naming rule produces {0} duplicate output file name(s).\r\n{1}",
            ["Main.Batch.OutputNamingTitle"] = "Batch output name",
            ["Main.Batch.Starting"] = "Starting batch processing...",
            ["Main.Batch.ErrorList"] = " / Error list: {0}",
            ["Main.Batch.Completed"] = "Batch complete: success {0} / failed {1} / replacements {2} / unmappable {3} / output: {4}{5}",
            ["Main.Batch.Canceled"] = "Batch processing was canceled.",
            ["Main.Batch.ErrorTitle"] = "Batch processing error",
            ["Main.Processing.PreviewStarting"] = "Starting preview...",
            ["Main.Processing.RunStarting"] = "Starting conversion...",
            ["Main.Processing.PreviewDone"] = "Preview complete: logs {0} / unmappable {1} types / no files saved",
            ["Main.Processing.RunDone"] = "Complete: logs {0} / unmappable {1} types / log output: {2}",
            ["Main.Processing.PreviewCanceled"] = "Preview was canceled.",
            ["Main.Processing.RunCanceled"] = "Conversion was canceled.",
            ["Main.Processing.ErrorTitle"] = "Conversion error",
            ["Main.Processing.CancelRequested"] = "Cancel requested. Processing will stop after the current line or file.",
            ["Confirmation.Process"] = "Process",
            ["Confirmation.BatchProcess"] = "Batch folder processing",
            ["Confirmation.Input"] = "Input",
            ["Confirmation.Output"] = "Output",
            ["Confirmation.OutputNamingRule"] = "Output naming rule",
            ["Confirmation.OutputNamePreset"] = "Output name preset",
            ["Confirmation.NotUsed"] = "(Not used)",
            ["Confirmation.InputFileCount"] = "Input file count",
            ["Confirmation.Count"] = "{0}",
            ["Confirmation.InputEncoding"] = "Input encoding",
            ["Confirmation.OutputEncoding"] = "Output encoding",
            ["Confirmation.Profile"] = "Profile",
            ["Confirmation.NotSelected"] = "(Not selected)",
            ["Confirmation.UserRules"] = "User rules",
            ["Confirmation.ActiveRules"] = "Active rules",
            ["Confirmation.Overwrite"] = "Overwrite",
            ["Confirmation.YesCount"] = "Yes ({0})",
            ["Confirmation.None"] = "None",
            ["RuleForm.AddTitle"] = "Add rule",
            ["RuleForm.EditTitle"] = "Edit rule",
            ["RuleForm.Source"] = "Source character / string",
            ["RuleForm.Target"] = "Target",
            ["RuleForm.Category"] = "Category",
            ["RuleForm.Note"] = "Note",
            ["RuleForm.Enabled"] = "Enabled",
            ["RuleForm.SourceRequired"] = "Enter a source character or string.",
            ["RuleForm.CharacterLength"] = "Character rules must use exactly one source character.",
            ["BatchAddRules.Title"] = "Add unmappable characters as rules",
            ["BatchAddRules.CategoryRequired"] = "Enter a category.",
            ["BatchAddRules.NoTargets"] = "There are no targets to add.",
            ["BatchOutputNaming.Title"] = "Batch output name",
            ["BatchOutputNaming.Pattern"] = "Naming rule",
            ["BatchOutputNaming.Preset"] = "Preset",
            ["BatchOutputNaming.Help"] = "Available: {name} source name, {ext} extension, {preset} output name preset, {yyyyMMdd}, {yyyyMMdd_HHmmss}",
            ["BatchOutputNaming.PatternRequired"] = "Enter a naming rule.",
            ["BatchOutputNaming.InvalidChars"] = "The naming rule contains characters that cannot be used in file names.",
            ["BackupHistory.Title"] = "Backup history",
            ["BackupHistory.Status"] = "History: {0}",
            ["BackupHistory.RestoreDictionary"] = "Restore dictionary",
            ["BackupHistory.RestoreSettings"] = "Restore settings",
            ["BackupHistory.CompareDictionary"] = "Dictionary diff",
            ["BackupHistory.OpenLocation"] = "Open location",
            ["BackupHistory.SelectDictionary"] = "Select a dictionary backup.",
            ["BackupHistory.SelectSettings"] = "Select a settings import backup.",
            ["BackupHistory.SelectTwoDictionary"] = "Select two dictionary backups to compare.",
            ["BackupHistory.SelectHistory"] = "Select a history item.",
            ["RuleHistoryDiff.Title"] = "Dictionary change history",
            ["RuleHistoryDiff.Status"] = "Old: {0} / New: {1} / Differences: {2}",
            ["RuleHistoryDiff.EmptyStatus"] = "Differences: 0",
            ["RuleSimulation.Title"] = "Rule simulator",
            ["RuleSimulation.Input"] = "Input text",
            ["RuleSimulation.AfterString"] = "After string rules",
            ["RuleSimulation.AfterCharacter"] = "After character rules",
            ["RuleSimulation.AfterFallback"] = "After fallback",
            ["RuleSimulation.Logs"] = "Log",
            ["RuleSimulation.Status"] = "Logs: {0}",
            ["RuleSimulation.ErrorTitle"] = "Simulation error",
            ["RunConfirmation.Title"] = "Final confirmation",
            ["RunConfirmation.Message"] = "Run conversion with the following settings?",
            ["RunConfirmation.Item"] = "Item",
            ["RunConfirmation.Value"] = "Value",
            ["OutputName.Title"] = "Change output name",
            ["OutputName.NameWithoutExtension"] = "Output file name (without extension)",
            ["OutputName.Preset"] = "Preset",
            ["OutputName.UsePreset"] = "Use preset",
            ["OutputName.SavePreset"] = "Save preset",
            ["OutputName.DeletePreset"] = "Delete preset",
            ["OutputName.SetDefault"] = "Set default",
            ["OutputName.MoveUp"] = "Up",
            ["OutputName.MoveDown"] = "Down",
            ["OutputName.PresetSaved"] = "Preset saved.",
            ["OutputName.SelectPresetToDelete"] = "Select a preset to delete.",
            ["OutputName.DeletePresetConfirm"] = "Delete preset \"{0}\"?",
            ["OutputName.PresetDeleted"] = "Preset deleted.",
            ["OutputName.AlreadyDefault"] = "This preset is already the default.",
            ["OutputName.DefaultSet"] = "Default preset was set.",
            ["OutputName.SelectPreset"] = "Select a preset.",
            ["OutputName.NameRequired"] = "Enter an output file name.",
            ["OutputName.InvalidName"] = "The file name contains characters that cannot be used.",
            ["OutputName.PresetTitle"] = "Output name preset",
            ["RuleConflict.Title"] = "Rule conflict check",
            ["RuleConflict.None"] = "No conflict candidates were found.",
            ["RuleConflict.Count"] = "Conflict candidates: {0}",
            ["RuleHistoryDiff.Column.Change"] = "Change",
            ["RuleHistoryDiff.Column.OldTarget"] = "Old Target",
            ["RuleHistoryDiff.Column.NewTarget"] = "New Target",
            ["RuleHistoryDiff.Column.OldPriority"] = "Old Priority",
            ["RuleHistoryDiff.Column.NewPriority"] = "New Priority",
            ["RuleHistoryDiff.Column.OldEnabled"] = "Old Enabled",
            ["RuleHistoryDiff.Column.NewEnabled"] = "New Enabled",
            ["RuleEditor.Title"] = "Edit rules",
            ["RuleEditor.Search"] = "Search",
            ["RuleEditor.FilterStatus"] = "Showing: {0} / Total: {1}",
            ["RuleEditor.All"] = "(All)",
            ["RuleEditor.EnableCategory"] = "Enable category",
            ["RuleEditor.DisableCategory"] = "Disable category",
            ["RuleEditor.ImportCsv"] = "Import CSV",
            ["RuleEditor.ExportCsv"] = "Export CSV",
            ["RuleEditor.CheckConflicts"] = "Check conflicts",
            ["RuleEditor.Simulator"] = "Simulator",
            ["RuleEditor.RestoreBackup"] = "Restore backup",
            ["RuleEditor.ConfirmTitle"] = "Confirm",
            ["RuleEditor.DeleteConfirm"] = "Delete the selected rule?",
            ["RuleEditor.CsvImportTitle"] = "Import rule CSV",
            ["RuleEditor.CsvExportTitle"] = "Export rule CSV",
            ["RuleEditor.CsvImportWarning"] = "CSV import warning",
            ["RuleEditor.CsvImportDone"] = "CSV import complete: added {0} / updated {1} / skipped {2}",
            ["RuleEditor.CsvExportDone"] = "CSV export is complete.",
            ["RuleEditor.MoreErrors"] = "...and {0} more",
            ["RuleEditor.SelectBackup"] = "Select a dictionary backup to restore",
            ["RuleEditor.RestoreConfirm"] = "Replace the current list with {1} rules from backup \"{0}\"?\r\nThe dictionary file is not changed until you click Save.",
            ["RuleEditor.RestoreLoaded"] = "Backup loaded. Click Save to apply it to the dictionary.",
            ["RuleEditor.RestoreError"] = "Backup restore error",
            ["RuleEditor.SelectCategory"] = "Select a category before running this.",
            ["RuleEditor.NoCategoryRules"] = "There are no rules in the selected category.",
            ["RuleEditor.EnableAction"] = "enable",
            ["RuleEditor.DisableAction"] = "disable",
            ["RuleEditor.CategoryConfirm"] = "{2} {1} rule(s) in category \"{0}\"?",
            ["RuleEditor.CategoryDone"] = "{2}d {1} rule(s) in category \"{0}\". Click Save to apply changes to the dictionary.",
            ["RuleEditor.CategoryChangeTitle"] = "Bulk category change",
            ["Message.EncodingDetect.Title"] = "Input encoding detection",
            ["Message.EncodingDetect.ErrorTitle"] = "Input encoding detection error",
            ["Message.EncodingDetect.Apply"] = "Detected encoding is likely {0}.\r\nConfidence: {1}%\r\n{2}\r\n\r\nApply this input encoding?",
            ["Message.EncodingDetect.Applied"] = "Input encoding was set to {0}.",
            ["Message.EncodingDetect.SelectInput"] = "Select an input file before detecting the encoding."
        };
    }
}
