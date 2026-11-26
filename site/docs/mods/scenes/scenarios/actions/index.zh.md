# 剧本动作

`action` 从剧本调用游戏机制。内核与当前合集中的模组提供动作。C# 动作实现 `IScenarioAction`，GDScript 动作实现 `get_name()` 和 `run(ctx)`。

## 调用动作

```scenario
action namespace.action_name param1=value1 param2=value2
```

使用 `key=value`，等号两侧不留空格。命令将命名参数写入对话变量，动作通过 `GetParam` 读取。DSL 保留 `name` 和 `key`，如果动作需要这些参数，请单独设置变量。找不到动作或发生异常时会记录日志，剧本继续运行。

## 准备战斗

```scenario
background "town/meetingmurakami/00031-3535505844"
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

这些动作由 `turn_battle_base` 提供。先设置背景。`battle.set_core` 按区分大小写的 ID 选择已加载的战斗核心，如 `card_battle` 或 `ff_battle`。`battle.init` 准备遭遇，`switch_scene Battle` 进入战斗。`scene` 是返回地点，`enemies` 是用逗号分隔的敌人 ID。

`quest_id` 和 `new_tag` 可省略。加载任务集成时，胜利后为该任务添加标签。

## 常用动作

| 动作 | 对话变量 | 用途 |
| --- | --- | --- |
| `party.add` | `id` | 将角色模板加入队伍。 |
| `character.send_notification` | `type` | 显示队员加入通知。 |
| `character.add_skill` | `skill_id` | 授予技能。如果定义了 `GrantsAction`，将行动卡加入行动池。 |
| `quest.set_status` | `quest_id`, `status` | 设置任务状态。使用 `NotStarted`、`Progress` 或 `End`，不区分大小写。 |
| `quest.set_data_status` | `quest_id`, `level` | 设置任务的数值进度。 |
| `quest.add_tag` | `quest_id`, `tag` | 添加任务标签。 |
| `quest.remove_tag` | `quest_id`, `tag` | 移除任务标签。 |
| `quest.send_notification` | `quest_id` | 显示任务更新通知。 |
| `scene.instantiate` | `path`, `name` | 将 Godot `PackedScene` 实例化为具名节点。 |
| `scene.remove_object` | `name` | 删除具名节点。 |
| `ui.toggle_panel` | `name` | 按名称切换场景 `Control`，或按 ID 切换清单的 `ui` 条目。见下方 Cooking 示例。 |
| `lighting.clear_map` | — | 清除光照使用的深度图与反照率图。 |
| `map.open_zone` / `map.close_zone` | `zone_id` | 开放或阻止前往世界地图区域。 |
| `map.show_zone` / `map.hide_zone` | `zone_id` | 显示或隐藏世界地图区域，区域覆盖会保存。 |

```scenario
set name cooking_workbench
action ui.toggle_panel
```

Cooking 模组还提供 `action toggle_cooking_workbench`。完整列表见[动作参数目录](catalog.md)。

## 编写动作

程序集消费者自动注册 C# 动作。需要显式集成时可调用 `ScenarioActionFactory.Instance.RegisterAssembly(assembly, modId)`。同名时，解析后的加载顺序较晚的模组生效，即使较早模组的 GDScript 动作随后才注册。新名称可使用模组前缀。

`IActionContext` 提供当前游戏服务和日志。`GetParam` 返回字符串，因此需解析数字并处理缺失参数。在 `manifest.json` 中声明 C# 源码。GDScript 使用 `gd_sources`，参见 [GDScript 动作上下文](../../../src/gdscript/actions.md)。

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
