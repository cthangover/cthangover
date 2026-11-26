# UI panels, overlays and templates

Declare UI in the `ui` array in `manifest.json`. `UiHost` builds a `.tscn` whose root is a `Control`. A `panel` has a toolbar button. An `overlay` can appear on scene entry or be shown by code or an action.

## Panel and overlay examples

The panel below is from `mods/map_base/manifest.json`. The button uses a UI icon and a localized tooltip. See [Map and travel zones](../map/).

```json
{
  "ui": [
    {
      "id": "map",
      "kind": "panel",
      "slot": "ModBeforeUIPanel",
      "scene_path": "scenes/ui/map_widget.tscn",
      "button": {
        "icon": "map",
        "locale": "ui/map/title",
        "index": 10
      },
      "priority": 10
    }
  ]
}
```

These overlays are from `mods/cooking/manifest.json`. The workbench is cached on first use and starts hidden. The rations display opens on entering the kitchen and is destroyed when leaving.

```json
{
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

## Entry fields

| Field | Meaning |
| --- | --- |
| `id` | Use a unique ID across the active collection. The host uses it for lookup and caching. |
| `kind` | `panel` for a toolbar button or `overlay` for an element without one. |
| `scene` | Optional logical scene ID. A bound element is available in that scene and hidden or freed on exit. |
| `slot` | Anchor name, required in the manifest. Transient overlays are parented to this node. Panels and `once` overlays use a persistent host layer. |
| `scene_path` | Mod-relative path to a `.tscn` with a `Control` root. See [Runtime TSCN scenes](../scenes/tscn-runtime/). |
| `once` | Keep an overlay instance in the current host. With `false`, a scene-bound overlay is freed on exit. Panels always have `once` behavior. |
| `show_on_start` | Show an overlay on scene entry, or when the shell is ready if it has no scene binding. |
| `priority` | Registry order within the mod. The default is 10, with ID as the tie breaker. |
| `button` | Required for panels and forbidden for overlays. Provide `icon`, `locale` and optionally `index`. Toolbar items sort by index, mod order, then ID. |

`UiRegistry` logs and skips invalid declarations. To toggle `cooking_workbench` from a scenario, set the `name` dialog variable first. See [Scenario actions](../scenes/scenarios/actions/).

```scenario
set name cooking_workbench
action ui.toggle_panel
```

## Scene hooks

Add a `.scenario` or a `[SceneEvent]` C# class for the scene's event queue. Subscribe to the [event bus](../events/) for scene lifecycle notifications. See [Scenes](../scenes/) and [Scene event metadata](../metadata/).

## Legacy `.wrappertmpl` files

`WrapperTemplateResolver` recursively reads `wrappers/` in loaded mods. `WrapperTemplates.Collect()` returns records with `ModId`, basename `Name`, and raw `Content`. A mod can consume the records explicitly. The engine no longer binds them to scenes through the old manifest `subscriptions` field.

## Building a widget in C#

Inherit from `Cthangover.Mods.Interface.Base.Lists.ModWidget` in `ui_base` and override `Construct()`. `UiHost` calls `EnsureConstructed()` for an `IUiLazyConstruct`. When creating the control yourself, call it once before showing it. Its construction is guarded against repeat calls, and `Destruct()` runs on tree exit if constructed.

```csharp
using Cthangover.Mods.Interface.Base.Lists;
using Godot;

public partial class MyPanel : ModWidget
{
    protected override void Construct()
    {
        AddChild(new Label { Text = "Hello from mod!" });
    }
}
```
