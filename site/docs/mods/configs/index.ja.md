# Mod マニフェスト — manifest.json

各 Mod のルートには `manifest.json` が必要です。識別情報、依存関係、ソース、テスト、連携、エントリーポイントを定義します。コレクションで選択するか、一回の起動に `--with-mods=my_first_mod` で追加できます。コードがなくても既定のディレクトリからリソースを検出できます。

## 最小の Mod

例を `mods/my_first_mod/manifest.json` として保存します。

```json
{
  "id": "my_first_mod",
  "name": "My First Mod",
  "version": "0.1.0"
}
```

## 項目リファレンス

| 項目 | 意味 |
| --- | --- |
| `id` | 依存関係とカタログの固定 ID。省略時はフォルダー名かアーカイブ名になります。 |
| `name`, `author`, `description` | 表示名、作者、説明。カタログ用キーは[ローカライズ](../locale/)を参照してください。 |
| `version` | 比較、セーブ互換性、重複 ID の選択に使うリリースバージョン。 |
| `legacy_save_id` | 改名時の以前のセーブ所有者 ID。[セーブ互換性](../save/versioning.md)を参照してください。 |
| `categories` | カテゴリ文字列の配列。先頭が主カテゴリです。前後の空白を除き、大文字小文字を区別せず重複を除いて最初の表記を残します。空なら `other`。翻訳は `mod_category/<name>` です。[カタログ](../catalog/)を参照してください。 |
| `sources` | Roslyn 用 C# ソースのパターン。 |
| `gd_sources` | Godot の GDScript ソースパターン。[Mod の GDScript](../src/gdscript/)を参照してください。 |
| `references` | `lib/*.dll` などのマネージド DLL。実行時コンパイルと生成 IDE プロジェクトで使います。従来の `dll/` は自動で対象になります。 |
| `depends_native` | `ModNativeLoader` が扱うネイティブ共有ライブラリ（`.dll`、`.so`、`.dylib`）のパターン。 |
| `depends` | 依存先 ID。バージョン比較と `?` の接尾辞を任意で指定できます。[ロード順](../load-order/)を参照してください。 |
| `conflicts_with` | 詳細とカタログに表示する非互換 ID 一覧。実行時のロードは制限しません。 |
| `ui` | シェルのスロットに追加するパネルやオーバーレイ。[UI ラッパー](../wrappers/)を参照してください。 |
| `main_menu` | Mod シーンを開く起動画面のボタン。`MenuRegistry` が収集します。 |
| `integrations` | `id`、`with`、任意の `path` を持つ条件付き連携。[連携](../src/integrations.md)を参照してください。 |
| `test_sources` | Mod テストモードで別アセンブリにコンパイルする C# テスト。 |
| `test_suites` | 任意で有効にする仮想テスト Mod。`id`、任意の `path`、`activate` の接頭辞を指定します。 |
| `fixture` | テストフィクスチャは `--with-mods=<id>` などで明示的に有効化します。[テスト](../testing/)を参照してください。 |

## C# と GDScript のソース指定

C# はディレクトリを再帰的に検索します。`src/*.cs` と `src/**/*.cs` はどちらも子ディレクトリの `.cs` を含みます。指定に一致するファイルがない場合は Mod の可視ファイル全体を検索します。テストは本番ソースの外に置き、パターンが本番ファイルに一致することを確認してください。`sources` がなければコンパイルしません。`scripts/*.gd` も再帰的に検索します。

## 依存関係とシーンイベント

カーネルは選択した Mod を依存順に並べます。`ui_base>=0.1.0` はそのバージョン以上を要求し、`stats_base?` は任意です。C# コンパイルは宣言した依存先とその依存先を参照でき、循環は無効です。`cthangover_game` は選択時または依存時にロードされるコンテンツ Mod です。

シーンイベントには `.scenario` ヘッダーか `[SceneEvent]` 付きの C# クラスを使います。入場と退出のグローバルイベントは[イベントバス](../events/)で購読できます。UI を付けるには `ui` で `scene` と `slot` を指定します。[シーン](../scenes/)、[シナリオ](../scenes/scenarios/)、[シーンイベントのメタデータ](../metadata/)を参照してください。

## Cooking の例

`mods/cooking/manifest.json` の抜粋です。`home_kitchen` に二つのオーバーレイを置きます。調理台は一度作成され、初めは非表示です。食料パネルは入場時に作成され、すぐ表示されます。

```json
{
  "id": "cooking",
  "depends": [
    "cthangover_game>=0.1.0",
    "ui_base>=0.1.0",
    "items_base>=0.1.0",
    "time_base>=0.1.0",
    "crafting>=0.1.0"
  ],
  "ui": [
    {
      "id": "cooking_workbench",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "ModLastPanel",
      "scene_path": "scenes/cooking_panel.tscn",
      "once": true,
      "show_on_start": false,
      "priority": 10
    },
    {
      "id": "ration_stats",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "Lastground",
      "scene_path": "scenes/ration_statistics_panel.tscn",
      "once": false,
      "show_on_start": true,
      "priority": 20
    }
  ]
}
```

## テストスイート

`test_suites/<id>/` または指定した `path` に通常の `manifest.json` を置きます。起動接頭辞の一致または `--with-test-suites` で `<host>__<id>` としてマウントします。スイートは暗黙にホストへ依存し、追加の依存を宣言できます。通常起動や `--all-mods` にはテスト専用ドライバーとデータが入りません。

例えば `interactive_base` は `--itest=interactives` で `interactives` を有効にします。

```json
{
  "test_suites": [
    {
      "id": "interactives",
      "activate": [
        "--itest=interactives"
      ]
    }
  ]
}
```
