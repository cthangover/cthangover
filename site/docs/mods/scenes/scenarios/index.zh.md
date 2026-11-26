# 剧本与 DSL

`.scenario` 文件包含对话、选项和游戏动作命令。要在进入场景时自动执行，请添加元数据头并用 `---` 分隔。由交互物件或 RPG 事件直接调用的脚本可以省略头部。

## 文件结构

```scenario
scene: target_scene_name
priority: 10
condition: QuestId.hasTag("tag_name")
save_allowed: true
is_one_run: false
light_use_time: true
---
# Script body starts after ---
background "path/to/bg"
text "- Hello, traveller." key=locale_key first=marao/smile
select "[What do you do?]" key=choice_key
option "Ask about the town" key=opt_1 -> :town
option "Leave" key=opt_2 -> :exit

:town
text "- The town is just down the road." key=town/directions
end

:exit
switch_scene home_outside
end
```

## `---` 前的元数据

| 字段 | 类型 | 默认值 | 含义 |
| --- | --- | --- | --- |
| `scene` | `string` | — | 目标场景 ID。将文件注册为场景事件时必填。 |
| `channel` | `string` | `dialog` | `dialog` 在主场景队列中运行，`ambient` 由 `npc_barks_base` 运行。参见[背景 NPC 剧本](background.md)。 |
| `priority` | `int` | `0` | 数值越小越早运行。所有满足条件的剧本都可以入队。 |
| `after` | `string` | — | 必须在当前事件之前运行的事件 ID。 |
| `condition` | `expression` | — | 表达式为真时运行。参见[条件](dsl/conditions/)。 |
| `save_allowed` | `bool` | `false` | 使用 `save_allowed: true` 为场景开放存档权限。当前解析器会将任何有效的布尔值视为开启。如果此剧本不应授予权限，请省略该字段。 |
| `is_one_run` | `bool` | `false` | 一次性剧本完成后记录其 ID。下次进入时跳过同一 ID。 |
| `light_use_time` | `bool` | — | 启用或停用按游戏时段变化的光照。省略则保留当前状态。 |

## 游戏内示例

### 默认厨房

```scenario
scene: home_kitchen
priority: 10
---
light_set [{"x":0.6731463,"y":0.4611617,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.13467516,"y":0.3151215,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### 安装 Cooking 模组后的厨房

```scenario
scene: home_kitchen
priority: 5
---
light_set [{"x":0.43052286,"y":0.5760054,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.103702,"y":0.26946074,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit
option "Cook" key=rooms/kitchen/opt_cook -> :cook

:exit
switch_scene home_vestibule
end

:cook
action toggle_cooking_workbench
end
```

烹饪剧本优先级为 5，在优先级为 10 的原剧本之前入队。选择离开会进入门厅并清空厨房剩余事件。如果脚本结束时没有切换场景，可以继续执行队列中的下一个事件。

### 允许存档的卧室

```scenario
scene: home_bedroom
save_allowed: true
priority: 10
---
select "Your bedroom. You can rest here." key=rooms/bedroom/prompt
option "Leave" key=rooms/bedroom/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### 一次性交互事件

此示例来自 `interactive_base` 的 `interactives` 测试套件。

```scenario
scene: interactives_test
priority: 10
is_one_run: true
---
interactive_add kitchen_lamp
end
```

灯具剧本完成后，再次进入时会跳过。

## 添加或替换剧本

剧本 ID 是不带 `.scenario` 的文件名，与子目录无关。完成记录、`after:` 和剧本工作室都使用这个 ID。

添加事件时选择独有的文件名，例如 `my_novel_town_shop`，并在 `scene:` 指定目标 ID。可以指向其他模组的场景。

替换剧本时使用相同文件名，并在 `depends` 声明原模组。依赖先加载，最后出现的同 ID 定义生效，即使它更换了目标场景。资源图谱会标记没有依赖关系的资源提供冲突。

## 构建事件队列

对 `dialog` 通道，引擎收集场景剧本和 `[SceneEvent]` 类，按 `priority` 排序，并将 `after:` 依赖放在引用事件之前。跳过已经完成的一次性事件及条件失败的候选，其余事件按顺序入队。参见[场景](../)。
