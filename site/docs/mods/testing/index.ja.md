# 起動、テスト、診断ツール

Godot 4.6.3 .NET と、.NET SDK 10.0.201 以降の安定した .NET 10 機能バンドを使います。`dotnet build Cthangover.csproj` はカーネルを構築します。`mods/` は実行時に Roslyn がコンパイルするため、そのログも確認します。

## ゲームやシーンの選択

Godot のユーザー引数は `--` の後に指定します。

```text
godot --path . -- --game=novel_template --new
godot --path . -- --game=rpg_plus --load=slot_1
godot --path . -- --game=junior_reaper_paper_grief --new
godot --path . -- --game=rpg_plus --new --with-mods=rpg_object_editor --studio
```

| 引数 | 効果 |
| --- | --- |
| `--game=<collection_id>` | コレクションをロードしてゲームに入ります。 |
| `--new`, `--load=<slot>` | ニューゲームを始めるか、指定したスロットを読みます。既定はニューゲームです。 |
| `--with-mods=a,b` | この実行に指定した Mod と必須依存を追加します。 |
| `--all-mods` | 通常のインストール済み Mod をすべてロードします。フィクスチャと無効なテストスイートは除きます。 |
| `--frontend` | ゲームや全 Mod の指定が優先されない場合、ランチャー構成をロードします。 |
| `--scene=<logical_id>` | 起動後に登録済みの論理シーンへ移動します。不明な ID はエラーを記録し、通常の起動動作を続けます。 |
| `--tile-renderer=topdown` / `isometric` | コレクションのタイルレンダラーを上書きします。 |
| `--studio` | 利用可能なら Scenario Studio を開きます。 |
| `--hot-reload`, `--no-hot-reload` | 既定のファイル監視設定を上書きします。 |
| `--wait-for-debugger` | 起動前にデバッガー接続の画面を表示します。 |

選択順は `--all-mods`、`--game=`、`--frontend`、最後に `--scene=`、`--itest=`、`--run-tests` などの開発引数による全 Mod ロードです。いずれもなければランチャーだけを読み込みます。Godot のネイティブシーンを直接開くには `.tscn` を位置引数で指定します。

## 統合ランナー

```text
dotnet run --project tests/Cthangover.TestRunner -- --list
dotnet run --project tests/Cthangover.TestRunner -- --test unit --filter <VSTest-expression>
dotnet run --project tests/Cthangover.TestRunner -- --mod <id> --filter <pattern>
dotnet run --project tests/Cthangover.TestRunner -- --test resource_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test locale_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test coverage
```

セレクターがなければ `tests/tests.manifest.json` の既定スイートを実行します。`requiresExplicitSelection: true` の項目は正確なテスト ID が必要です。`--no-build` は既存ビルドの成果物を検証します。レポートと起動ログは `tests/artifacts/runs/<run-id>/` にあります。終了コード 0 は成功です。

xUnit テストは `tests/Cthangover.Tests` にあります。`test_sources` の Mod テストは別アセンブリにコンパイルされ、`--run-tests [--mod=<id>]` で直接実行できます。`test_suites` の GUI スイートは起動プレフィックスの一致や `--with-test-suites` で `<host>__<suite>` としてマウントします。`tests/fixtures/mods/` のフィクスチャには `--test-fixtures` と `--with-mods=<id>` を使います。ウィンドウを使うテストにはレンダラーと表示環境が必要です。

共有 `/workspace` では全テストや重い処理を `hostserver/client.py action` で Windows ホストに依頼します。`--description-ru` を指定し、`action-status <id> --wait` で結果を待って終了コードとログを確認します。コンテナ内では指定した一つのテストかコンポーネントを実行します。`/workspace/AGENTS.md` と `/workspace/hostserver/README.md` を参照してください。

## 自動プレイとキャプチャ

`--choices=0,1 --timeout=30` は `dialog_base__autoplay` を有効にし、会話を進めて選択肢を番号で選びます。活動が続くハブでは `--dialogs=N` で N 件の会話の後に終了します。`[TEST_RESULT]`、エラー、コンパイルログを確認します。

ゲームに `--itest=doc_shots --doc-steps=<file> --shots=<directory>` を付けると `dialog_base__doc_shots` が動きます。シーン移動、パネル操作、入力の送信、実際のフレーム保存ができます。サイトの画像には `cthangover_game__site_shots` と `site/make-shots.ps1` を使います。元のキャプチャと分析は Mod リポジトリの外で管理します。

## 検証ツールとアトラス

`validator` はデータとシナリオの参照、スキーマ、条件、不明な引数を検査します。`resource_atlas` は推移的な依存関係のない参照、競合する提供者、依存指定のないパッチを検出します。マップイベントのスクリプトと転送先も調べます。提供者が見つからない場合は警告です。

`locale_atlas` は文字列の宣言と使用箇所を対応付けます。未宣言キー、不正なテキストやエンコーディング、矛盾する宣言はエラーです。翻訳がない場合は警告を出し、代替テキストを使います。ローカライズエディターは結果を読み、所有 Mod の言語ファイルに書き込みます。

`--resource-atlas` と `--locale-atlas` の直接実行ではレポートを書いて終了します。`--with-test-suites` を付けると無効なテストリソースも調べます。

## スクリーンショットの色

通常のレンダラーと `rendering/viewport/hdr_2d=true` を維持します。`Cthangover.Mods.Interface.View.ViewportCapture.SavePng(viewport, path)` か `Take(viewport)` を使い、`Take` が返す画像を破棄します。RenderingDevice の HDR 2D では 8 ビット量子化の前にリニア RGB を sRGB に変換します。Compatibility がすでに符号化した色を返す場合は変換しません。`Convert(Rgba8)` だけでは色空間は変わりません。連続撮影の前に一枚確認します。
