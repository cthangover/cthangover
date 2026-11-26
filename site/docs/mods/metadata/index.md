# Scene event and mod metadata

Use `[SceneEvent]` for code in a logical scene’s event chain. Use the mod manifest for identity, dependencies, libraries and UI entries.

## Scene event classes

Apply `[SceneEvent]` to a class implementing `IExecutableEvent`. The `ExecutableEvent` base in `dialog_base` already implements it. The required argument is the scene name. A class is registered with its full type name, which another event can use as `After`.

```csharp
using Cthangover.Core.Scenes;
using Cthangover.Mods.Dialog;
using Cthangover.Mods.Dialog.Executable;

namespace ExampleMod
{
    [SceneEvent("home_kitchen", Priority = 5)]
    public partial class KitchenWelcome : ExecutableEvent
    {
        protected override void CreateDialog(DialogQueue dialog)
        {
            dialog.PText("Welcome to the kitchen.");
        }
    }
}
```

Lower `Priority` runs earlier and defaults to 0. `After` names an event ID that must precede yours. `Condition` uses the scenario condition grammar. `SceneManager` composes C# events and `.scenario` files into one chain. It publishes `scene_entered` before queuing the chain. For scene exit code, subscribe to `scene_exited`.

Manifest `ui` entries mount panel or overlay scenes into named slots. Their priority orders the slot. A `scene` filter limits availability to a logical scene.

## Manifest fields and mod IDs

Use a stable lowercase `snake_case` mod `id`. Typical names are `dialog_base` for an engine, `cooking` for a mechanic, `cthangover_game` for game content, `cthangover_murakami` for a story chapter, `town_pack` for reusable content and `map_editor` for a tool. The playable game is a collection of these packages.

```json
{
  "id": "example_mod",
  "name": "Example Mod",
  "version": "0.1.0",
  "depends": ["dialog_base>=0.1.0", "cthangover_game>=0.1.0"],
  "sources": ["src/**/*.cs"],
  "categories": ["gameplay", "RPG"]
}
```

| Fields | Role |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `legacy_save_id` | Identity, display name, version, author and summary. `legacy_save_id` maps older save slot IDs. |
| `sources`, `gd_sources`, `references` | C# and GDScript source patterns, plus bundled managed assembly references. |
| `depends`, `depends_native`, `conflicts_with` | Mod dependencies, native library patterns and catalog conflict hints. |
| `test_sources`, `test_suites`, `fixture` | Test-only C# files, suites and fixtures. |
| `integrations` | Conditional virtual mods mounted with their partners. |
| `ui`, `main_menu` | In-game panels or overlays and title-screen entries. |
| `categories` | Catalog grouping and filtering. |

## Dependencies and libraries

A bare dependency ID accepts any version. Operators `>=`, `<=`, `>` and `<` compare dot-separated segments, with zero padding. `=` compares the entire version, and `^` compares the required prefix. The trailing `?` makes a partner optional when absent. When it is selected, its version is checked. Dependencies load before dependents. `conflicts_with` supplies catalog hints and leaves the selected mod set to the resolver.

`depends_native` is for native `.dll`, `.so` or `.dylib` files. The loader extracts files for the current platform to `user://mod_cache/native/` and installs a P/Invoke resolver. A mod can also ship precompiled .NET assemblies under `dll/`. The boot pipeline loads them before compiling `sources`, then uses the normal registration path. Use `references` for managed libraries shipped as source dependencies.

## Catalog categories

`categories` is an array of strings. The client trims whitespace, removes empty values and combines duplicates case-insensitively, keeping the first spelling and order. The first entry is primary. An empty array displays as `other`. Filters show categories from installed mods and catalogs.

The editor supports free-text names and a primary category selector. Save categories edits a development manifest locally. Installed packages and archives expose their categories read-only. Translate a name using `mod_category/<name>` in `locale/`. The lookup also tries lowercase, and an untranslated category is shown with the author’s spelling.

A malformed category field rejects its manifest or skips its catalog record. Keyserver input limits are 32 strings, 64 Unicode characters per string and no control characters.

- [Configuration and manifests](../configs/)
- [Load order](../load-order/)
- [UI wrappers](../wrappers/)
- [Event bus](../events/)
