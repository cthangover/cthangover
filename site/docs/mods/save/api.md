# Mod save API

Implement one public `IModSaveable` class per mod in its normal sources. `ModAssemblyLoader.RegisterAssembly(assembly, modId)` invokes `ModSaveableConsumer`, which registers the handler in `ModSaveableRegistry`.

## Handler contract

```csharp
namespace ExampleMod
{
    using Cthangover.Core.Mods;
    using Cthangover.Core.Settings;

    public class CounterSave : IModSaveable
    {
        public static int Visits { get; set; }

        public void OnSave(ModSlot slot)
        {
            // ModId, ModName and ModVersion are already populated.
            slot.Data["Visits"] = new DataBlob(1, Visits);
        }

        public bool OnLoad(ModSlot slot, out string errorMessage)
        {
            errorMessage = null;
            if (slot?.Data == null || !slot.Data.TryGetValue("Visits", out var blob))
                return true;
            if (blob.Version != 1)
            {
                errorMessage = "Unsupported Visits blob version";
                return false;
            }
            Visits = blob.ReadJson<int>();
            return true;
        }

        public void OnJoinedExistingGame()
        {
            // Optional: supply starter state when no slot was restored.
        }
    }
}
```

`CollectSaveData()` fills `ModId`, `ModName` and `ModVersion` before calling `OnSave`. The handler can set `MinCoreVersion` and optional `CustomData`, and writes its payload to `Data`. For ordinary saves, a throwing `OnSave` is logged and that new slot is skipped. A reload checkpoint requiring complete state fails if a handler throws.

`DispatchLoad(modData, failedModIds)` passes compatible slots to `OnLoad`. Returning `false` or throwing preserves the original as `LoadFailed`. Other compatible slots still load. The default `OnLoad` delegates to the legacy `OnLoadVoid`, so implement at least one. Handle migrations inside the mod and keep your state independent of the handler call order.

After restoring slots, `NotifyJoined(restoredModIds)` calls `OnJoinedExistingGame()` for mods without restored data, including dormant or rejected slots. Implement the new-game reset lifecycle separately. `OnJoinedExistingGame()` does nothing by default.

## Blobs and migrations

Use `TryGetValue` for absent keys and check `blob.Version` before reading. Version each logical block independently, convert older DTOs on load and write only the current version. Return `false` with an explanation if conversion fails. Choose one access mode per blob. Assigning a complete JSON object and writing individual keys can replace each other's content.

- JSON: `new DataBlob(2, data)` and `ReadJson<T>()`.
- Key-value: `SetInt`/`GetInt`, `SetFloat`/`GetFloat`, `SetString`/`GetString`, `SetBool`/`GetBool`. After using key-value setters, call `GetBytes()` to flush the data before storing the blob in the slot.
- Binary: `new DataBlob(bytes)` or `SetBytes`/`GetBytes`.

## Save browser API

| Member of SaveService | Purpose |
| --- | --- |
| `SaveDirectory`, `Path` | Active game's Godot save directory and filesystem path. |
| `Save(fileName)`, `Load(fileName)` | Write or load a logical slot in the active game. |
| `BuildPackage(saveId)`, `ApplyPackage(package, sourceName)` | Build or restore a save package in memory. |
| `GameDirectory(gameId)` | Get a game's save directory. |
| `ListSaves(gameId)` | List all saves for a game with previews. |
| `GetSaveSlots(slotCount)` | Fill the legacy grid, including placeholders. |
| `ListGamesWithSaves()` | List games with saves. |
| `NextSlotName(gameId)` | Get the next available logical slot name. |
| `ReadPackage(gameId, fileName)` | Read a package without applying it. |
| `BackupSave(gameId, fileName)` | Make a backup of a save. |
| `CopyGameSaves(fromGameId, toGameId)` | Copy saves to another game and update the saved game identity. |
| `LastLoadDormancy` | Read the last load's slot classification. |
| `PurgeDormantData()` | Purge dormant slots from stored saves and the session. |
| `DeleteSave(fileName)` | Delete the active game's slot JSON and PNG. |

Game saves use `user://saves/<game_id>/`. Runs without a game use `user://saves/`. Game IDs and slot names are sanitized for the filesystem.

## Preview and screenshots

`RuntimeSerializer.ReadSlotPreview(metadata)` reads `CurrentSceneName`, `GameTime` and `CharacterCount` from the core slot's `CustomData`. `SaveSlotInfo` also exposes game identity and the saved mod composition. See [Data model](data-model.md).

`SaveScreenshotService.CaptureAndSave(fileName)` scales the current background texture to a 320×180 PNG next to the JSON. Without a background it uses a solid color. `LoadScreenshot(fileName)` loads from the active game, while `LoadScreenshotFromPath(path)` loads a PNG by path. Both return `null` for a missing or unreadable file.
