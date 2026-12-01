# ✅ MojiSafe Converter

## 文字化け・欠落を防ぐ、TXT / CSV 文字コード変換ツール

**UTF-8 から Shift_JIS / cp932 などへ変換するときに、対応できない文字を黙って消さず、  
辞書ルール・代替文字・ログで確認できる Windows 向けファイル変換ツールです。**

[English](README.md) | [日本語](README.ja.md)

[機能](#機能) ・ [インストール](#インストール) ・ [対応文字コード](#対応文字コード) ・ [クイックスタート](#クイックスタート) ・ [ショートカット](#ショートカット) ・ [CLI](#cli) ・ [開発](#開発) ・ [ライセンス](#ライセンス)

![version](https://img.shields.io/badge/version-1.0.1-blue)
![license](https://img.shields.io/badge/license-MIT-green)
![platform](https://img.shields.io/badge/platform-Windows-orange)
![app](https://img.shields.io/badge/app-WinForms-purple)
![files](https://img.shields.io/badge/TXT%20%2F%20CSV-supported-brightgreen)
![encoding](https://img.shields.io/badge/encoding-UTF--8%20%7C%20Shift_JIS%20%7C%20cp932-lightgrey)

[![Ko-fi](https://img.shields.io/badge/Ko--fi-Support%20StayHomeLabNet-ff5e5b?style=for-the-badge&logo=kofi&logoColor=white)](https://ko-fi.com/stayhomelabnet)
[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-Support%20StayHomeLabNet-ffdd00?style=for-the-badge&logo=buymeacoffee&logoColor=black)](https://buymeacoffee.com/stayhomelabnet)

**MojiSafe Converter が役に立ったら、ぜひサポートをご検討ください。**

---

TXT / CSV を読み込み、指定した出力文字コードで表現できない文字を削除せず、安全な代替文字へ置換して保存する Windows WinForms アプリです。人名・地名の異体字、記号、不可視文字、外字相当の文字を事前に検出・置換し、ログとして追跡できます。

## 機能

- TXT / CSV の変換
- `.xlsx` の指定シートを CSV として直接変換
- CSV のダブルクォート付きフィールド対応
- 文字列置換と1文字置換の2段階処理
- 表現不能文字のフォールバック: `[U+XXXX]` / `?` / `〓` / `Drop`
- 置換ログ、未対応文字一覧、差分ビュー
- ログ / 未対応一覧のCSVエクスポート
- 辞書ルールの追加、編集、削除、CSV import/export
- ルール検索、カテゴリ絞り込み、カテゴリ単位の有効 / 無効
- ルール衝突チェック
- ルール適用シミュレーター
- ルールテストケース、全件再検証、FAIL確認
- 辞書保存時の自動バックアップ
- バックアップ履歴、復元、辞書差分表示
- プロファイル機能
- 出力名プリセット
- フォルダ一括処理
- 進捗表示とキャンセル
- 設定ZIP export/import
- 設定ZIPインポート前プレビュー
- 入力文字コードの自動判定。ただし確定ではなく推定として表示し、適用前に確認します。
- 共通ライトテーマ、フラットな操作部品、表の見た目整理、ダイアログ間の統一感向上を含む UI のモダン化
- UI表示言語の切り替え。現在は日本語 / English に対応し、文言は `Data\Localization` のJSONで管理します。
- GitHub Releases を使ったアプリ内アップデート確認・自動更新（`更新確認`）。

## インストール

1. GitHub の Releases から最新版をダウンロードします。
2. ZIP を展開します。
3. `MojiSafe Converter.exe` を起動します。

設定や辞書は、実行ファイルと同じ場所にある `Data` フォルダへ保存されます。別PCへ移す場合は、アプリ内の `設定エクスポート` / `設定インポート` を使ってください。

## 対応文字コード

入力と出力で以下を選択できます。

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

出力文字コードで表現できない文字は、辞書ルールまたはフォールバックで処理されます。

## クイックスタート

1. 入力ファイルを選択します。`txt` / `csv` / `.xlsx` は入力欄へドラッグ&ドロップできます。
2. 出力ファイルを選択します。未指定の場合は `_converted` 付き、または出力名プリセットが使われます。
3. 入力が `.xlsx` の場合は、`シート` で変換対象のワークシートを選択します。出力は `.csv` として扱われます。
4. 入力文字コード、出力文字コード、未対応文字処理を選択します。
5. 必要に応じて `自動判定` を押します。判定結果は推定として表示され、適用するか確認されます。Excel 入力では入力文字コードの指定や自動判定は使いません。
6. `プレビュー` で保存前にログ、未対応一覧、差分を確認します。
7. 問題なければ `実行` を押します。

元ファイルは上書きしません。出力ファイルが既に存在する場合は、実行前に確認します。

## ショートカット

現在のREADMEでは、専用ショートカットキーは未定義です。

よく使う操作は、画面上のボタンから実行できます。

- 入力ファイル選択
- 出力ファイル選択
- 自動判定
- プレビュー
- 実行
- 辞書一覧編集
- 設定エクスポート / 設定インポート

## ルール回帰テスト

辞書変更時の安心感を高めるために、辞書一覧編集には軽量な回帰テスト機能があります。

1. `辞書一覧編集` を開きます。
2. `ルールテスト` から、サンプル入力と期待結果を登録します。
3. `全件実行` で、有効なテストケースを現在の有効ルール全体で再検証します。
4. `失敗だけ表示` を使うと、FAIL だけに絞って確認できます。
5. FAIL 結果は `FAILを確認` または結果行ダブルクリックでシミュレーターに開けます。
6. シミュレーターでは、期待結果と現在結果のズレた文字だけ色付きで確認できます。
7. 現在結果が正しい場合は、シミュレーターから `期待値を更新` して保存できます。

シミュレーターでは、現在の結果を新しいテストケースとして保存することもできます。期待値更新の前には、旧期待値と新期待値を確認するダイアログが表示されます。

## CLI

コマンドライン利用について説明します。

GUIアプリが主な入口ですが、単一ファイル変換用のコンソールプロジェクトも用意しています。コマンドプロンプト、PowerShell、バッチファイル、タスクスケジューラから利用でき、`.xlsx` の指定シートを CSV に変換することもできます。

```powershell
dotnet run --project "Cli\MojiSafeConverter.Cli\MojiSafeConverter.Cli.csproj" -- convert "input.csv" "output.csv" --input-encoding utf-8 --output-encoding shift_jis
```

CLIプロジェクトを publish した後は、実行ファイルを直接呼び出せます。

```powershell
MojiSafeConverter.Cli.exe convert "input.csv" "output.csv" --input-encoding utf-8 --output-encoding shift_jis
```

Excel の例:

```powershell
MojiSafeConverter.Cli.exe convert "input.xlsx" "output.csv" --output-encoding shift_jis --sheet "Export"
```

利用できるオプション:

```text
--input-encoding <name>
--output-encoding <name>
--fallback <[U+XXXX]|?|〓|Drop>
--rules <path-or-name>
--profile <name>
--sheet <name>
--preview
```

`--rules` にはJSONファイルのパス、または実行時 `Data` フォルダ内のファイル名を指定できます。`--sheet` は入力が `.xlsx` の場合に変換対象シートを指定します。`--preview` は出力ファイルやログを書き込まず、変更予定だけを集計します。

ヘルプは以下のいずれかで表示できます。

```powershell
MojiSafeConverter.Cli.exe HELP
MojiSafeConverter.Cli.exe --help
MojiSafeConverter.Cli.exe help convert
MojiSafeConverter.Cli.exe convert --help
```

## 置換順序

処理は以下の順で行います。

1. `RuleType = String` の文字列置換
2. `RuleType = Character` の1文字置換
3. 出力文字コードで表現できない文字のフォールバック

文字列置換は次の順序で適用します。

1. `Priority` 昇順
2. `Source.Length` 降順

## ルールモデル

ルールは JSON で保存されます。

```text
Source
Target
Category
Note
Enabled
RuleType
MatchType
Priority
```

`RuleType` は `Character` または `String`、`MatchType` は `Contains` または `Exact` です。

## Dataフォルダと配布後の保存場所

設定や辞書は、アプリ実行フォルダ配下の `Data` フォルダに保存されます。

単体配布した場合の例:

```text
MojiSafe Converter.exe
Data\
  replacement_rules.json
  profiles.json
  output_name_presets.json
  app_settings.json
  Localization\
    Strings.ja.json
    Strings.en.json
  Backups\
  PackageImportBackups\
```

`dotnet publish` で出力したフォルダごと配布した場合、利用者が実行した `MojiSafe Converter.exe` と同じ場所にある `Data` が使われます。`Program Files` 配下や UNC ネットワーク共有など書き込み権限のない場所に配置した場合は、自動的に `%LocalAppData%\MojiSafeConverter\Data` へフォールバックします（環境変数 `MOJISAFE_DATA_DIR` での明示指定も可能です）。

辞書や設定を別PCへ移す場合は、アプリ内の `設定エクスポート` / `設定インポート` を使うのが安全です。

表示言語は `app_settings.json` に保存されます。言語ファイルが存在しない場合は、起動時に `Data\Localization` へ既定の日本語 / English JSON を作成します。

## 辞書バックアップと差分

辞書を保存すると、保存前のJSONが `Data\Backups` に日時付きでバックアップされます。

`バックアップ履歴` では以下ができます。

- 辞書バックアップの復元
- 設定インポート前バックアップの復元
- バックアップの場所を開く
- 辞書バックアップ2件を選択して差分表示

辞書差分では以下を確認できます。

- 追加されたルール
- 削除されたルール
- `Target` が変更されたルール

## フォルダ一括処理

`フォルダ一括処理` では、入力フォルダ直下の TXT / CSV をまとめて処理します。元ファイルは変更せず、出力フォルダへ保存します。

出力名には以下のトークンを使えます。

```text
{name}
{ext}
{preset}
{yyyyMMdd}
{yyyyMMdd_HHmmss}
```

例:

```text
{name}_converted{ext}
{preset}{ext}
{name}_{yyyyMMdd}{ext}
{preset}_{name}{ext}
```

一括処理中は、件数、現在ファイル名、進捗バーを表示します。キャンセルも可能です。

失敗したファイルがある場合は、出力フォルダに `batch_errors_yyyyMMdd_HHmmss.csv` を保存します。

## 設定ZIP export/import

`設定エクスポート` では、以下をZIPにまとめます。

- プロファイル
- 辞書JSON
- 出力名プリセット
- アプリ設定

`設定インポート` では、インポート前に内容プレビューを表示します。

例:

```text
プロファイル: 3 件
辞書ファイル: 4 件
出力名プリセット: 2 件
アプリ設定: あり
```

インポート時は、現在の設定を `Data\PackageImportBackups` に退避してから上書きします。

## 開発

開発者向けの情報です。ビルド、publish、テストについては以下の各セクションを参照してください。

- [ビルド](#ビルド)
- [publish](#publish)
- [テスト](#テスト)

## ビルド

Visual Studio で `MojiSafe Converter.sln` を開いてビルドできます。ソリューション上のアプリ名は `MojiSafe Converter` と表示されます。

コマンドラインの場合:

```powershell
dotnet build "MojiSafe Converter.csproj"
```

## publish

このフォルダには複数のプロジェクトがあるため、publish 時はプロジェクトファイルを明示してください。

```powershell
dotnet publish "MojiSafe Converter.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

出力先の例:

```text
bin\Release\net8.0-windows\win-x64\publish\
```

配布時は publish フォルダ内のファイル一式を配布してください。実行後の辞書や設定は、実行ファイルと同じ場所の `Data` に保存されます。

実行ファイル名は `MojiSafe Converter.exe` になります。プロジェクトファイル名も `MojiSafe Converter.csproj` に変更済みです。

## テスト

軽量なコンソールテストを `Tests\MojiSafeConverter.Tests` に置いています。

```powershell
dotnet run --project "Tests\MojiSafeConverter.Tests\MojiSafeConverter.Tests.csproj"
```

ネットワーク制限環境では NuGet の脆弱性情報取得警告が出る場合があります。テスト自体が `All tests passed.` で終われば正常です。

復元済み環境で警告を減らしたい場合:

```powershell
dotnet run --no-restore --project "Tests\MojiSafeConverter.Tests\MojiSafeConverter.Tests.csproj"
```

## トラブルシュート

### 文字が化けて見える

- 入力文字コードが合っているか確認してください。
- `自動判定` は確定ではなく推定です。判定結果を確認してから適用してください。
- CSVをExcelで開く場合、元CSVの文字コードとExcel側の読み込み設定にも注意してください。

### 画面上の文字が見づらい

Windowsの日本語フォント環境に依存します。通常は既定フォントで動作しますが、表示が崩れる場合はWindowsの表示言語、日本語補助フォント、DPI設定を確認してください。

### ZIPインポートが不安

インポート前に内容プレビューが表示されます。プロファイル件数、辞書ファイル件数、出力名プリセット件数を確認してから続行してください。

インポート前の設定は `Data\PackageImportBackups` に退避されます。必要な場合は `バックアップ履歴` から復元できます。

### 出力ファイルが既にある

実行時に上書き確認が表示されます。元ファイルは上書きしませんが、出力ファイルは確認後に上書きされます。

### publish で MSB1011 が出る

フォルダ内に複数のプロジェクトがあるためです。次のように `.csproj` を明示してください。

```powershell
dotnet publish "MojiSafe Converter.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## ライセンス

このプロジェクトは MIT License で公開されています。詳細は `LICENSE` を参照してください。
