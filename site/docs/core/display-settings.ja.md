# 表示設定

`GameConfig` は `config/game_config.json` からインストール時の既定値を読み込みます。`SettingsData` は `user://settings.json` からデバイスのプロファイルを読み込みます。プロファイルがないか形式が無効なときは既定値を使います。保存時は一時ファイルへの書き込みを終えてからプロファイルを置き換えます。

| 設定 | 効果 |
|---|---|
| `WindowMode`, `CurrentScreen`, `ResolutionWidth`, `ResolutionHeight` | ウィンドウモードとモニターを選ぶ。幅と高さはウィンドウモードで使用 |
| `VsyncEnabled`, `MaxFps` | 垂直同期とフレームレートの上限を設定。`MaxFps = 0` で上限なし |
| `RenderScale3D` | `Viewport.Scaling3DScale` を上書きする。指定なし、または `null` ならプロジェクト設定 `rendering/scaling_3d/scale` を使用 |

`DisplaySettingsService.Apply` は3Dスケールを含むプロファイル全体を適用します。3Dスケールは3D描画の内部解像度を変え、性能が低いデバイスでGPU負荷を軽減できます。Godotはビューポートの3D描画にこの値を適用します。ウィンドウの大きさと2D UIの配置にはそれぞれ別の設定があります。

## 実行中の設定を確認・変更する

`settings.read` は現在のプロセスの実効値を `effective` に、ユーザー設定の値を `profile` に返します。`settings.apply` に `preset: "low_power"`、`values`、または両方を渡せます。`values` の項目はプリセットの同じ項目を上書きします。

| `values` の項目 | 有効な値 |
|---|---|
| `max_fps` | 0から1000までの整数 |
| `vsync_enabled` | 真偽値 |
| `render_scale_3d` | 0.25から1.0までの数値 |

`low_power` プリセットはフレームレートを30 FPS、3Dスケールを0.75に制限します。すでに上限が低ければ、その値を維持します。既定では実行中の値だけが変わります。`persist: true` を指定するとプロファイルにも保存されます。応答の `restore_id` を `settings.restore` に渡すと、その変更を元に戻せます。ヘッドレスモードでは垂直同期は使えません。

```json
{"command":"settings.apply","values":{"max_fps":30,"render_scale_3d":0.75}}
```
