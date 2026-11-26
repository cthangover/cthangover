# NPC 后台脚本

`npc_barks_base` 可以在 RPG 地图上同时运行多个 `.scenario` 程序。NPC 用气泡说话，玩家仍可移动。每次运行都有自己的 `DialogRuntime`、变量、等待和调试器，并使用 `dialog_base` 的解析器。

![Junior Reaper & Paper Grief 城门处的两场 NPC 对话](/img/docs/npc-concurrent.png)

## 创建对话

在合集中加入 `npc_barks_base`，放置下列角色，并将文件保存为 `scenarios/ambient/greeting.scenario`。该脚本的 ID 是 `ambient/greeting`。使用 `key=` 和模组的本地化文件翻译台词。

```scenario
scene: my_meadow
channel: ambient
actor.guard: my_meadow/guard
anchor: guard
condition: near("guard", "player", 4)
cooldown: 30
once: false
priority: 0
---
:greet
action npc.look who=guard target=player
text "Good evening." who=guard duration=3 cue=guard_greeting
end
```

| 头部字段 | 含义 |
|---|---|
| `channel: ambient` | 选择后台执行。省略时使用普通模态对话。 |
| `scene` | 逻辑场景 ID。 |
| `actor.<role>` | 必需参与者。完整放置 ID 必须以 `<scene>/` 开头。 |
| `anchor` | 默认发言者和 `self.` 作用域。省略时使用第一个声明的角色。 |
| `condition` | 启动运行前检查的条件。 |
| `cooldown` | 结束后的等待秒数，须为有限非负数，默认 30。 |
| `once` | 为 `true` 时，成功完成后不再启动，默认 `false`。 |
| `priority` | 数值较低的先检查，同值按 ID 排序。 |
| `variation` | 同一场景上的可选对话变体组。 |
| `on`, `cue`, `source_actor` | 台词触发阶段、必需信号，以及可选的发言者精确放置 ID。 |

角色必须可见、静止且可被占用。一次运行会同时保留所有参与者并暂停其路线。最多可同时运行 32 场参与者互不重叠的对话。按 E/F 与参与者互动时，会中断后台对话并将角色交给玩家。

用 `variation` 将多个文件放进同一个组。调度器打乱各个 ID，只有实际启动时才把该条目从本轮候选中移除。变体组共享冷却时间，中断时也会短暂停顿。可参考 `junior_reaper_paper_grief` 的 `market_prices`。

## 命令和条件

允许使用 `text`、`ptext`、`when`、`goto`、`delay`、`flag`、`set`、`cset`、`end` 和 `action npc.look`。台词必须等待阅读完成，`wait=false` 会被拒绝。`who=` 选择已占用的角色。`duration=` 指定正数秒，省略时估算为 2 至 8 秒。`npc.look` 让指定角色持续朝向目标。

在 RPG 地图上，`near("guard", "player", 4)` 检查距离是否在四格以内，半径必须为 0 至 1000 的整数。`visible("guard")` 检查逻辑可见性，`moving("player")` 检查移动状态，`can_hear("guard", "source")` 检查八格听觉范围。`player` 和 `source` 是保留角色。`source` 指触发反应的发言者。其他空间运行方可通过 `BarkSpatialWorld` 提供自己的几何和听觉规则。

`when` 也可以用 `wait=true` 及有限的正数 `timeout`。条件成立时跳转到箭头目标，超时时跳转到 `else=`。省略相应目标时执行下一行。普通模态对话也支持这种形式。

```scenario
when "!near(\"guard\", \"player\", 5)" wait=true timeout=8 else=still_here -> :left
:still_here
text "Still here?" who=guard
end
:left
text "There they go." who=guard
end
```

## 响应台词

台词中的 `cue=` 会发布事件。另一个脚本可监听 `speech.started` 或 `speech.finished`，还可用 `source_actor` 过滤来源。

```scenario
scene: my_meadow
channel: ambient
actor.vendor: my_meadow/vendor
on: speech.finished
cue: guard_greeting
source_actor: my_meadow/guard
condition: can_hear("vendor", "source")
cooldown: 30
---
:reply
action npc.look who=vendor target=source
text "Evening!" who=vendor duration=2
end
```

反应会在后续世界更新中处理。调度器丢弃重复、来自其他会话或超过两秒模拟时间的事件，以及深度大于八的反应链。`speech.interrupted` 是单独发布的阶段。反应触发使用上面两个阶段。

## 修补带标签的代码块

将补丁放入 `patches/scenarios/`，并声明依赖脚本所属模组。`replace` 保留指定标签并替换到下一个标签之前的正文。`remove: greet` 删除该块。`append_blocks: true` 在以 `end` 结尾的正文后添加有标签的块。编译器拒绝重复标签和指向不存在标签的跳转。

```scenario
patch_of: ambient/greeting
replace: greet
---
text "The market closes soon." who=guard duration=3
end
```

## 编辑与存档

Scenario Editor 可以验证和预览后台运行。保存后的更改用于之后启动的脚本。Scenario Studio 的 Background 标签页显示定义和运行实例。可选择实例暂停、单步、继续、推进时钟、停止或重启。断点按源文件 ID 选择，运行实例按运行 ID 选择。

![Scenario Studio 中正在运行的后台脚本](/img/docs/npc-studio.png)

阻塞式菜单会暂停模拟和台词阅读计时。编辑工具可以在不暂停的情况下观察，Studio 也可显式暂停世界。离开场景、重载世界或模组会释放角色。`npc_barks_base` 存档槽的 `History` 保存已完成 ID、冷却时间和变体状态。运行实例和台词事件是临时数据。中断的脚本不会被记为完成，剧情标志仍照常保存。
