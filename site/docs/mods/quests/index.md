# Quests

`quests_base` gives the game a journal and tracks each quest’s lifecycle, numbered stage and tags. Scenarios can change these values and use them as conditions.

## Definitions and the journal

A `Kind: quest` file contains the definitions in `Items`. Use a stable `Id`, a locale key in `Name`, and an optional `StatusToDescription` object mapping stage numbers to locale keys. The example is from `mods/cthangover_game/quests/quests.json`.

```json
{
  "Kind": "quest",
  "Items": [
    {
      "Id": "AwakeningQuest",
      "Name": "quest/awakening",
      "StatusToDescription": {
        "0": "quest/awakening/0",
        "1": "quest/awakening/1",
        "2": "quest/awakening/2",
        "3": "quest/awakening/3",
        "4": "quest/awakening/4",
        "5": "quest/awakening/5"
      }
    },
    {
      "Id": "OldHouseQuest",
      "Name": "quest/old_house"
    }
  ]
}
```

Put the actual translations in the mod’s `locale/` files. The journal hides `NotStarted` quests. It presents the current stage and crosses out prior entries. A quest without descriptions, such as `OldHouseQuest` in the example, can still appear in the journal.

## Lifecycle and stage

`QuestBase.Status` uses named lifecycle values. `NotStarted` (`0`) is inactive, `Progress` (`1`) is active, and `End` (`2`) is complete. `quest.set_status` accepts those names without regard to case. Stage is a separate integer in `QuestData.Status` and is changed with `quest.set_data_status level=N`. Each command changes only its own field.

```scenario
action quest.set_status quest_id=AwakeningQuest status=Progress
action quest.set_data_status quest_id=AwakeningQuest level=3
action quest.set_status quest_id=AwakeningQuest status=End
action quest.set_status quest_id=OldHouseQuest status=Progress
action quest.send_notification quest_id=OldHouseQuest
```

These commands are excerpts from Cthangover’s prologue. The notification action shows the localized journal update banner and leaves the quest state intact.

## Tags, conditions and battles

Use `quest.add_tag` and `quest.remove_tag` with `quest_id` and `tag`. Journal stamp translations use `{Name}/tag/{tag}`, for example `quest/meeting/murakami/tag/wolf_battle`.

The following condition is used by `mods/cthangover_murakami/scenarios/murakami/meeting/murakami_meeting_after_battle.scenario`. It checks that the wolf tag exists and that the boss tag is still absent.

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

The quest integration for `turn_battle_base` applies `new_tag` on victory when `quest_id` is set on `battle.init`. In the example the scenario also switches to `Battle` to begin the fight.

## Events and saves

| Event | Payload |
|---|---|
| `quest_status_changed` | `quest_id`, `old_status`, `new_status` |
| `quest_tag_changed` | `quest_id`, `tag`, `added` |

The lifecycle event fires on a change. `new_status` is the text passed into the service, so consumers can compare it without regard to case. The tag event also fires only on a change. Unknown quest IDs in mutating actions are logged and ignored.

The `quests_base` mod saves a `Quests` blob containing lifecycle, numeric stage and tags. The factory restores state by ID. It keeps records for missing quests in `Unresolved` and writes them back on save so they can be recovered when the mod returns. Starting a new game resets quests. In C#, use `IQuestService.Exists(id)` for a check before a direct `Get(id)` that might throw.

- [Scenario conditions](../scenes/scenarios/dsl/conditions/)
- [Event bus](../events/)
