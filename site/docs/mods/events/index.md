# Event bus

`ModEventBus` lets loaded mods publish events and subscribe to game state changes. C# uses typed `ModEvent` subclasses. Scripts use string keys and dictionaries. The Godot autoload provides the string layer.

## C# subscriptions

```csharp
using Cthangover.Core.Events;
using Cthangover.Core.Utils;

ModEventBus.Subscribe<SceneEnteredEvent>(e =>
{
    GameLogger.Log("MY_MOD", $"Entered {e.SceneName}");
}, priority: 0, modId: "my_mod");
```

Call `ModEventBus.Subscribe<T>(handler, priority, modId)` and keep the delegate if you need to unsubscribe later. A `[LifecycleEvent]` is delivered to smaller priorities first. Equal priorities and ordinary typed events keep subscription order. Each handler runs synchronously on the publishing thread. Exceptions are logged under `EVENT_BUS` and remaining handlers continue.

Pass your mod ID to make subscriptions removable by `ClearForMod(modId)` on unload. Assembly unload also removes typed subscriptions owned by the unloaded code. Use `Unsubscribe<T>(handler)` to remove a handler explicitly.

## GDScript and custom events

A typed `Publish` calls C# subscribers first. On the main thread, with the autoload available, `[EventKey]` also sends a dictionary to the string layer. Non-null public properties, including inherited ones, are converted to `snake_case`. For example `SceneName` becomes `scene_name`; Godot objects pass through by reference. `SenderModId` and `Tick` are supplied by the publisher, with defaults `null` and `0`.

```csharp
using Cthangover.Core.Events;

[EventKey("my_mod_ready")]
public sealed class MyReadyEvent : ModEvent
{
    public string Message { get; init; }

    public static void Send(string message)
    {
        ModEventBus.Publish(new MyReadyEvent { SenderModId = "my_mod", Message = message });
    }
}
```

```gdscript
func on_mod_event_my_mod_ready(data: Dictionary) -> void:
    print(data.get("message", ""))
```

A GDScript method `on_mod_event_<key>(data)` registers automatically for that key. The string layer delivers handlers in registration order. `ctx.PublishEvent(key, data)` sends directly to string subscribers, so it does not create a typed event. C# can subscribe to a string event with `ModEventBus.Instance.Subscribe(key, callable, modId: ...)`. See [GDScript lifecycle](../src/gdscript/lifecycle.md).

## Events used by game systems

| Typed event and key | When it fires |
| --- | --- |
| `SceneExitedEvent`, `SceneEnteredEvent`<br>`scene_exited`, `scene_entered` | Leaving or entering a logical scene. Entry includes `scene_name` and `root`. |
| `ShellReadyEvent`<br>`shell_ready` | UI shell is ready, with its `root`. |
| `BattleStartedEvent`, `BattleEndedEvent`<br>`battle_started`, `battle_ended` | Battle start and end from `turn_battle_base`. The end reports `result`, such as `victory` or `defeat`. |
| `CharacterDiedEvent`, `CharactersDefeatedEvent`<br>`character_died`, `characters_defeated` | A battle character dies, or a group is defeated. Recruitment listens to the group event. |
| `QuestStatusChangedEvent`, `QuestTagChangedEvent`, `QuestDataStatusChangedEvent`, `QuestStateRestoredEvent`<br>`quest_status_changed`, `quest_tag_changed`, `quest_data_status_changed`, `quest_state_restored` | Quest state, tags or numeric progress change. The numeric event carries `old` and `new`. Restoring quest state from a save publishes `QuestStateRestoredEvent`. |
| `FlagChangedEvent`, `InteractiveStateChangedEvent`, `MapZoneChangedEvent`<br>`flag_changed`, `interactive_state_changed`, `map_zone_changed` | Story flag changes, interactive is removed, or a map zone changes. |
| `ConditionStateChangedEvent`<br>`condition_state_changed` | A state dependency of shared conditions changes. The callback can arrive before the data update is complete, so defer a re-read. |
| `InventoryChangedEvent`, `TimeTickEvent`<br>`inventory_changed`, `time_tick` | Inventory contents or in-game time changes. |
| `NewGameStartedEvent`<br>`new_game_started` | Runtime state has been reset for a new game. |
| `DialogEndedEvent`<br>`dialog_ended` | A dialogue finishes. `locker_id` identifies the owning event when present. `dialog_id` is currently unset. |
| `NotificationRequestedEvent`<br>`notification_requested` | A notification is requested. |
| `ModLoadedEvent`, `ModResourcesReadyEvent`<br>`mod_loaded`, `mod_resources_ready` | Mod load or resource initialization notification. |
| `ScenarioContentChangedEvent`, `ModSetReloadedEvent`<br>`scenario_content_changed`, `mod_set_reloaded` | Definitions have changed or a mod-set reload finished. Check `applied` before rebuilding from a reload. |
| `BarkSpeechEvent`<br>`npc_speech` | Speech starts, finishes or is interrupted. See [Background NPC scenarios](../scenes/scenarios/background.md). |

On `scene_entered`, background and ambient subscribers use priorities 0 and 5, `audio_base` selects music at 10, and `UiHost` at 30 shows or hides scene-bound UI. `SceneManager` builds the scenario event queue as part of switching scenes. `SceneComposedEvent` reports the candidate outcomes.

`DialogStartedEvent`, `RecruitJoinedEvent` and `RecruitLeftEvent` are declared in the source. The current engine does not publish them.
