# 任务

`quests_base` 提供任务日志，并记录每个任务的状态、数字阶段和标签。脚本可修改这些值，也可将它们用于条件。

## 定义和日志

在 `Kind: quest` 文件的 `Items` 中填写定义。使用稳定的 `Id`、本地化键 `Name`，以及可选的 `StatusToDescription` 对象，将阶段编号映射到描述键。示例来自 `mods/cthangover_game/quests/quests.json`。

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

将译文放在模组的 `locale/` 文件中。日志隐藏 `NotStarted` 任务，显示当前阶段，并划去之前的条目。没有描述的任务也可出现在日志中，例如 `OldHouseQuest`。

## 状态与阶段

`QuestBase.Status` 采用命名状态。`NotStarted`（`0`）表示未开始，`Progress`（`1`）表示进行中，`End`（`2`）表示完成。`quest.set_status` 读取名称时不区分大小写。阶段是 `QuestData.Status` 中独立的整数，由 `quest.set_data_status level=N` 修改。每条命令只改自己的字段。

```scenario
action quest.set_status quest_id=AwakeningQuest status=Progress
action quest.set_data_status quest_id=AwakeningQuest level=3
action quest.set_status quest_id=AwakeningQuest status=End
action quest.set_status quest_id=OldHouseQuest status=Progress
action quest.send_notification quest_id=OldHouseQuest
```

这些命令摘自 Cthangover 的序章。通知动作会显示本地化的日志更新横幅，并保留任务原有状态。

## 标签、条件与战斗

用 `quest.add_tag` 和 `quest.remove_tag` 并指定 `quest_id` 和 `tag`。日志标签的翻译键是 `{Name}/tag/{tag}`，例如 `quest/meeting/murakami/tag/wolf_battle`。

以下条件出自 `mods/cthangover_murakami/scenarios/murakami/meeting/murakami_meeting_after_battle.scenario`。它检查狼战标签是否存在，以及首领战标签是否仍未出现。

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

与 `turn_battle_base` 的任务集成会在胜利时应用 `new_tag`，前提是 `battle.init` 指定了 `quest_id`。示例同时切换到 `Battle` 以开始战斗。

## 事件和存档

| 事件 | 事件数据 |
|---|---|
| `quest_status_changed` | `quest_id`, `old_status`, `new_status` |
| `quest_tag_changed` | `quest_id`, `tag`, `added` |

状态改变时发布状态事件。`new_status` 是传给服务的原始文本，比较时可以忽略大小写。标签事件也只在标签变化时发布。尝试修改未知 ID 时会记录日志并跳过。

`quests_base` 将状态、数字阶段和标签存入 `Quests` 数据块。工厂按 ID 恢复状态，并把缺失任务保存在 `Unresolved` 中，下次存档时一同写回，方便恢复模组后继续。新游戏会重置任务。在 C# 中，如果任务可能缺失，可在直接调用 `Get(id)` 前用 `IQuestService.Exists(id)` 检查。

- [脚本条件](../scenes/scenarios/dsl/conditions/)
- [事件总线](../events/)
