# セーブデータモデル

## セーブパッケージ

| 項目 | 型 | 意味 |
| --- | --- | --- |
| `SaveId` | `string` | `slot_1` などの論理名。 |
| `Timestamp` | `DateTime` | UTC の保存時刻。 |
| `CoreVersion` | `string` | 保存したコアのバージョン。 |
| `ModData` | `Dictionary<string, ModSlot>` | 所有者 ID をキーにしたコアと有効な Mod のスロット。 |
| `Game` | `SaveGameInfo` | ゲーム ID、名前、バージョンと、ロード順の Mod ID とバージョン。ゲーム指定なしの場合は `null`。旧 ID は現在のマニフェストから取得します。 |
| `Dormant` | `Dictionary<string, ModSlot>` | 保持される休眠または非互換スロット。休眠スロットがなければ `null`。 |

## コアスロット

| ブロックキー | 型 | 意味 |
| --- | --- | --- |
| `Time` | `long` | 分単位のゲーム内時刻。 |
| `Lamp` | `Dictionary<string, float>` | 浮動小数点の `Radius` と `Influence`。 |
| `ActionPool` | `List<string>` | 永続化するアクションカード ID。 |
| `Skills` | `List<string>` | 解放済みスキル ID。 |
| `CompletedScenarios` | `List<string>` | 完了済みシナリオ ID。 |
| `MapZones` | `MapZoneStateData` | ワールドマップの表示とアクセスの上書き。 |
| `Flags` | `Dictionary<string, string>` | グローバルフラグと `<map>/<event>:<name>` 形式などのスコープ付きフラグ。 |

## Mod ごとのスロット

| Mod ID | ブロックキー | 意味 |
| --- | --- | --- |
| `characters_base` | `Characters`, `BattleSet` | パーティーのスナップショットと戦闘参加者 ID。 |
| `items_base` | `Inventory`, `Recipes`, `Storage`, `Instances` | アイテム数、習得したレシピ、保管内容、個別アイテム。解決できないデータも維持されます。 |
| `quests_base` | `Quests` | 解決できない記録を含むクエスト状態。 |
| `rpg` | `Position` | RPG マップと現在位置。 |
| `stats_base` | `Stats` | 能力値と成長状況。 |
| `equipment` | `Worn` | 装備中のアイテム。 |
| `recruiting` | `Recruits` | 勧誘メンバー一覧。 |
| `npc_barks_base` | `History` | 再生済みの環境セリフと残りの待ち時間。 |
| `map_battle` | `Encounter` | コマンド間の遭遇状態と完了した戦闘の台帳。 |
| `fog2d_base` | `RememberedScenes` | シーンごとに記憶した表示。 |
| `exploration_base` | `Exploration` | 探索済みのセル。 |

各所有者は `IModSaveable` を介して自分のスロットに書き込みます。以前 `__core__` にあったキャラクター、インベントリ、クエストには明示的な移行が必要です。`turn_battle_base` の進行中の戦闘と並行セリフの実行位置は一時状態です。

## スロットのメタデータ

`ModSlot` には検証用 `Metadata`（`ModMetadata`）と名前付きブロックの `Data`（`Dictionary<string, DataBlob>`）があります。識別情報と休眠状態はコアが設定します。Mod は `MinCoreVersion`、任意の `CustomData`、自分のブロックを設定します。

| 項目 | 型 | 意味 |
| --- | --- | --- |
| `ModId` | `string` | `IModInfo.Id` の Mod ID。 |
| `ModName` | `string` | `IModInfo.DisplayTitle` の表示名。 |
| `ModVersion` | `string` | ロード済み Mod のバージョン。通常は `manifest.json` から取得。 |
| `MinCoreVersion` | `string` | 互換性のあるコアの最小バージョン。 |
| `Dormant` | `bool` | スロットが休眠中かどうか。 |
| `DormantReason` | `string` | `NotLoaded`、`Downgrade`、`CoreTooOld`、`LoadFailed` のいずれか。 |
| `DormantSince` | `DateTime?` | 初めて休眠状態になった日付。 |
| `CustomData` | `string` | 文字列で保存される任意の JSON。 |

## バージョン付きデータブロック

`DataBlob` は `Version` とバイト列を保持します。論理ブロックごとにバージョンを付け、アクセス形式を一つに統一します。

| アクセス形式 | API |
| --- | --- |
| キーと値 | `GetInt`/`SetInt`, `GetFloat`/`SetFloat`, `GetString`/`SetString`, `GetBool`/`SetBool` |
| JSON | `ReadJson<T>()`, `WriteJson<T>(data)` |
| バイナリ | `GetBytes()`, `SetBytes(byte[])` |

```csharp
new DataBlob();                          // version=1, empty
new DataBlob(version: 2);               // version=2, empty
new DataBlob(version: 2, myObject);      // version=2, serialises myObject as JSON byte payload
new DataBlob(rawBytes);                  // version=1, stores raw bytes
```

`Payload` は `byte[]` です。`null` を代入すると空配列になります。シリアル化の前に `GetBytes()` を呼ぶとキー単位の書き込みがバイト列に反映されます。`Payload` を直接読んでも反映されません。

## セーブ一覧のプレビュー

`__core__` の `CustomData` は `CurrentSceneName`、`GameTime`、`CharacterCount` を JSON で保持します。ロード後は記録されたシーンに移動します。`RuntimeData.CurrentScene` は実行時に解決されます。`SaveService.ListSaves(gameId)` と旧 `GetSaveSlots(slotCount)` はプレビューを `SaveSlotInfo` として返します。

| 項目 | 型 | 意味 |
| --- | --- | --- |
| `FileName` | `string` | `slot_1` などの論理名とファイル識別子。 |
| `SaveTime` | `DateTime` | UTC の時刻。空スロットなら `DateTime.MinValue`。 |
| `SceneName` | `string` | プレビューのシーン名。不明時は `unknown`。 |
| `ScreenshotPath` | `string` | 任意の PNG サムネイルの Godot パス。 |
| `HasScreenshot` | `bool` | サムネイルが存在するかどうか。 |
| `IsEmpty` | `bool` | 空のプレースホルダーかどうか。 |
| `GameTime` | `long` | 分単位のゲーム内時間。 |
| `CharacterCount` | `int` | 保存時のキャラクター数。 |
| `GameId, GameName` | `string` | ゲーム ID と表示名。 |
| `Mods` | `List<SaveGameMod>` | Mod 構成の記録。 |
| `LampPercent` | `float` | 現在は固定の仮値 `0f`。 |
