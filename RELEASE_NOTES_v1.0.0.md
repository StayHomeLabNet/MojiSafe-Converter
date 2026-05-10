# Release Notes

## English

### v1.0.0

This release expands MojiSafe Converter from a GUI-based text conversion tool into a more complete conversion and validation workflow for operational use.

### Highlights

- Added automatic rule suggestions from unmappable characters.
- Added helper actions in the suggestion dialog:
  - hide rows without suggestions
  - select rows with suggestions
  - select all / clear all
- Added per-column CSV conversion rules:
  - disable conversion per column
  - restrict rule categories per column
  - override fallback handling per column
- Added a pre-conversion check mode for validation without saving files.
- Added regex-based replacement rules.
- Added rule regression tests with save-time revalidation.
- Expanded the rule simulator:
  - save test cases from simulator input
  - open saved test cases in the simulator
  - compare actual output with expected output
  - highlight character-level differences
  - update expected output after review
- Added direct Excel `.xlsx` input support with worksheet selection.
- Modernized the desktop UI with a unified light theme, flatter controls, refreshed tables, and improved dialog consistency.
- Expanded the CLI:
  - `batch` command for folder processing
  - `check` command for validation-only runs
  - `--sheet` for Excel worksheet selection
  - structured exit codes
  - `--report` output for Markdown / HTML / JSON summaries
  - `--json-report` support for automation
- Added conversion report export in Markdown, HTML, and JSON.
- Added a dictionary diff approval flow before saving:
  - review added / deleted / changed rules
  - filter by change type
  - show change counts
  - color-code summary counts and rows
  - display changed fields as tag-style items

### Notes

- Excel input is converted from the selected worksheet into CSV-style output while preserving the existing replacement workflow.
- Rule regression tests help protect large dictionaries from unintended side effects.
- The dictionary approval dialog is designed to support safer operational updates before saving rule changes.

---

## 日本語

### v1.0.0

このリリースでは、MojiSafe Converter を単なる GUI 変換ツールから、業務運用で使いやすい変換・検証ワークフローへ拡張しました。

### 主な更新内容

- 未対応文字から置換候補を自動生成する機能を追加。
- 候補生成ダイアログに補助操作を追加。
  - 候補なし行の非表示
  - 候補あり行の一括選択
  - すべて選択 / すべて解除
- CSV 列単位ルールを追加。
  - 列ごとの変換無効化
  - 列ごとのカテゴリ制限
  - 列ごとの fallback 上書き
- 保存を行わない変換前診断モードを追加。
- 正規表現ベースの置換ルールに対応。
- ルール回帰テスト機能と、保存前の再検証を追加。
- ルールシミュレーターを強化。
  - シミュレーターからテストケース保存
  - 保存済みテストケースをシミュレーターで再確認
  - 期待結果との差分比較
  - 文字単位の差分強調表示
  - 確認後の期待値更新
- Excel `.xlsx` の直接入力とシート選択に対応。
- 共通ライトテーマ、フラットな操作部品、表の見た目整理、ダイアログ間の統一感向上を含む UI のモダン化を実施。
- CLI を拡張。
  - フォルダ一括処理用 `batch`
  - 診断専用 `check`
  - Excel シート指定 `--sheet`
  - 詳細な終了コード
  - Markdown / HTML / JSON レポート出力 `--report`
  - 自動化向け `--json-report`
- 変換結果の Markdown / HTML / JSON レポート出力を追加。
- 辞書保存前の差分承認フローを追加。
  - 追加 / 削除 / 変更の確認
  - 種別ごとのフィルタ
  - 件数表示
  - 件数ラベルと行の色分け
  - 変更項目のタグ風表示

### 補足

- Excel 入力は、選択したシートを CSV 相当として扱い、既存の置換フローにそのまま乗せて変換します。
- ルール回帰テストにより、辞書が大きくなっても変更の影響を確認しやすくなります。
- 辞書差分承認ダイアログにより、運用中のルール更新をより安全に行えます。
