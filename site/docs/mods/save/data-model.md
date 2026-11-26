# Save data model

## Save package

| Field | Type | Meaning |
| --- | --- | --- |
| `SaveId` | `string` | Logical save name, for example `slot_1`. |
| `Timestamp` | `DateTime` | Save time in UTC. |
| `CoreVersion` | `string` | Version of the core that wrote the save. |
| `ModData` | `Dictionary<string, ModSlot>` | Core and active mod slots, keyed by owner ID. |
| `Game` | `SaveGameInfo` | Game ID, title, version and a load-ordered list of mod IDs and versions. `null` for saves without a game. Legacy IDs are read from current manifests. |
| `Dormant` | `Dictionary<string, ModSlot>` | Preserved inactive or incompatible slots. `null` when there are no dormant slots. |

## Core slot

| Blob key | Type | Meaning |
| --- | --- | --- |
| `Time` | `long` | In-game clock in minutes. |
| `Lamp` | `Dictionary<string, float>` | `Radius` and `Influence` as floats. |
| `ActionPool` | `List<string>` | Persistent action card IDs. |
| `Skills` | `List<string>` | Unlocked skill IDs. |
| `CompletedScenarios` | `List<string>` | Completed scenario IDs. |
| `MapZones` | `MapZoneStateData` | World-map visibility and access overrides. |
| `Flags` | `Dictionary<string, string>` | Global flags and scoped flags with keys such as `<map>/<event>:<name>`. |

## Mod-owned slots

| Mod ID | Blob keys | Meaning |
| --- | --- | --- |
| `characters_base` | `Characters`, `BattleSet` | Party snapshots and combat party IDs. |
| `items_base` | `Inventory`, `Recipes`, `Storage`, `Instances` | Item counts, learned recipes, storage contents and unique item instances. Unresolved data is retained. |
| `quests_base` | `Quests` | Quest state, including unresolved entries. |
| `rpg` | `Position` | Current RPG map and position. |
| `stats_base` | `Stats` | Stats and progression. |
| `equipment` | `Worn` | Equipped items. |
| `recruiting` | `Recruits` | Recruit roster. |
| `npc_barks_base` | `History` | Ambient lines already played and remaining cooldowns. |
| `map_battle` | `Encounter` | Accepted encounter state between commands and a ledger of completed battles. |
| `fog2d_base` | `RememberedScenes` | Remembered scenery per scene. |
| `exploration_base` | `Exploration` | Explored cells. |

Every owner writes its own slot through `IModSaveable`. Legacy `__core__` character, inventory and quest data requires an explicit migration. The active encounter of `turn_battle_base` and the execution positions of concurrent speech are transient.

## Slot metadata

A `ModSlot` has `Metadata` (`ModMetadata`) for validation and `Data` (`Dictionary<string, DataBlob>`) for named blocks. The core sets the identity fields and dormancy status. The mod sets `MinCoreVersion`, optional `CustomData`, and its own data blocks.

| Field | Type | Meaning |
| --- | --- | --- |
| `ModId` | `string` | Mod ID from `IModInfo.Id`. |
| `ModName` | `string` | Display title from `IModInfo.DisplayTitle`. |
| `ModVersion` | `string` | Version of the loaded mod, normally from `manifest.json`. |
| `MinCoreVersion` | `string` | Minimum compatible core version. |
| `Dormant` | `bool` | Whether the slot is dormant. |
| `DormantReason` | `string` | `NotLoaded`, `Downgrade`, `CoreTooOld` or `LoadFailed`. |
| `DormantSince` | `DateTime?` | First date the slot went dormant. |
| `CustomData` | `string` | Optional JSON stored as a string. |

## Versioned data blocks

`DataBlob` holds a `Version` and a byte payload. Version each logical block independently and use one access mode per block.

| Access mode | API |
| --- | --- |
| Key-value | `GetInt`/`SetInt`, `GetFloat`/`SetFloat`, `GetString`/`SetString`, `GetBool`/`SetBool` |
| JSON | `ReadJson<T>()`, `WriteJson<T>(data)` |
| Binary | `GetBytes()`, `SetBytes(byte[])` |

```csharp
new DataBlob();                          // version=1, empty
new DataBlob(version: 2);               // version=2, empty
new DataBlob(version: 2, myObject);      // version=2, serialises myObject as JSON byte payload
new DataBlob(rawBytes);                  // version=1, stores raw bytes
```

`Payload` is a `byte[]`. Assigning `null` results in an empty array. Call `GetBytes()` to flush any pending key-value writes before serialization. Reading `Payload` directly skips this step.

## Save browser preview

`__core__` stores `CurrentSceneName`, `GameTime`, and `CharacterCount` as JSON in `CustomData`. The game uses the recorded scene to navigate after loading. `RuntimeData.CurrentScene` is resolved at runtime. `SaveService.ListSaves(gameId)` and the legacy `GetSaveSlots(slotCount)` expose the preview as `SaveSlotInfo`.

| Field | Type | Meaning |
| --- | --- | --- |
| `FileName` | `string` | Logical slot name and file identifier, for example `slot_1`. |
| `SaveTime` | `DateTime` | UTC timestamp, or `DateTime.MinValue` for an empty slot. |
| `SceneName` | `string` | Scene from the preview, with `unknown` as a fallback. |
| `ScreenshotPath` | `string` | Godot path to the optional PNG thumbnail. |
| `HasScreenshot` | `bool` | Whether the thumbnail exists. |
| `IsEmpty` | `bool` | Whether this is an empty placeholder. |
| `GameTime` | `long` | In-game time in minutes. |
| `CharacterCount` | `int` | Saved number of characters. |
| `GameId, GameName` | `string` | Game ID and display name. |
| `Mods` | `List<SaveGameMod>` | Mod composition snapshot. |
| `LampPercent` | `float` | Currently `0f` as a placeholder. |
