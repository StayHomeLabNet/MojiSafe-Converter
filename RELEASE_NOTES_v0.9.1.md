# Release Notes

## English

### v0.9.1 - Initial Public Release

MojiSafe Converter is now available as a Windows application for safely converting TXT and CSV files to legacy encodings while preserving traceability for unsupported characters.

### Highlights

- Added Windows GUI for TXT / CSV conversion.
- Added safe replacement handling for characters that cannot be represented in the selected output encoding.
- Added dictionary-based replacement rules for variant characters, symbols, invisible characters, and private-use-like characters.
- Added support for multiple input and output encodings, including UTF-8, cp932, shift_jis, EUC-JP, ISO-2022-JP, GB18030, Big5, and EUC-KR.
- Added preview mode to check replacements, unmappable characters, and diffs before saving.
- Added replacement logs and unmappable character summaries.
- Added CSV export for logs and summaries.
- Added rule editor with add, edit, delete, search, category filtering, and enable / disable controls.
- Added rule conflict checking.
- Added rule application simulator.
- Added automatic dictionary backups and backup restore.
- Added dictionary diff view for backup comparison.
- Added processing profiles.
- Added output name presets.
- Added folder batch processing for TXT / CSV files.
- Added progress display and cancellation.
- Added settings ZIP export / import.
- Added import preview before applying settings ZIP files.
- Added Japanese / English UI language switching.
- Added a separate command-line project for single-file conversion.
- Added CLI help commands, including `HELP`, `--help`, `help convert`, and `convert --help`.

### Command Line

A console entry point is available for batch files, Command Prompt, PowerShell, and Task Scheduler.

```powershell
MojiSafeConverter.Cli.exe convert "input.csv" "output.csv" --input-encoding utf-8 --output-encoding shift_jis
```

Available options:

```text
--input-encoding <name>
--output-encoding <name>
--fallback <[U+XXXX]|?|〓|Drop>
--rules <path-or-name>
--profile <name>
--preview
```

Help can be displayed with:

```powershell
MojiSafeConverter.Cli.exe HELP
MojiSafeConverter.Cli.exe --help
MojiSafeConverter.Cli.exe help convert
MojiSafeConverter.Cli.exe convert --help
```

### Notes

- The original input file is never overwritten.
- Runtime dictionaries, profiles, settings, logs, and backups are stored under the runtime `Data` folder.
- Real runtime data should not be committed to source control.
- The command-line interface currently supports single-file conversion. Folder batch processing remains available in the GUI.

---

## 日本語

### v0.9.1 - 初回公開リリース

MojiSafe Converter は、TXT / CSV ファイルをレガシー文字コードへ安全に変換する Windows アプリです。出力文字コードで表現できない文字を削除せず、置換ルールやフォールバックで処理し、ログとして追跡できます。

### 主な内容

- TXT / CSV 変換用の Windows GUI を追加。
- 出力文字コードで表現できない文字の安全な置換処理を追加。
- 異体字、記号、不可視文字、外字相当文字向けの辞書ルールを追加。
- UTF-8、cp932、shift_jis、EUC-JP、ISO-2022-JP、GB18030、Big5、EUC-KR など複数の入力 / 出力文字コードに対応。
- 保存前に置換結果、未対応文字、差分を確認できるプレビュー機能を追加。
- 置換ログと未対応文字一覧を追加。
- ログ / 未対応一覧の CSV エクスポートを追加。
- ルールの追加、編集、削除、検索、カテゴリ絞り込み、有効 / 無効切り替えに対応。
- ルール衝突チェックを追加。
- ルール適用シミュレーターを追加。
- 辞書保存時の自動バックアップと復元を追加。
- バックアップ同士の辞書差分表示を追加。
- プロファイル機能を追加。
- 出力名プリセットを追加。
- TXT / CSV のフォルダ一括処理を追加。
- 進捗表示とキャンセルに対応。
- 設定 ZIP のエクスポート / インポートを追加。
- 設定 ZIP インポート前の内容プレビューを追加。
- 日本語 / English の UI 表示切り替えを追加。
- 単一ファイル変換用のコマンドラインプロジェクトを追加。
- `HELP`、`--help`、`help convert`、`convert --help` による CLI ヘルプ表示を追加。

### コマンドライン

バッチファイル、コマンドプロンプト、PowerShell、タスクスケジューラから利用できるコンソール入口を追加しました。

```powershell
MojiSafeConverter.Cli.exe convert "input.csv" "output.csv" --input-encoding utf-8 --output-encoding shift_jis
```

利用できるオプション:

```text
--input-encoding <name>
--output-encoding <name>
--fallback <[U+XXXX]|?|〓|Drop>
--rules <path-or-name>
--profile <name>
--preview
```

ヘルプは以下で表示できます。

```powershell
MojiSafeConverter.Cli.exe HELP
MojiSafeConverter.Cli.exe --help
MojiSafeConverter.Cli.exe help convert
MojiSafeConverter.Cli.exe convert --help
```

### 注意事項

- 元の入力ファイルは上書きしません。
- 実行時の辞書、プロファイル、設定、ログ、バックアップは実行時 `Data` フォルダに保存されます。
- 実データをソース管理へコミットしないでください。
- 現在のコマンドライン機能は単一ファイル変換に対応しています。フォルダ一括処理は GUI から利用できます。
