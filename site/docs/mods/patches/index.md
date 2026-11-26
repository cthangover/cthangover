# Entity patches

A patch changes selected fields of entities loaded through the kind-based resolver. Depend on the mod that supplies your target. For a different domain, such as inherited `.tscn` nodes, see [Scene patches](scenes.md).

## Location and format

Use `patches/<kind>.json` or `.json` files directly inside `patches/<kind>/`. The kind is the target's `Kind` in its entity file, such as `character`, `item`, `action`, `quest` or `recipe`. The directory files are read in ordinal filename order before the flat file for the same mod. The file contains `Items`, with an `Id` and properties for each edit.

`Id` matches without regard to case. `Id: "*"` applies to every entity of that kind. The example is from the `test_defaults_and_patches` fixture's `patches/character.json`.

```json
{
  "Items": [
    { "Id": "Marao", "TestPatched": 42, "TestDefault": 100 },
    { "Id": "*", "TestDefault": -20, "TestGlobalPatch": 1 }
  ]
}
```

## Order of changes

The resolver starts from the entity data. For an entity using `Extends`, it resolves and patches the parent first, then merges the fields declared by the child. After that it applies wildcard patches, then patches for the specific ID. Within each group the [mod load order](../load-order/) applies, and within a file entries run in their written order.

In the example, other characters get `TestDefault: -20` and `TestGlobalPatch: 1`. `Marao` keeps `TestGlobalPatch: 1` and gets `TestDefault: 100` and `TestPatched: 42`. A targeted patch takes precedence over a wildcard for the same field.

## Patching items

Item metadata accepts extension properties through `ItemInfo`. Custom fields can be read from `IItem.Properties`. The fixture also contains item cases like these.

```json
{
  "Items": [
    { "Id": "food/ration", "Durability": 99, "SpecialProp": true },
    { "Id": "*", "Durability": 50, "GlobalItemProp": "patched" }
  ]
}
```

## Replacing, adding and removing

Objects merge recursively. A scalar or a plain array replaces the value. Plain `null` removes a property. `$set` replaces the entire value, `$add` appends or merges by a declared identity, and `$remove` removes matching elements. `"$delete": true` removes a specifically addressed entity. See [Array operations and identity keys](arrays-and-identity.md).

`PatchResolver` applies each edit to a copy and checks that it deserializes. On failure the log identifies the mod, file, entity and JSON path. Other valid patches still apply.

## API and test fixture

`Patches.Collect(kind)` returns patches grouped by target ID. `JsonPatchMerger.Apply(JsonObject, JsonObject, Type)` edits a supplied object. `JsonPatchMerger.Merge(..., Type targetType = null)` applies wildcard and targeted edits. Use `MergeTypeMap` for the metadata of typed list identities.

The fixture is in `tests/fixtures/mods/test_defaults_and_patches/`. The runner test `property_patches` selects it and checks real merged items and characters. To select the fixture by hand, pass `--test-fixtures` and `--with-mods=test_defaults_and_patches`.

```text
dotnet run --project tests/Cthangover.TestRunner -- --test property_patches
```
