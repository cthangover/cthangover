# Developer tools

A mod can register an editor window and expose it from the in-game Tools menu. The `dev_tools` collection groups authoring tools, and `editor_tools` is a compatibility package for the original seven. `tools_base` provides shared forms and file services. `scenario_tools_base` provides scenario files, syntax and graph models.

## Registering a tool

Implement `IToolProvider` with a unique `Id`, a localized `LocaleKey`, and `CreateWindow()` returning a Godot `Window`. Implement `IToolBoxButton` with `ToolId` matching the provider’s ID, `LocaleKey` for the menu label and `IsVisible()` to control visibility. The interface also declares `IconPath`. The current grouped Tools popup uses text entries and one shared icon.

Assembly consumers discover providers and buttons when their mod loads and remove them when it unloads. `ToolFactory.Instance.Get(id)` looks up a provider, and `GetAll()` lists them. `ToolBoxButtonFactory.GetVisible()` supplies entries, which `ToolBox` sorts by translated name. Selecting an entry opens it through `ToolWindow.ShowWindow(...)`. Manifest panels have their own toolbar buttons. Scenario Studio uses a panel.

## Tool windows and drafts

`ToolWindow` extends `Window` with a draggable title bar, resize handles, maximize and close. It supplies `CreateFillContainer()`, `CreateToolbar()`, and `CreateSidebar(...)` for layout. `SetDirty()` and `MarkClean()` maintain the unsaved indicator. On close it prompts for unsaved changes. Override `Cleanup()` to release resources when the window leaves the scene tree.

A document-aware tool can implement `IToolDraftState` to capture a JSON draft and restore it when a new window replaces it. Use the supplied cache directory for attachments and store values that do not retain live editor references. The Debug Host page describes the replacement workflow.

## Which tool to use

| Mod | Use |
|---|---|
| `scenario_editor` | Write .scenario files and graphs, edit headers and preview scenarios. Stop returns to the prior route unless the test scenario changed scenes itself. |
| `scene_editor` | Edit logical scenes, background choices, ambience and scenario bindings. |
| `scenario_studio` | Pause or step through live dialogue, use breakpoints and rollback, and edit the running scenario. The Background tab manages parallel NPC runs. |
| `scene_builder` | Inspect or edit Godot scene nodes in a live preview. |
| `light_editor`, `interactive_editor`, `map_editor` | Edit background lights, click targets and travel zones. |
| `items_editor`, `characters_editor` | Edit items and characters, including locale fields, images and gameplay data. |
| `rpg_editor`, `rpg_object_editor` | Paint RPG grids, collision and effects, place objects, author map events and play from a cell. Edit reusable parts, states and variants in the object editor. |
| `map2d_editor`, `fog2d_editor`, `map_battle_editor` | Author prepared terrain maps, fog profiles and turn-based map encounters. |
| `schema_tools` | Edit entities using loaded schemas and build checked scenario lines in the command palette. |
| `locale_editor`, `effects_editor` | Fill missing locale entries and preview atmosphere effects. |
| `catalog_export` | Build catalog metadata and installable packages. |

## Editing and saving data

Choose a writable mod, then save the entity or scene you changed. Items and Characters can edit dependency entries by writing minimal patches into the selected mod. Resetting a patched field returns it to the owner’s value. The editors preserve fields that their forms do not know and can write names in locale files. The Characters editor can append party-join commands to a shared interaction, and Items can hand off pickup placement to the RPG Map Editor if installed.

- [Create a custom tool](tutorial.md)
- [RPG maps](../rpg/)
- [Map events](../rpg/events.md)
- [Schemas](../schemas/)
- [Background scenarios](../scenes/scenarios/background.md)
- [Debug Host](../../core/debug-host.md)
