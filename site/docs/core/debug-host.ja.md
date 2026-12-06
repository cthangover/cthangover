# DebugHost

`DebugHost` は実行中のゲームに JSON コマンドを送ります。Godot スレッド上で順番に実行し、ツリーの一時停止中も利用できます。ターミナルクライアントと MCP アダプターは同じディスパッチャーを使います。

## ターミナルまたは MCP を接続

ゲーム起動時に `--` の後へ `--development-control` を渡すか、`config/mod_config.json` の `development_control` を有効にします。各プロセスに同じユーザー用のローカルパイプがあります。`--no-development-control` は外部接続を止めます。検出ファイルを出すには `development_discovery` に `user://dev_host.json` などを指定します。例の PID を Godot のものに置き換えます。

```shell
godot --path . -- --development-control
python3 -B DebugClient/dev_control.py --pid 12345 status
```

MCP を使うには、`debug_client` を選択中のコレクションに入れるか、`--` の後に `--with-mods=debug_client` を指定します。MCP クライアントには Python 3 と `DebugClient/mcp_stdio.py` の絶対パスを設定します。ゲームとアダプターは同じ OS、同じユーザーで動かし、Linux では `TMPDIR` を共有します。複数起動時は `--pid` を追加します。

## コマンドの検索と要求の追跡

| コマンド | 用途 |
|---|---|
| `status`, `commands`, `describe` | プロセスを確認するか、利用できるコマンドを列挙します。MOD も追加できます。 |
| `diagnose`, `errors.pull` | 起動診断とエラーを読み、返った `next` を次の `since` に使います。 |
| `inspect`, `node.inspect` | ノード、リソース、登録状態を調べます。`node.inspect` に `list_properties=true` を付けると名前と型を表示します。 |
| `args.read`, `args.catalog`, `args.set` | 有効な起動引数を読み取り、変更します。 |
| `memory.stats`, `memory.inspect` | 登録済みのメモリ指標とプレビューを読み取ります。 |
| `settings.read`, `settings.apply`, `settings.restore` | 表示設定を読み取り、適用、復元します。 |
| `scene.switch`, `assets.refresh`, `mod.attach`, `mod.reload` | シーン切り替え、素材更新、MOD 追加、再読み込みを行います。 |
| `operation.status` | `operation_id` でコマンドを追跡します。 |

状態を変える要求に UUID の `operation_id` を付けます。切断時は再試行前に同じ UUID で `operation.status` を確認します。`--connect-timeout` はパイプ接続の時間です。受付結果は実行の完了より早く返ることがあります。完了は結果またはテスト出力で確認します。`--pid PID raw -` は標準入力から JSON を読みます。別の位置引数形式は `PID -` です。

## 実行中のシーンを調べる

`inspect` の `area=node` と `query` または `type` でパスを探します。`node.set`、`node.tween`、`node.sine`、`node.motion.stop` に `path` と `property` を渡します。3D ベクトルは `[x, y, z]` です。同じプロパティへの新しい動きは前の動きを置き換えます。正弦波は現在値を中心にし、停止時はその値を維持します。`node.inspect` で結果を確認します。

| コマンド | 用途 |
|---|---|
| `node.set` | `property="scale"`, `value=[1.5,1.5,1.5]` |
| `node.tween` | `property="rotation_degrees"`, `value=[-15,40,0]`, `duration_s=6` |
| `node.sine` | `property="position"`, `amplitude=[0,0.2,0]`, `period_s=4` |
| `node.motion.stop` | `property="position"` |

対応する 3D ロケーションで F7 を押すと自由カメラになります。マウスで見回し、WASD で移動します。Space/Ctrl は上下、Shift は加速、Alt はポインターの解放です。F7 または Esc で元に戻ります。

## 同じプロセスで複数の条件を測る

`perf_overlay` を読み込んで `perf.configure` でサンプルをリセットし、`perf.read` で読みます。一時的な表示変更は `persist` をオフにして `settings.apply` の `restore_id` を保存し、測定後に `settings.restore` に渡します。シード、ルート、設定、ウォームアップ、測定時間をそろえます。コールドスタートには別プロセスを使います。開発環境で Windows の全テストを実行する場合は hostserver の手順に従います。

```powershell
$gamePid = 12345
py -3 -B DebugClient/dev_control.py --pid $gamePid --connect-timeout 45 status
@{ provider = 'perf_overlay'; command = 'perf.configure'; enabled = $true; overlay = $false; reset = $true; operation_id = [guid]::NewGuid().ToString() } |
    ConvertTo-Json -Compress | py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
'{"provider":"perf_overlay","command":"perf.read"}' |
    py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
```

Ognishchanin のテスト用戦闘は `ognishchanin_game__battle_profile` から `battle.status` と `battle.profile` を公開し、同じ Godot で複数条件を予約できます。報告の `process_id` と `scene_host_id` を比較して、プロセス再利用とシーン再生成を確認します。`result.scheduled` は予約数です。最初の実験には初撃の失敗があり、衝突性能の比較には使えませんでした。

<a id="repeated-location-preparation-after-editing-textures"></a>

## リソースの更新とツールの交換

テクスチャファイルが変わると、監視機能は再読み込みボタンを2分間表示します。変更を反映するには、ボタンを押すか `Ctrl+Shift+R` を押します。`MODS_RELOAD`、シーンのインスタンス、フレーム数を比較します。DebugHost が準備済みでもシーン準備中の場合があります。`terrain.species.refresh` に `world` と `species` の ID を渡すと保存資源を再読込してその種だけを交換します。`updated_sessions` とシーン、地形 ID が維持されたことを確認します。実際のフレーム表示やウィンドウの可視性は別に確認できます。

### 地形と植生を実行中に更新

プレイ可能なロケーションで保存済みファイルを再読込します。植物レシピやアトラスの変更後は `assets.refresh` を先に呼び、配置を再公開します。応答には `elapsed_ms` が含まれます。

| コマンド | 引数と結果 |
|---|---|
| `terrain.cover.refresh` | `world` は必須、`species` は任意。バイオーム構成と陸地、水面、除外マップを更新します。青チャンネルの浜辺も対象です。同一配置のセルはバッファを保持します。パレットや配置条件の変更時はプロファイルを再構築します。結果は `updated_sessions`、`refreshed_profiles`、`replaced_cells`。 |
| `terrain.material.refresh` | `world` は必須。テクスチャとマテリアル設定を更新し、メッシュと衝突形状を保持します。結果は `rebound_patches`。外部共有マテリアルの再割当はその所有者が行います。 |
| `terrain.species.refresh` | `world` と `species` は必須。`model` でロード済みの互換単一メッシュまたはアトラス供給元を指定できます。配置バッファを保持します。結果は `updated_sessions`、`refreshed_profiles`、`replaced_cells`、`rebound_groups`。 |
| `water.presentation.refresh` | `location` は必須。水域とマテリアルを置換し、水の時刻を保持します。結果は `replaced_bodies` と `water_time`。浮体や乾燥ボリュームはチェックポイント付き `mod.reload` を使用します。 |
| `aquatic.placement.refresh` | `location` は必須。変更された水生植物の生育区画を準備してから置換します。結果は `replaced_patches`、`resident_patches`、`resident_instances`。 |
| `graphics3d.presets.refresh` | `preset` は任意。プリセットを再読込し一時的に適用します。草の距離は `terrain_base/definitions/grass_bands.json` から読みます。結果は `preset` と `effective_terrain_values`。 |

```jsonl
{"provider":"terrain_base","command":"terrain.cover.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.material.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"command":"assets.refresh","mod":"temperate_plants_pack","path":"models3d/temperate_plants/cornflower.plant","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.species.refresh","world":"ognishchanin/wilderness","species":"ognishchanin/wilderness/biome_flowers","model":"temperate_plants/cornflower","operation_id":"<UUID>"}
{"provider":"water3d_base","command":"water.presentation.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"vegetation3d_base__water","command":"aquatic.placement.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"graphics3d_base","command":"graphics3d.presets.refresh","preset":"graphics3d/high","operation_id":"<UUID>"}
```

入場計測は同じプロセス内で `scene.switch` で出入りし、プレイ可能になってフレームが進むまで待ちます。シーンノードを所有するアセンブリの変更は `mod.reload` に `checkpoint=true` を指定します。`applied`、`elapsed_ms`、リーク、復元後の状態を確認します。

河岸や草地の確認には [名前付きビューのレシピ](terrain-review.md) を使います。1 回の `script.run` で安定を待ち、`ViewportCapture` で保存し、フレーム統計を返します。

[荒野ルートの計測](wilderness-route.md) は同じ PID で再入場と 3 段階の品質を測定します。

`IToolDraftState` 対応のツールを入れ替える間は `ui_base` を有効にします。`tool.draft.suspend`、ツール MOD の再読み込み、返った `capture_id` を使う `tool.draft.reopen` の順です。要求ごとに新しい UUID を使います。一時 `cthangover-tool-drafts` に JSON と添付を保存します。`tool.draft.capture` は開いたウィンドウの下書きを保存し、`tool.draft.inspect` で読み、`tool.draft.restore` で既存ウィンドウへ戻せます。

```jsonl
{"provider":"ui_base","command":"tool.draft.suspend","path":"<window path>","tool":"vegetation3d_editor","operation_id":"<UUID>"}
{"command":"mod.reload","mod":"vegetation3d_editor","checkpoint":false,"operation_id":"<UUID>"}
{"provider":"ui_base","command":"tool.draft.reopen","capture_id":"<capture_id>","operation_id":"<UUID>"}
```

`mapping_complete`、`unmapped`、`preview_succeeded` を確かめます。完了した要求でも対応できなかった項目や元の値、理由が返ることがあります。再オープンは翻訳を更新します。草花エディターの確認では、エディターと生成器のアセンブリが変わり、PID とシーン ID は同じでした。一時スナップショットは下書きを保ちます。MOD に書く場合は別途ドキュメントを保存します。

## 信頼できる C# を一度実行

`script.run` では起動時と有効な引数の両方に `--allow-debug-scripts` が必要です。`--no-development-control` でブロックします。`source` に公開 `IDebugRuntimeScript` クラスを 32 KiB 以下で指定し、`mods` で参照を追加できます。`timeout_ms` は 100～30000、既定値は 5000 です。応答には JSON、診断、アンロード状態が入ります。コードはゲームの権限で走るため、協調キャンセルを確認する信頼できるコードを使います。

- [起動引数](launch-arguments.md)
- [メモリ指標](memory.md)
- [表示設定](display-settings.md)
- [MOD 設定](../mods/configs/mod_config.md)
- [開発者ツール](../mods/editor_tools/)

`terrain.cover.sample` は `world`、ローカル座標 `x`、`z` と任意の `size`（最大 100 m）を受け取り、モデル別の配置数とスケールの百分位を返します。`composition` で別の構成をシーンを変更せず評価できます。

## 未保存データを破棄して再読み込み

この呼び出しに対する人間の明示的な同意が必要です。エージェントの判断でフラグを指定してはいけません。任意の JSON 真偽値 `destroy_unsaved_data_and_accept_loss` は現在の `mod.reload` からだけ読み取り、`checkpoint=true` と併用できません。省略または `false` の場合、対象ノードを持つシーンは従来どおり保護されます。

同じ論理シーンに入り直し、削除済みならゲームの入口に戻ります。既存のセーブファイルは残ります。応答の `lost` に破棄した状態、MCP の `human_consent_warning` に警告が入ります。プレイ可能になるまで別途待機してください。

```json
{"command":"mod.reload","mod":"terrain_base","destroy_unsaved_data_and_accept_loss":true,"operation_id":"<UUID>"}
```

## 互換性のあるシーン状態をメモリで転送

`mod.reload` の `transfer_live_state: true` はチェックポイントや破棄フラグと併用できません。各対象モッドは `AssemblyMetadata` の `Cthangover.LiveSceneTransfer` に同じバージョンを一度だけ宣言します。不一致の場合はシーンを維持します。

コアは最大 128 MiB の JSON をファイルに書かずに転送します。モッドは `IModSaveable` と `ModLiveSceneTransfer.IsTransferring` でカメラや地形などの状態を実装できます。応答に `transferred_state_owners` が含まれます。

```json
{"command":"mod.reload","mod":"my_state_provider","transfer_live_state":true,"operation_id":"<UUID>"}
```

Ognishchanin の Wilderness では、プレイ用の軌道カメラを有効にして `mod: "ognishchanin_game"` を指定します。角度、ズーム、レンズ設定を保存し、地形データの署名を照合してロード画面の裏で視界を準備します。フリーカメラや撮影モードを終了し、操作できる状態になるまで待ちます。
