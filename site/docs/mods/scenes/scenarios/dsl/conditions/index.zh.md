# 剧本共享条件

使用 `condition:` 决定剧本能否开始。同一个解析器用于 `when`、`option … if=`、RPG 物件状态和地图事件。空条件成立。语法错误会记录日志并返回假。

## 任务检查

`quests_base` 提供任务条件。请使用准确的任务 ID 和成员名称。任务缺失时结果为假。

| 表达式 | 含义 |
| --- | --- |
| `QuestId.hasTag("tag")` | 任务具有指定标签。 |
| `QuestId.notHasTag("tag")` | 任务存在且没有指定标签。 |
| `QuestId.IsActive` | 任务状态为 `Progress`。 |
| `QuestId.Status <op> N` | 按数值比较任务状态。`NotStarted` = 0，`Progress` = 1，`End` = 2。 |
| `QuestId.DataStatus <op> N` | 比较任务的数值进度。 |

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks
```

以下村上剧本在狼战之后、首领胜利标签出现前满足条件。它与其他合格事件一起入队。`priority` 决定顺序，`after:` 将依赖事件提前。参见[剧本](../../)。

## 剧情标记

用 `flag door open` 或 `ScenarioCondition.SetFlag` 设置标记。标记随游戏保存，开始新游戏时清除。`set` 和 `cset` 使用独立的对话变量。参见[表达式](../../expressions.md)。

```scenario
condition: door_unlocked == "true"
condition: counter >= 3
condition: self.done == 1
```

若两侧都能解析为整数，可使用所有比较运算。其他值支持精确 `==` 和 `!=`。标记缺失时 `!=` 为真，其他比较为假。

`self.done` 读取当前实例的 `done` 标记。地图事件的作用域为 `<map>/<local_id>`，存储键为 `<scope>:done`。背景剧本的作用域来自锚点角色。在作用域外引用 `self.` 会报错。参见 [RPG 事件](../../../../rpg/events.md)和[背景剧本](../../background.md)。

## 组合条件

比较运算符为 `==`、`!=`、`>`、`>=`、`<` 和 `<=`。可用 `true` 和 `false` 作为布尔表达式。优先级从高到低为 `!` 取反、`&&` 两侧都成立、`||` 至少一侧成立。括号可以改变分组。

```scenario
condition: !AwakeningQuest.hasTag("tutorial_done") && (AwakeningQuest.hasTag("woke_up") || AwakeningQuest.hasTag("in_alley"))
condition: AwakeningQuest.Status >= 2
condition: MainQuest.DataStatus >= 10
condition: AwakeningQuest.hasTag("met_marao") && boss_battle == "done"
```

## 模组条件

| 表达式 | 模组和用途 |
| --- | --- |
| `item('money/coin') >= 5` | `items_base` 统计物品栏数量。 |
| `stat(cha) >= 5`, `stat('hero', cha) >= 5` | `stats_base` 读取玩家或指定角色的属性。 |
| `level() >= 2`, `level('hero') >= 2` | `stats_base` 检查等级。 |
| `archetype(warrior)`, `archetype('hero', warrior)` | `stats_base` 检查职业归属。 |
| `equipped('classic/iron_sword')` | `equipment` 检查已装备物品。可用首个可选参数选择角色。 |
| `near("guard", "player", 4)`, `can_hear("guard", "source")` | `npc_barks_base` 通过背景剧本角色检查距离或听觉。 |

实现 `get_condition_name()` 和 `evaluate(flags, args)` 的脚本可以注册 `gds.is_rain` 等自定义名称。它们优先于通用任务解析器。参数通过字符串索引传递。参见 [GDScript 条件](../../../../src/gdscript/conditions.md)。
