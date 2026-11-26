# Versioning and compatibility

## Old save formats

Loading requires the `__core__` entry in `ModData`. A legacy `SaveData` file without this slot needs a converter. The current engine also does not automatically move the old `Characters`/`BattleSet`, `Inventory`/`Recipes`, or `Quests` blocks out of `__core__`. Their owners now read separate mod slots and start from defaults if there is no data.

## How versions are compared

`VersionHelper.Compare` trims the strings, splits them at dots, and pads the shorter one with `0`. At each position it compares numbers if both parts parse as `int`, and otherwise uses `String.CompareOrdinal`. The first unequal pair decides the result. An empty version is treated as `0.0.0.0` by the comparison helper.

| Example | Result |
| --- | --- |
| `1.0` and `1.0.0` | Equal after padding. |
| `2.9` < `2.10` | Numeric comparison at the differing position. |
| `1b.2.0` | Ordinal comparison for the differing part containing a letter. |
| `v2` > `v10`, `Enigma1.5`, `alpha-1` | Ordinal comparison also applies to prefixes, codenames and labels. |

## What loads

The loader compares `ModMetadata.ModVersion` from the slot with `IModInfo.Version` from the loaded mod. A loaded mod with an unspecified version uses `0.0.0`. If the slot has no saved version, the mod version comparison is skipped.

| Condition | Outcome |
| --- | --- |
| The mod is missing or disabled. | Keep dormant as `NotLoaded`. |
| The saved mod version is newer. | Keep dormant as `Downgrade`. |
| The slot requires a newer core via `MinCoreVersion`. | Keep dormant as `CoreTooOld`. |
| The slot passes these checks. | Pass to `OnLoad`. |
| The mod rejects the data or its load handler throws. | Keep dormant as `LoadFailed`. |

A passing slot is sent to the mod, including saves from older versions. Handle any migration in `OnLoad`. Dormant slots are carried forward, can revive when the mod becomes compatible, and can be removed explicitly in the save settings. A newly added mod without restored data receives `OnJoinedExistingGame()` after its defaults are set. See [Save system](index.md).

## Renaming a mod

Keep a stable `id`. When renaming a mod, set `legacy_save_id` to the former ID in `manifest.json`. The alias applies only if that ID is absent from the loaded collection and one mod claims it. An existing slot for the current ID takes priority, even if it is dormant.

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "0.1.0",
  "legacy_save_id": "old_mod_id",
  "sources": ["src/**/*.cs"]
}
```

## Rules for mod authors

- Use a numeric release version like `0.1.0` in `manifest.json`. It flows through `ModManifest.Version` → `IModInfo.Version` → `ModMetadata.ModVersion`.
- Implement one `IModSaveable` per mod. The core fills `ModId`, `ModName` and `ModVersion`. Set `MinCoreVersion`, optional `CustomData`, and `Data`.
- Implement `bool OnLoad(ModSlot, out string)` to report a load failure explicitly. The older interface `OnLoadVoid` reports failure via an exception.
- Version `DataBlob` blocks independently, handle missing keys with defaults, and keep mod state independent of dispatch order.
