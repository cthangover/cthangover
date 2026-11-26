# インストール時の既定値 — game_config.json

`GameConfig` は `res://config/game_config.json` を読み、`SettingsData` に音声、言語、画面の初期値を渡します。設定メニューで変更した値は `user://settings.json` に保存されます。ログ設定はインストール時のファイルから直接読みます。

## 設定例

```json
{
  "audio": {
    "sounds_enabled": true,
    "musics_enabled": true,
    "ambient_enabled": true,
    "sounds_volume": 100,
    "musics_volume": 15,
    "ambient_volume": 100
  },
  "language": "en-en",
  "display": {
    "window_mode": 3,
    "resolution_width": 2560,
    "resolution_height": 1440,
    "current_screen": 0,
    "vsync_enabled": false,
    "max_fps": 0
  },
  "logging": {
    "enabled": true,
    "console_enabled": true,
    "minimum_level": "Debug",
    "max_file_size_mb": 10,
    "max_files": 3
  }
}
```

## 音声

| 項目 | 意味 |
| --- | --- |
| `sounds_enabled`, `musics_enabled`, `ambient_enabled` | 効果音、音楽、ループする環境音の切り替え。 |
| `sounds_volume`, `musics_volume`, `ambient_volume` | 各チャンネルの音量を 0～100 の整数で指定します。同梱値は 100、15、100、コードの既定値は 100、5、5 です。 |

## 言語

`language` は言語コードです。同梱値は `en-en` です。主要サブタグを使うため、`en-en` と `en` は同じ言語になります。起動中コレクションの `settings.language` が保存済み設定より優先されます。未対応コードは `ru` になります。

## 画面

| 項目 | 意味 |
| --- | --- |
| `window_mode` | Godot のウィンドウモード。`0` ウィンドウ、`1` 最小化、`2` 最大化、`3` フルスクリーン、`4` 排他フルスクリーン。 |
| `resolution_width`, `resolution_height` | ウィンドウのピクセル寸法。同梱値は 2560×1440、コードの既定値は 1920×1080 です。フルスクリーンではモニターの解像度が使われます。 |
| `current_screen` | 0 から始まるモニター番号。 |
| `vsync_enabled` | 垂直同期。 |
| `max_fps` | フレームレート上限。`0` は無制限です。 |

基本ビューポートは 1920×1024 で、`canvas_items` ストレッチを使います。ユーザープロファイルでは `RenderScale3D` を上書きできます。[画面設定](/docs/core/display-settings)を参照してください。

## ログ

| 項目 | 意味 |
| --- | --- |
| `enabled` | ログを有効にします。実行コンテキストのあるテストは専用の出力先を使います。 |
| `console_enabled` | コンソールへの出力を追加します。 |
| `minimum_level` | 最低レベルは `Debug`、`Message`、`Warning`、`Error` のいずれかです。不正な値は `Debug` になります。 |
| `enabled_categories` | ロガーがリストを読みます。現在カテゴリでの絞り込みは無効です。同梱ファイルには従来の `LOG_` 名が含まれます。 |
| `max_file_size_mb`, `max_files` | ローテーションの上限です。1 ファイルの MiB と、出力先ごとに現在のファイルを含めて保持する件数を指定します。既定は 10 と 3、最小はどちらも 1 です。 |

## ログファイルとカテゴリ

メインログは `user://logs/cthangover.log` です。エラーは `user://logs/cthangover_errors.log` にもコピーされます。通常起動時は `--log-file=<path>` でメインログの場所を変えられます。テストランナーの分離実行には別のパスが割り当てられます。

カテゴリは `GameLogger.Log` に渡す文字列です。`CONFIG` は設定、`MODS_COMPILE` はコンパイル、`MODS_REGISTRY` は Mod の登録、`LANG` はローカライズ、`SCENE` はシーン移動、`BATTLE` は戦闘、`SAVE` はセーブとロードです。
