# Release Notes

## English

### v1.0.1

This maintenance release focuses on security hardening, data integrity fixes, GUI/CLI consistency, and stability improvements for large files and restricted environments.

### Security Improvements

- **Settings ZIP import hardening**:
  - Enforced entry count (64), per-entry size (10 MB), and total extracted size (32 MB) limits.
  - Rejected subdirectory entries and duplicate filenames in settings packages.
  - Unified `PreviewImport` and `Import` validation, verified JSON structure before overwriting existing settings, and added directory boundary checks with atomic file replacement.
- **CSV formula injection protection**:
  - Neutralized formula-triggering prefixes (`=`, `+`, `-`, `@`, `\t`, `\r`) when exporting replacement logs, batch error reports, unmappable summaries, and rule `Category` / `Note` columns.
- **Excel (`.xlsx`) reader hardening**:
  - Enforced the Excel column limit (`XFD` / 16,384 columns) to prevent out-of-memory errors from malformed cell references.
  - Prohibited DTD processing, restricted XML part byte/character limits, and validated worksheet relationship paths.
- **Data directory fallback**:
  - Added writability, `Program Files`, and UNC share checks with automatic fallback to `%LocalAppData%\MojiSafeConverter\Data` (or `MOJISAFE_DATA_DIR`).

### Bug Fixes & Improvements

- **Cleaned up default dictionary**: Removed sample/test string rules, no-op identity rules, and Western-incompatible currency defaults from initial `DefaultRules()`.
- **CLI & GUI consistency**: Applied `RulePresetService.MergePresetAndUserRules` in CLI `convert`, `check`, and `batch` commands, and fixed CLI help-flag scanning so file or option values named `help` are not hijacked.
- **Surrogate-pair rule support**: Unified single-scalar (`Rune`) validation across `AddRuleForm`, `RuleCsvService`, and `RuleConflictService`.
- **Unmappable target & simulator consistency**: Unified `TextReplacer.Replace` and `Simulate` pipelines, prevented replacements whose `Target` cannot be encoded in the target encoding, and eliminated duplicate logging.
- **Localization & UI fixes**: Fixed a mojibake error dialog title in `MainForm` and refined `LocalizationService.ContainsMojibake` to avoid false positives on valid Kanji while backing up corrupted localization files before reset.
- **In-app self-update**: Added a `Check updates` button (`AppUpdateService`) to check GitHub Releases for newer versions, download the matching Windows binary (`.exe` / `.zip`), verify its signature/URL and PE header, replace the executable, and restart automatically.
- **Reliability & large-file handling**:
  - Added unique directory suffixes for same-second backups.
  - Wrote converted outputs to temporary files before atomic commit so canceled or failed runs do not leave partial files.
  - Sampled up to 256 KB asynchronously in `EncodingDetector` (handling multi-byte boundaries) and capped diff rendering in `MainForm` at 500 lines for UI responsiveness.

---

## 日本語

### v1.0.1

このメンテナンスリリースでは、セキュリティ強化、データ整合性の修正、GUI / CLI 間の挙動統一、および大容量ファイル・権限制限環境での安定性向上を行いました。

### セキュリティ強化

- **設定 ZIP インポートの強化**:
  - エントリ数上限（64 件）・1 ファイル展開上限（10 MB）・合計展開上限（32 MB）を導入しました。
  - サブディレクトリを含むエントリや重複ファイル名を拒否するようにしました。
  - `PreviewImport` と `Import` の検証処理を統一し、既存設定を上書きする前に JSON 構造を検証した上で、パス境界チェックと一時ファイル経由のアトミック置換を行うようにしました。
- **CSV 数式インジェクション対策**:
  - 置換ログ、一括エラー一覧、未対応文字一覧、および辞書 CSV の `Category` / `Note` 列について、`=`, `+`, `-`, `@`, `\t`, `\r` で始まる値を無害化して出力するようにしました。
- **Excel (`.xlsx`) 読込の制限強化**:
  - セル参照の列上限（`XFD` = 16,384 列）を検証し、不正な巨大列指定によるメモリ枯渇を防止しました。
  - DTD 処理の禁止、XML パートのバイト数・文字数上限、リレーションシップパスの境界検証を追加しました。
- **Data 保存先の自動フォールバック**:
  - `Program Files` 配下・UNC 共有・書き込み不可環境を検知した場合に、`%LocalAppData%\MojiSafeConverter\Data`（または `MOJISAFE_DATA_DIR`）へ自動フォールバックするようにしました。

### バグ修正・改善

- **デフォルト辞書の整理**: 初回生成される `DefaultRules()` からテスト用文字列ルール、恒等（無変換）ルール、および西欧文字コードと競合する既定ルールを削除しました。
- **CLI と GUI のルール適用統一**: CLI の `convert` / `check` / `batch` でも `RulePresetService.MergePresetAndUserRules` を適用し、`help` という名前のファイルやオプション値がヘルプ表示に誤認されないよう修正しました。
- **サロゲートペア 1 文字ルールの統一**: `AddRuleForm`・`RuleCsvService`・`RuleConflictService` の 1 文字判定を Unicode スカラー値（`Rune`）単位に統一しました。
- **置換先未対応時の挙動とシミュレーター整合性**: `TextReplacer.Replace` と `Simulate` の処理パイプラインを統一し、出力文字コードで表現できない置換先への変換や二重ログ出力を防止しました。
- **文字化け修正・ローカライズ誤判定の防止**: `MainForm` の文字化けしていたエラーダイアログタイトルを修正し、`LocalizationService.ContainsMojibake` が通常の漢字で誤作動しないよう改善（再生成時は `.bak_*` へ退避）しました。
- **アプリ内アップデート機能**: メイン画面に `更新確認` ボタン（`AppUpdateService`）を追加し、GitHub Releases から最新バージョンを確認して対応バイナリのダウンロード・検証・差し替え再起動をアプリ内で行えるようにしました。
- **安定性・大容量ファイル対応**:
  - 同秒内バックアップのディレクトリ名衝突を回避しました。
  - 変換結果を一時ファイルへ書き出してから確定する方式に変更し、キャンセルやエラー時に途中ファイルが残らないようにしました。
  - `EncodingDetector` を先頭 256 KB のサンプリング＋非同期実行に改善し、`MainForm` の差分ビュー描画上限（最大 500 行）を設定しました。
