# Scenario actions

`action` calls game mechanics from a scenario. Actions come from the kernel and the mods in the active collection. C# actions implement `IScenarioAction`. GDScript actions implement `get_name()` and `run(ctx)`.

## Calling an action

```scenario
action namespace.action_name param1=value1 param2=value2
```

Write `key=value` without spaces around `=`. The command writes named arguments into dialog variables, which the action reads with `GetParam`. The DSL reserves `name` and `key`, so set a dialog variable separately when an action expects a parameter with either name. The call logs missing actions and exceptions, then continues the scenario.

## Preparing a battle

```scenario
background "town/meetingmurakami/00031-3535505844"
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

These actions are supplied by `turn_battle_base`. Set the background first. `battle.set_core` selects a loaded, case-sensitive core ID such as `card_battle` or `ff_battle`. `battle.init` prepares the encounter, and `switch_scene Battle` enters it. `scene` is the return location and `enemies` lists enemy IDs separated by commas.

`quest_id` and `new_tag` are optional. With the quests integration loaded, the tag is added to the quest on victory.

## Common actions

| Action | Dialog variables | Purpose |
| --- | --- | --- |
| `party.add` | `id` | Add a character template to the party. |
| `character.send_notification` | `type` | Show a new party member notification. |
| `character.add_skill` | `skill_id` | Grant a skill and add its `GrantsAction` card to the action pool if defined. |
| `quest.set_status` | `quest_id`, `status` | Set the quest state. Use `NotStarted`, `Progress`, or `End`. Names are case-insensitive. |
| `quest.set_data_status` | `quest_id`, `level` | Set the quest's numeric progress. |
| `quest.add_tag` | `quest_id`, `tag` | Add a quest tag. |
| `quest.remove_tag` | `quest_id`, `tag` | Remove a quest tag. |
| `quest.send_notification` | `quest_id` | Show a quest update notification. |
| `scene.instantiate` | `path`, `name` | Instantiate a Godot `PackedScene` as a named node. |
| `scene.remove_object` | `name` | Remove a named node. |
| `ui.toggle_panel` | `name` | Toggle a scene `Control` by name, or a manifest `ui` entry by ID. See the Cooking example below. |
| `lighting.clear_map` | — | Clear the depth and albedo maps used by lighting. |
| `map.open_zone` / `map.close_zone` | `zone_id` | Allow or block travel to a world-map zone. |
| `map.show_zone` / `map.hide_zone` | `zone_id` | Show or hide a world-map zone. Zone overrides are saved. |

```scenario
set name cooking_workbench
action ui.toggle_panel
```

The Cooking mod also offers `action toggle_cooking_workbench` for its overlay. See the [action parameter catalog](catalog.md) for the full schema list.

## Writing an action

The assembly consumer registers C# actions automatically. An explicit integration can use `ScenarioActionFactory.Instance.RegisterAssembly(assembly, modId)`. The mod later in resolved load order wins a duplicate name, even if the other action is registered from GDScript afterward. Use your mod's prefix for new names.

`IActionContext` exposes the active game services and logging. `GetParam` returns a string, so parse numbers and check for missing inputs. Add C# source paths in `manifest.json`. For scripts, use `gd_sources` and see [GDScript action context](../../../src/gdscript/actions.md).

```csharp
using Cthangover.Core.Actions;

public class TreasureAction : IScenarioAction
{
    public string Name => "my_mod.treasure";

    public void Run(IActionContext ctx)
    {
        var itemId = ctx.GetParam("item");
        if (string.IsNullOrEmpty(itemId) ||
            !int.TryParse(ctx.GetParam("count"), out var count) || count <= 0)
            return;

        ctx.Inventory.Add(itemId, count);
    }
}
```

```scenario
action my_mod.treasure item=food/ration count=5
```
