# 事件总线

`ModEventBus` 让已加载模组发布事件并订阅游戏状态变化。C# 使用 `ModEvent` 子类，脚本使用字符串键和字典。字符串层由 Godot 自动加载节点提供。

## C# 订阅

```csharp
using Cthangover.Core.Events;
using Cthangover.Core.Utils;

ModEventBus.Subscribe<SceneEnteredEvent>(e =>
{
    GameLogger.Log("MY_MOD", $"Entered {e.SceneName}");
}, priority: 0, modId: "my_mod");
```

调用 `ModEventBus.Subscribe<T>(handler, priority, modId)`，如需取消请保留委托。`[LifecycleEvent]` 优先级数值越小越先调用。同优先级和普通类型事件遵循订阅顺序。处理器在发布线程同步运行。异常计入 `EVENT_BUS` 日志，其余处理器继续运行。

传入模组 ID，卸载时可用 `ClearForMod(modId)` 移除订阅。程序集卸载也会移除属于该代码的类型订阅。可用 `Unsubscribe<T>(handler)` 显式取消。

## GDScript 和自定义事件

类型化 `Publish` 先调用 C#。在主线程且自动加载节点可用时，`[EventKey]` 也向字符串层发送字典。非空公开属性（含继承属性）转换成 `snake_case`。例如 `SceneName` 变为 `scene_name`。Godot 对象按引用传递。发布者设置 `SenderModId` 和 `Tick`，默认 `null` 与 `0`。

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

GDScript 的 `on_mod_event_<key>(data)` 自动订阅该键。字符串层按注册顺序调用。`ctx.PublishEvent(key, data)` 直接发给字符串订阅者。C# 可调用 `ModEventBus.Instance.Subscribe(key, callable, modId: ...)`。参见 [GDScript 生命周期](../src/gdscript/lifecycle.md)。

## 游戏系统事件

| 类型与键 | 触发时机 |
| --- | --- |
| `SceneExitedEvent`, `SceneEnteredEvent`<br>`scene_exited`, `scene_entered` | 退出或进入逻辑场景。进入事件包含 `scene_name` 和 `root`。 |
| `ShellReadyEvent`<br>`shell_ready` | 界面外壳准备就绪，包含 `root`。 |
| `BattleStartedEvent`, `BattleEndedEvent`<br>`battle_started`, `battle_ended` | `turn_battle_base` 的战斗开始与结束。结束带有 `result`，如 `victory` 或 `defeat`。 |
| `CharacterDiedEvent`, `CharactersDefeatedEvent`<br>`character_died`, `characters_defeated` | 战斗角色死亡或一组角色被击败。招募系统订阅群组事件。 |
| `QuestStatusChangedEvent`, `QuestTagChangedEvent`, `QuestDataStatusChangedEvent`, `QuestStateRestoredEvent`<br>`quest_status_changed`, `quest_tag_changed`, `quest_data_status_changed`, `quest_state_restored` | 任务状态、标签或数值进度变化。数值事件带 `old` 和 `new`。读档恢复任务后发布 `QuestStateRestoredEvent`。 |
| `FlagChangedEvent`, `InteractiveStateChangedEvent`, `MapZoneChangedEvent`<br>`flag_changed`, `interactive_state_changed`, `map_zone_changed` | 剧情标记或地图区域改变，或交互物件被移除。 |
| `ConditionStateChangedEvent`<br>`condition_state_changed` | 共享条件依赖的状态变化。通知可能在更新完成前到达，请延迟读取。 |
| `InventoryChangedEvent`, `TimeTickEvent`<br>`inventory_changed`, `time_tick` | 物品栏或游戏时间变化。 |
| `NewGameStartedEvent`<br>`new_game_started` | 开始新游戏后运行状态已重置。 |
| `DialogEndedEvent`<br>`dialog_ended` | 对话结束。有所属事件时用 `locker_id` 标识。当前 `dialog_id` 未赋值。 |
| `NotificationRequestedEvent`<br>`notification_requested` | 请求显示通知。 |
| `ModLoadedEvent`, `ModResourcesReadyEvent`<br>`mod_loaded`, `mod_resources_ready` | 模组加载或资源初始化。 |
| `ScenarioContentChangedEvent`, `ModSetReloadedEvent`<br>`scenario_content_changed`, `mod_set_reloaded` | 定义变更或模组集重载结束。根据重载重建前检查 `applied`。 |
| `BarkSpeechEvent`<br>`npc_speech` | 台词开始、结束或被中断。参见[背景 NPC 剧本](../scenes/scenarios/background.md)。 |

在 `scene_entered` 中，背景和环境音订阅者优先级为 0 和 5，`audio_base` 以 10 选择音乐，`UiHost` 以 30 处理场景绑定界面。`SceneManager` 在切换场景时构建剧本队列。`SceneComposedEvent` 报告候选处理结果。

源代码声明了 `DialogStartedEvent`、`RecruitJoinedEvent` 和 `RecruitLeftEvent`。当前引擎未发布它们。
