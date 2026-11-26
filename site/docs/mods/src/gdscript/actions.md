# Scenario Actions

Implement `get_name()` and `run(ctx)` in a script selected by `gd_sources`. The loader registers the action under the nonempty name returned by the script. When a scenario calls it, `run(ctx)` receives a `GDActionContext`.

## Minimal action

Save the script as `scripts/greet.gd`.

```gdscript
extends RefCounted

func get_name():
    return "my.hello"

func run(ctx):
    ctx.Log("EVENT", "Hello from GDScript!")
```

Call it from a `.scenario` file.

```scenario
action my.hello
```

## Action with parameters

```gdscript
extends RefCounted

func get_name():
    return "my.announce"

func run(ctx):
    var name = ctx.GetParam("name")
    var count = ctx.GetParam("count")
    if not name:
        name = "Unknown"
    if not count:
        count = "1"
    ctx.Log("EVENT", "Announcing: " + name + " x" + count)
```

```scenario
action my.announce name=Marao count=3
```

## Action context

| Member | Type | Description |
| --- | --- | --- |
| `GetParam(name)` | `string` | Read a scenario variable, including a parameter passed as `key=value`. Treat missing or empty values as absent. |
| `Log(category, msg)` | `void` | Write a debug-level message. |
| `LogWarning(category, msg)` | `void` | Write a warning. |
| `Quests` | `GDQuestService` | Query quests and update status, progress and tags. |
| `Character` | `GDCharacterService` | Modify the party and unlock skills. |
| `Lighting` | `GDLightingService` | Control lighting and the use of in-game time. |
| `Scene` | `GDSceneNodeService` | Instantiate and remove scene nodes. |
| `Inventory` | `GDInventoryService` | Query and change the inventory. |
| `ModRegistry` | `GDModRegistryService` | Query loaded mods. |
| `PublishEvent(key, data)` | `void` | Send an event on the global event bus. See [Events](../../events/). |

## Service methods

### GDQuestService

| Method | Description |
| --- | --- |
| `Exists(id)` | Check whether a quest is registered. |
| `SetStatus(id, status)` | Set the quest state, for example `"Progress"` or `"End"`. |
| `SetDataStatus(id, level)` | Set the numeric progress value. |
| `AddTag(id, tag)` | Add a tag for scenario conditions. |
| `RemoveTag(id, tag)` | Remove a tag. |
| `SendNotification(id)` | Show a quest update notification. |

```gdscript
func run(ctx):
    var qid = ctx.GetParam("quest_id")
    if ctx.Quests.Exists(qid):
        ctx.Quests.SetStatus(qid, "Progress")
        ctx.Quests.AddTag(qid, "started_by_gd")
        ctx.Quests.SendNotification(qid)
```

### GDCharacterService

| Method | Description |
| --- | --- |
| `AddToParty(type)` | Add a character to the player's party. |
| `SendNotification(type)` | Show a party member notification. |
| `AddSkill(id)` | Unlock a skill by ID. |

### GDLightingService

| Method | Description |
| --- | --- |
| `ClearDepthMap()` | Reset lighting depth and albedo maps. |
| `SetUseTime(useTime)` | Enable or disable time-of-day lighting. |

### GDSceneNodeService

| Method | Description |
| --- | --- |
| `Instantiate(scenePath, nodeName)` | Load a PackedScene and add a named node to the scene tree. |
| `Remove(nodeName)` | Remove and free the named node. |

### GDInventoryService

| Method | Description |
| --- | --- |
| `HasItem(id)` | Check whether the inventory contains the item. |
| `CheckCount(id)` | Return the total quantity of the item across slots. |
| `Add(id, count)` | Add items. The default count is 1. |
| `Remove(id, count)` | Remove items. Returns `true` on success. The default count is 1. |

The inventory wrapper also has `HasItemByItem(item)`, `CheckCountByItem(item)`, `AddByItem(item, count)` and `RemoveByItem(item, count)` for [GDItem](items.md) objects.

### GDModRegistryService

| Method | Description |
| --- | --- |
| `IsLoaded(modId)` | Check whether a mod is loaded. |
| `GetOrderedModIds()` | Return the mod IDs in load order. |

## Full action example

```gdscript
extends RefCounted

func get_name():
    return "my.quest_and_char"

func run(ctx):
    var quest = ctx.GetParam("quest_id")
    var hero = ctx.GetParam("hero")

    ctx.Quests.SetStatus(quest, "Progress")
    ctx.Quests.AddTag(quest, "gds_managed")
    ctx.Quests.SendNotification(quest)

    ctx.Character.AddToParty(hero)
    ctx.Character.SendNotification(hero)

    if ctx.ModRegistry.IsLoaded("cthangover_game"):
        ctx.Log("EVENT", "cthangover_game is loaded")
```
