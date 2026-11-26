# Mod manifest — manifest.json

Each mod needs a `manifest.json` at its root. The manifest describes identity, dependencies, source files, tests, integrations and entry points. Players select the mod in a game collection or with `--with-mods=my_first_mod` for one launch. Assets in conventional directories can be discovered in a mod without code.

## Minimal mod

Save this example as `mods/my_first_mod/manifest.json`.

```json
{
  "id": "my_first_mod",
  "name": "My First Mod",
  "version": "0.1.0"
}
```

## Field reference

| Field | Meaning |
| --- | --- |
| `id` | Stable ID used by dependencies and the catalog. If omitted, discovery uses the folder or archive name. |
| `name`, `author`, `description` | Display name, author credit and description. See [Localization](../locale/) for their catalog keys. |
| `version` | Release version for comparisons, save compatibility and duplicate mod selection. |
| `legacy_save_id` | Previous save owner ID for a rename. See [Save compatibility](../save/versioning.md). |
| `categories` | Array of category strings, with the primary category first. Trimming and case-insensitive deduplication preserve the spelling of the first occurrence. Empty means `other`. Translate with `mod_category/<name>`. See [Catalog](../catalog/). |
| `sources` | Patterns for Roslyn C# sources. |
| `gd_sources` | Patterns for Godot GDScript sources. See [GDScript in mods](../src/gdscript/). |
| `references` | Managed DLL references, for example `lib/*.dll`. Used by runtime compilation and generated IDE projects. The legacy `dll/` directory is still implicit. |
| `depends_native` | Patterns for native shared libraries (`.dll`, `.so`, `.dylib`), handled by `ModNativeLoader`. |
| `depends` | Dependencies by ID with an optional version comparison and optional `?` suffix. See [Load order](../load-order/). |
| `conflicts_with` | Incompatible IDs shown in mod details and catalog metadata. Runtime code does not enforce this list. |
| `ui` | Named shell entries for panels or overlays. See [UI wrappers](../wrappers/). |
| `main_menu` | Title-screen buttons that open mod scenes, collected by `MenuRegistry`. |
| `integrations` | Conditional integrations with `id`, `with` and optional `path`. See [Integrations](../src/integrations.md). |
| `test_sources` | C# test sources compiled into a separate assembly in mod-test mode. |
| `test_suites` | Opt-in virtual test mods. Each entry has `id`, optional `path` and activation prefixes in `activate`. |
| `fixture` | Limits a test fixture to explicit opt-in such as `--with-mods=<id>`. See [Testing](../testing/). |

## C# and GDScript source selection

The C# compiler searches the directories recursively. `src/*.cs` and `src/**/*.cs` both include nested `.cs` files. If the configured C# patterns match nothing, the collector falls back to scanning visible mod files. Keep test code outside the production source directories and check that the production patterns match. Omitting `sources` leaves compilation off. The GDScript collector also searches recursively for `scripts/*.gd`.

## Dependencies and scene hooks

The kernel orders a selected set by dependencies. A version constraint like `ui_base>=0.1.0` makes the dependency require that version or later. `stats_base?` is optional. Runtime C# compilation sees the declared dependency closure. Cycles are invalid. `cthangover_game` is a content mod that loads when selected or required.

For scene events, use a `.scenario` header or a C# class with `[SceneEvent]`. To subscribe to global enter and exit events, use the [event bus](../events/). To attach UI, set `scene` and `slot` in a `ui` entry. See [Scenes](../scenes/), [Scenarios](../scenes/scenarios/) and [Scene event metadata](../metadata/).

## Cooking example

This excerpt from `mods/cooking/manifest.json` shows two overlays for `home_kitchen`. The workbench is created once and starts hidden. The ration panel is created on scene entry and shown immediately.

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

## Test suites

Put a normal `manifest.json` in `test_suites/<id>/`, or in the given `path`. An activation prefix or `--with-test-suites` mounts it as `<host>__<id>`. The suite implicitly depends on its host and can declare additional dependencies. This keeps test drivers and test-only content out of ordinary runs and `--all-mods`.

For example, the `interactive_base` manifest activates its `interactives` suite with `--itest=interactives`.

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
