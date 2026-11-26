# Turn-based battles

`turn_battle_base` provides the battle scene, status effects, rewards and extension points. A battle core supplies the combat rules. Cthangover selects `card_battle` and RPG Plus selects `ff_battle` through the collection’s `battle.core` setting.

## Starting a battle

Use `battle.set_core` before `battle.init` to choose a loaded core explicitly. The ID is case-sensitive. Without an explicit selection the registry uses `battle.core`, then the first registered core. Set the background first if you want to capture it as the battle backdrop. `scene` is the return scene and `enemies` is a comma-separated list of character IDs.

```scenario
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_1
switch_scene Battle
end
```

`battle.init` stores a `BattleData` request. `switch_scene Battle` loads `scenes/battle/battle.tscn`, which calls the core’s `Init` and `Start`. `quest_id` and `new_tag` are optional. The quests integration adds the tag after victory. On an RPG map, `rpg.battle` handles the transition and the return cell as a single action.

## Battle cores and actions

A custom C# mod that depends on `turn_battle_base` can implement `IBattleCore`. The assembly consumer registers it by `Id`. Implement `Init(playerChars, enemyChars, ctx)` for setup, `Start()` for the combat loop, and `ActionProvider` for ruleset-specific executors.

`IBattleContext` exposes `RootNode`, `ApplyDamage`, `ScheduleAnimation`, `EndTurn` and `EndBattle`. The shared damage implementation applies `max(0, rawDamage - defence)`. A core can provide its own turn and animation behavior. `StatusEffectService.Of(character)` supplies the per-character queue.

`IActionExecutor.ActionId` matches an action ID. `ActionExecutorHub` looks in the active provider first and then in the global registry. `Execute(action, user, target)` returns `ChangedAttributes` with deltas and success. A failed lookup returns `Result = false`. GDScript can register a global executor with `get_action_id()` and `execute(action, user, target)`.

## Victory rewards

`IWingroundListener` implementations are registered by `WingroundListenerConsumer`. The victory screen shares one `WingroundContext` across `OnBeforeExpAward` before awarding experience, `OnAfterLootGenerated` before granting loot, and `OnBeforeShow` before displaying the report. Change `PlayerExpGained` or `GeneratedLoot` at the relevant phase. `DefeatedEnemies` and `BattleData` provide context. Exceptions in one listener are logged.

A GDScript listener declares `get_winground_listener_id()` and can provide `on_winground_before_exp`, `on_winground_after_loot` or `on_winground_before_show`. The bridge passes a dictionary. Changes to `exp_gained` and `generated_loot` are copied back, while `defeated_enemies` is a snapshot.

```gdscript
extends RefCounted

func get_winground_listener_id() -> String:
    return "my_mod.double_exp"

func on_winground_before_exp(ctx) -> void:
    for id in ctx["exp_gained"]:
        ctx["exp_gained"][id] *= 2
```

## Presentation and map battles

The x1, x4 and x8 buttons set `Engine.TimeScale` and save the battle preference. Leaving battle restores x1 for the rest of the game. A core that schedules `IBattleAnimation` can play it through an `IBattleAnimationPlayer` in `AnimationRegistry` and advance from the completion callback.

For turn-based encounters on the current 2D map, `map_battle` supplies `action map_battle.start id=<encounter>`. It uses the authored encounter on that map. The test scene uses `map_battle_practice`.

- [Status effects](../status_effects/)
- [Battle formulas](../stats/)
- [RPG maps and encounters](../rpg/)
- [GDScript battle extensions](../src/gdscript/battle.md)
