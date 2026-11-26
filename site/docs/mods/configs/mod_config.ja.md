# Mod の設定 — mod_config.json

`ModConfig` は実行時に `res://config/mod_config.json` を読みます。アセンブリの再利用、診断、カタログの配信元、リソースの検索を設定します。

## 設定例

```json
{
  "use_assembly_cache": true,
  "development_control": false,
  "development_discovery": null,
  "catalog_ignore_patterns": [".*", "bin", "obj"],
  "catalog_urls": [],
  "catalog_token_files": {},
  "run_mod_tests": false,
  "mod_test_exclude": [],
  "texture_extensions": [".png", ".jpg", ".jpeg"],
  "shader_extensions": [".gdshader", ".gdshaderinclude"],
  "texture_groups": ["ui", "backgrounds", "avatars", "icons", "items", "cards", "effects", "skills"],
  "cache": {
    "root": "user://mod_cache/",
    "max_sizes": {
      "avatars": 64, "backgrounds": 64, "items": 64, "ui/icons": 64,
      "ui": 64, "music": 64, "sounds": 64, "effects": 64,
      "actions": 128, "characters": 128, "recipes": 128
    }
  }
}
```

## コンパイル、診断、テスト

| 項目 | 意味 |
| --- | --- |
| `use_assembly_cache` | 一致するコンパイル済みアセンブリを次回の実行でも再利用します。既定は `true` です。`false` でも、現在のプロセスがロード済みなら再利用できます。 |
| `development_control` | 同一ユーザー向けのローカル DebugHost を有効にします。コマンドラインでの上書きは[起動引数](/docs/core/launch-arguments)を参照してください。 |
| `development_discovery` | 検出情報ファイルのパス。`user://` または `res://` を指定します。未指定または空の場合は公開しません。空でない不正なパスは `res://dev_host.json` になります。実行中の環境で書き込める場所が必要です。[DebugHost](/docs/core/debug-host)を参照してください。 |
| `run_mod_tests` | 設定から Mod の単体テストを有効にします。既定は `false` です。`--run-tests` で一回だけ有効にできます。 |
| `mod_test_exclude` | 単体テストから除外する Mod ID。 |

## カタログの配信元

| 項目 | 意味 |
| --- | --- |
| `catalog_ignore_patterns` | `install_sha256` の計算時にパスの各要素へ適用する除外パターンです。コードの既定ではドットで始まる項目（`.*`）を除外します。同梱ファイルは `bin` と `obj` も除外します。 |
| `catalog_urls` | JSON カタログの URL。Mod ID でマージし、最も新しいバージョンのメタデータを使い、ダウンロード項目を結合します。 |
| `catalog_token_files` | 正確なカタログ URL とトークンファイルのパスの対応。[非公開のカタログ配信元](../catalog/)を参照してください。 |

配信元の一覧を初めて保存すると、Mod マネージャーは `user://catalog_servers.json` を作成します。空の一覧を明示的に保存した場合も、以降はこのファイルから有効な URL とトークンのパスを読みます。

## リソースとキャッシュ

| 項目 | 意味 |
| --- | --- |
| `texture_extensions` | テクスチャとして扱う拡張子。 |
| `texture_groups` | `TextureResolver` が調べる Mod の最上位ディレクトリ。同梱リストの `cards` に対応する箇所はコードの既定では `characters` です。 |
| `shader_extensions` | シェーダーとインクルードファイルの拡張子。 |
| `audio_extensions` | JSON で指定できる項目ですが、現在の `ModConfig.Load` はコードの `.ogg`、`.wav` の順を維持します。 |
| `cache.root` | 展開されたシェーダーやカタログアイコンのディスクキャッシュ。アセンブリキャッシュには別のパスがあります。 |
| `cache.max_sizes` | ファクトリーごとの LRU キャッシュ項目数。未指定または負の値ではファクトリーの既定値を使います。コードの既定の辞書は空で、例は同梱値です。 |

`TextureResolver` はフォルダーやアーカイブの Mod ファイルをプロバイダー経由で取得し、ファクトリーは独自のキャッシュでロードします。[リソースプロバイダー](/docs/resources/providers/)を参照してください。
