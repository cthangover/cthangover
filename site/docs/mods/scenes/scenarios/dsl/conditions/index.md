# Shared scenario conditions

Use `condition:` to decide whether a scenario can start. The same expression parser handles `when`, `option … if=`, RPG object states, and map events. An empty condition passes. Syntax errors are logged and evaluate to false.

## Quest checks

`quests_base` provides quest conditions. Use the exact quest ID and member spelling. A missing quest makes the test false.

| Expression | Meaning |
| --- | --- |
| `QuestId.hasTag("tag")` | The quest has the tag. |
| `QuestId.notHasTag("tag")` | The quest exists and does not have the tag. |
| `QuestId.IsActive` | The quest state is `Progress`. |
| `QuestId.Status <op> N` | Compare the lifecycle state numerically. `NotStarted` = 0, `Progress` = 1, `End` = 2. |
| `QuestId.DataStatus <op> N` | Compare the quest's numeric progress counter. |

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks
```

The Murakami scenario below is eligible after the wolf battle and before the boss victory tag. It enters the queue in scene order with other eligible events. `priority` determines order and `after:` dependencies take precedence. See [Scenarios](../../).

## Story flags

Set a flag with `flag door open` or `ScenarioCondition.SetFlag`. Flags are saved and reset on a new game. `set` and `cset` create dialog variables, which are separate. See [Expressions](../../expressions.md).

```scenario
condition: door_unlocked == "true"
condition: counter >= 3
condition: self.done == 1
```

If both sides parse as integers, all comparison operators work. Other values support exact `==` and `!=`. A missing flag makes `!=` true and other comparisons false.

`self.done` reads the `done` flag of the active instance. For a map event the scope is `<map>/<local_id>` and its stored name is `<scope>:done`. An ambient scenario gets its scope from the anchor role. A `self.` reference outside a scope is an error. See [RPG events](../../../../rpg/events.md) and [Background scenarios](../../background.md).

## Combining conditions

Comparisons use `==`, `!=`, `>`, `>=`, `<` and `<=`. Use `true` and `false` as Boolean expressions. In order of binding strength, `!` negates, `&&` requires both sides, and `||` requires either side. Parentheses control grouping.

```scenario
condition: !AwakeningQuest.hasTag("tutorial_done") && (AwakeningQuest.hasTag("woke_up") || AwakeningQuest.hasTag("in_alley"))
condition: AwakeningQuest.Status >= 2
condition: MainQuest.DataStatus >= 10
condition: AwakeningQuest.hasTag("met_marao") && boss_battle == "done"
```

## Conditions from mods

| Expression | Owner and purpose |
| --- | --- |
| `item('money/coin') >= 5` | `items_base` counts inventory items. |
| `stat(cha) >= 5`, `stat('hero', cha) >= 5` | `stats_base` reads a stat for the player or a named character. |
| `level() >= 2`, `level('hero') >= 2` | `stats_base` checks level. |
| `archetype(warrior)`, `archetype('hero', warrior)` | `stats_base` checks class membership. |
| `equipped('classic/iron_sword')` | `equipment` checks a worn item. An optional first argument selects the character. |
| `near("guard", "player", 4)`, `can_hear("guard", "source")` | `npc_barks_base` checks distance or hearing using the ambient scenario's role bindings. |

A script with `get_condition_name()` and `evaluate(flags, args)` can register a custom name such as `gds.is_rain`. These registrations are checked ahead of the general quest parser. Arguments are passed by string index. See [GDScript conditions](../../../../src/gdscript/conditions.md).
