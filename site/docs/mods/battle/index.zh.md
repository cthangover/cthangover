# 回合制战斗

`turn_battle_base` 提供战斗场景、状态效果、奖励和扩展点。战斗核心定义战斗规则。Cthangover 通过合集设置 `battle.core` 使用 `card_battle`，RPG Plus 使用 `ff_battle`。

## 开始战斗

要明确选择已加载的核心，在 `battle.init` 之前调用 `battle.set_core`。ID 区分大小写。省略时先使用 `battle.core`，再回退到最先注册的核心。要捕获当前环境作为战斗背景，请先设置背景。`scene` 是返回场景，`enemies` 是逗号分隔的角色 ID。

```scenario
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_1
switch_scene Battle
end
```

`battle.init` 保存 `BattleData` 请求。`switch_scene Battle` 加载 `scenes/battle/battle.tscn`，并调用核心的 `Init` 和 `Start`。`quest_id` 和 `new_tag` 可省略。任务集成会在胜利后添加标签。RPG 地图上的 `rpg.battle` 会处理过场和返回格。

## 战斗核心与行动

依赖 `turn_battle_base` 的 C# 模组可以实现 `IBattleCore`。程序集处理器按 `Id` 注册它。用 `Init(playerChars, enemyChars, ctx)` 准备战斗，`Start()` 启动流程，`ActionProvider` 提供核心专属执行器。

`IBattleContext` 提供 `RootNode`、`ApplyDamage`、`ScheduleAnimation`、`EndTurn` 和 `EndBattle`。通用伤害实现使用 `max(0, rawDamage - defence)`。核心可自定义回合与动画行为。`StatusEffectService.Of(character)` 返回角色的状态队列。

`IActionExecutor.ActionId` 对应行动的 ID。`ActionExecutorHub` 先查询当前核心的执行器，再查询全局注册表。`Execute(action, user, target)` 返回包含改变量和是否成功的 `ChangedAttributes`。查不到时返回 `Result = false`。GDScript 可用 `get_action_id()` 和 `execute(action, user, target)` 注册全局执行器。

## 胜利奖励

`WingroundListenerConsumer` 注册 `IWingroundListener`。胜利界面在 `OnBeforeExpAward`（发放经验前）、`OnAfterLootGenerated`（发放战利品前）和 `OnBeforeShow`（显示报告前）共享同一个 `WingroundContext`。在相应阶段调整 `PlayerExpGained` 或 `GeneratedLoot`。`DefeatedEnemies` 与 `BattleData` 提供上下文。处理器异常会记录日志。

GDScript 监听器提供 `get_winground_listener_id()`，并可实现 `on_winground_before_exp`、`on_winground_after_loot` 或 `on_winground_before_show`。桥接层传入字典。`exp_gained` 和 `generated_loot` 的改动会同步回去，`defeated_enemies` 是快照。

```gdscript
extends RefCounted

func get_winground_listener_id() -> String:
    return "my_mod.double_exp"

func on_winground_before_exp(ctx) -> void:
    for id in ctx["exp_gained"]:
        ctx["exp_gained"][id] *= 2
```

## 表现和地图战斗

x1、x4 和 x8 按钮修改 `Engine.TimeScale` 并保存战斗偏好。退出战斗后恢复 x1。核心可调度 `IBattleAnimation`，通过 `AnimationRegistry` 中的 `IBattleAnimationPlayer` 播放，并在完成回调中继续。

要在当前二维地图上进行回合制战斗，使用 `map_battle` 的 `action map_battle.start id=<encounter>`。它调用地图上定义的战斗。测试场景使用 `map_battle_practice`。

- [状态效果](../status_effects/)
- [战斗公式](../stats/)
- [RPG 地图与遭遇](../rpg/)
- [GDScript 战斗扩展](../src/gdscript/battle.md)
