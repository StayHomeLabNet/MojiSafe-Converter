# MojiSafe Converter User Manual

Version: `v1.0.1`

## 1. Overview

MojiSafe Converter is a Windows application for converting TXT and CSV files to another character encoding while safely handling characters that cannot be represented in the selected output encoding.

It is especially useful when converting UTF-8 files to legacy Japanese encodings such as `shift_jis` or `cp932`. Instead of silently dropping unsupported characters, the app applies replacement rules, records fallback handling, and lets you review the result before saving.

Common use cases:

- Convert UTF-8 CSV files to `shift_jis` or `cp932`
- Check variant characters in personal names and place names
- Replace unsupported symbols, invisible characters, and private-use-like characters
- Preview conversion results before writing files
- Keep replacement logs for review and audit

The original input file is never overwritten. Converted content is written to the selected output file.

## 2. Main Window

![Main window](images/main-en-empty-current.png)

The main window is used to select files, encodings, profiles, and conversion options.

| Area | Description |
| --- | --- |
| Input file | Select the source TXT, CSV, or XLSX file. Drag and drop is also supported. |
| Output file | Select where the converted file will be saved. |
| Input encoding | Select the encoding of the source text file. Use `Detect` if unsure. This is not used for Excel input. |
| Output encoding | Select the encoding for the saved file, such as `shift_jis`, `cp932`, or `UTF-8`. |
| Unmappable handling | Select how characters that cannot be represented in the output encoding are handled. |
| Sheet | Select the worksheet when the input file is `.xlsx`. |
| Profile | Save or switch reusable conversion settings. |
| Preview | Run conversion without saving the output file. |
| Run | Convert and save the output file. |
| Tabs | Review replacement logs, unmappable characters, diffs, and batch results. |
| Check updates | Check GitHub Releases for a newer version, download it, and restart the app automatically. |

## 3. Language Switching

The app supports both English and Japanese labels.

To change the UI language:

1. Open the `Language` dropdown.
2. Select `English` or `日本語`.
3. The UI labels update immediately.

The selected language is saved in the app settings.

Japanese UI reference:

![Japanese main window](images/main-ja-reference.png)

## 4. Basic Conversion Workflow

1. Click `Browse` next to `Input file`.
2. Select a `.txt`, `.csv`, or `.xlsx` file.
3. Confirm the `Output file` path. Use `Rename` or `Browse` if needed.
4. If the input file is `.xlsx`, click `Sheet` and select the worksheet to convert.
5. Select the `Input encoding`.
6. Select the `Output encoding`.
7. Select `Unmappable handling`.
8. Click `Preview`.
9. Review the `Replacement log`, `Unmappable chars`, and `Diff view` tabs.
10. Click `Run` when the preview result looks correct.

Recommended workflow:

1. Preview first.
2. Check the diff and logs.
3. Run only after confirming the conversion result.

## 5. Input Encoding Detection

Use `Detect` when you are not sure about the input file encoding for a text or CSV file.

Detection is an estimate, not a guarantee. Always confirm the detected encoding before running conversion, especially for legacy Japanese CSV files or short files with limited text. Excel input does not use text encoding detection.

Supported encodings include:

- UTF-8
- UTF-8 BOM
- UTF-16 LE / BE
- UTF-32 LE / BE
- cp932
- shift_jis
- EUC-JP
- ISO-2022-JP
- windows-1252
- ISO-8859-1
- GB18030
- Big5
- EUC-KR

## 6. Unmappable Handling

When a character cannot be represented in the output encoding, MojiSafe Converter handles it according to the selected mode.

| Mode | Behavior |
| --- | --- |
| `[U+XXXX]` | Replaces the character with its Unicode code point, such as `[U+20AC]`. |
| `?` | Replaces the character with `?`. |
| `〓` | Replaces the character with `〓`. |
| `Drop` | Removes the character. |

For traceability, `[U+XXXX]` is usually the safest option.

## 7. Preview And Diff View

![Preview and diff view](images/preview-diff-en.png)

`Preview` runs conversion without saving the output file.

After preview, review these tabs:

| Tab | Purpose |
| --- | --- |
| Replacement log | Shows each replacement or fallback event. |
| Unmappable chars | Summarizes characters that could not be represented directly. |
| Diff view | Compares original text and converted text side by side. |
| Batch result | Shows folder batch processing results. |

In `Diff view`:

- The left side shows `Original text`.
- The right side shows `Converted text`.
- Use this view to confirm names, symbols, and CSV values were converted as expected.

The status line shows summary information such as log count, unmappable character count, and whether files were saved.

## 8. Replacement Rules

Replacement rules define how specific strings or characters are converted before fallback handling is applied.

Rule fields:

| Field | Description |
| --- | --- |
| Enabled | Whether the rule is active. |
| RuleType | `String` or `Character`. |
| MatchType | Usually `Contains`. |
| Priority | Lower numbers are applied earlier. |
| Source | Text or character to search for. |
| Target | Replacement text. |
| Category | Category label for filtering and management. |
| Note | Optional note or explanation. |

Processing order:

1. `String` replacement rules
2. `Character` replacement rules
3. Fallback for remaining unmappable characters

`String` rules are applied by:

1. Priority ascending
2. Source length descending

## 9. Edit Rules Window

![Edit rules window](images/rule-editor-en.png)

Open this window with `Edit rules`.

Available actions:

| Button | Description |
| --- | --- |
| Add | Add a new replacement rule. |
| Edit | Edit the selected rule. |
| Delete | Delete the selected rule. |
| Import CSV | Import rules from a CSV file. |
| Export CSV | Export rules to a CSV file. |
| Check conflicts | Find duplicate or overlapping rules. |
| Simulator | Test rule behavior with sample text. |
| Rule tests | Manage regression test cases for dictionary changes. |
| Restore backup | Restore a backed-up dictionary. |
| Save | Save rule changes. |
| Close | Close the editor. |

Use `Search` and `Category` to narrow the displayed rules. The top-right counter shows how many rules are displayed out of the total.

`Enable category` and `Disable category` can toggle all rules in the selected category.

## 10. Rule Regression Tests

The rule editor includes a built-in regression test workflow for dictionary maintenance.

Use it like this:

1. Open `Edit rules`.
2. Click `Rule tests`.
3. Add test cases with sample input and expected output.
4. Click `Run all` to validate all enabled test cases against the current active rule set.
5. Use `Show failed results only` to focus on failing cases.
6. Open a failed result with `Inspect failure`, `Simulator`, or by double-clicking the failed row.
7. Review the expected output, the current output, and the detailed diff in the simulator.
8. If the current output is correct, click `Update expected` and confirm the change.

The simulator can also save the current output as a new test case. Mismatched characters are highlighted directly in the expected and actual text views to make failures easier to inspect.

When rules are saved, the app can re-run the stored test cases and warn you before continuing if failures are detected.

## 11. Profiles

Profiles store reusable conversion settings.

A profile can store:

- Input encoding
- Output encoding
- Unmappable handling mode
- Rule file name
- Output name preset

Useful buttons:

| Button | Description |
| --- | --- |
| Save profile | Save the current settings to the selected profile. |
| Clone profile | Create a copy of the current profile. |
| Open profile folder | Open the runtime `Data` folder. |

## 12. Folder Batch Processing

Use `Batch folder` to convert multiple TXT / CSV files directly under a selected input folder.

Converted files are saved to the selected output folder. Original input files are not overwritten.

Output file names can use tokens:

```text
{name}
{ext}
{preset}
{yyyyMMdd}
{yyyyMMdd_HHmmss}
```

Examples:

```text
{name}_converted{ext}
{preset}_{name}{ext}
{name}_{yyyyMMdd}{ext}
```

## 13. Logs And CSV Export

After preview or conversion, review the result tabs.

You can export:

- Replacement log CSV
- Unmappable character summary CSV
- Batch error CSV

The replacement log records file path, line number, column index, original value, replacement value, Unicode code point, status, and rule information.

## 14. Export And Import Settings

Use `Export settings` and `Import settings` to move settings to another PC or preserve a known-good setup.

Export includes:

- Profiles
- Dictionary JSON files
- Output name presets
- App settings

Import shows a preview before applying changes. Current settings are backed up before import.

## 15. Backup History

Dictionary files are automatically backed up before saving.

`Backup history` can:

- Restore dictionary backups
- Restore settings-import backups
- Open backup locations
- Compare dictionary backups

## 16. Command Line Usage

MojiSafe Converter also includes a console project for single-file conversion. It can also convert one worksheet from an `.xlsx` file to CSV.

During development:

```powershell
dotnet run --project "Cli\MojiSafeConverter.Cli\MojiSafeConverter.Cli.csproj" -- convert "input.csv" "output.csv" --input-encoding utf-8 --output-encoding shift_jis
```

After publishing the CLI project:

```powershell
MojiSafeConverter.Cli.exe convert "input.csv" "output.csv" --input-encoding utf-8 --output-encoding shift_jis
```

Excel example:

```powershell
MojiSafeConverter.Cli.exe convert "input.xlsx" "output.csv" --output-encoding shift_jis --sheet "Export"
```

CLI options:

```text
--input-encoding <name>
--output-encoding <name>
--fallback <[U+XXXX]|?|〓|Drop>
--rules <path-or-name>
--profile <name>
--sheet <name>
--preview
```

Help:

```powershell
MojiSafeConverter.Cli.exe HELP
MojiSafeConverter.Cli.exe --help
MojiSafeConverter.Cli.exe help convert
MojiSafeConverter.Cli.exe convert --help
```

Use `--sheet` when the input file is `.xlsx`. The current CLI supports single-file conversion. Folder batch processing is available from the GUI.

## 17. Troubleshooting

### Text Looks Garbled

- Confirm the input encoding.
- Try `Detect`.
- Check how Excel or another tool opened the original CSV.

### No Replacements Occur

- Confirm that rules are enabled.
- Check the selected profile.
- Check the selected output encoding.
- Open `Edit rules` and verify `Source` and `Target`.

### The Output File Already Exists

If `Confirm before run` is enabled, the app asks before overwriting the output file.

The original input file is not overwritten.

### Imported Settings Are Not What You Expected

Use `Backup history` to restore settings saved before import.
