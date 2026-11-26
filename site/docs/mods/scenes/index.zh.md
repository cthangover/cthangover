# 场景

逻辑场景将地点 ID 与默认资源和事件关联起来。`switch_scene` 命令导航至指定 ID。Godot 场景和已注册的场景路由也使用同一命令，由 `GodotSceneService` 加载。

## 场景定义

示例来自 `mods/cthangover_game/scenes/home_kitchen.json`。

```json
{
  "name": "home_kitchen",
  "defaultBackground": "home/kitchen",
  "defaultAmbient": "",
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario"
}
```

| 字段 | 含义 |
| --- | --- |
| `name` | 供 `switch_scene` 使用的唯一场景 ID。 |
| `defaultBackground` | 相对于 `backgrounds/` 的单个 ID 或 ID 数组，不带扩展名。有多个选项时，进入场景会随机选择一个。 |
| `defaultAmbient` | 相对于 `sounds/` 的循环音效 ID。空值或 `null` 会停止环境音。音乐单独选择。参见[播放列表](../musics/playlists/)。 |
| `defaultScenario` | 相对于模组根目录的 `.scenario` 路径。只有场景没有候选事件时才会使用。加载器通过模组文件提供器查找该路径。 |
| `shell` | 由模组注册的可选外壳类型，默认为 `2d`。 |
| `saveAllowed` | 设为 `true` 后，即使该地点没有允许存档的剧本，也可保存。 |

## 导航

可以直接使用 `switch_scene`，也可以从 `option` 分支跳转到它。

```scenario
switch_scene home_vestibule
end
```

```scenario
select "[Where to?]" key=home_outside/prompt
option "Enter the house" key=home_outside/opt_enter -> :enter
option "To the town" key=home_outside/opt_town -> :town

:enter
switch_scene home_vestibule
end

:town
switch_scene town_entry
end
```

## 进入场景时

对于逻辑场景，引擎为上一场景发布 `scene_exited`，清空其事件队列并收集新场景的候选事件。随后在[事件总线](../events/)上发布 `scene_entered`。订阅者应用默认背景（优先级 0）、环境音（5）和音乐（加载 `audio_base` 时，优先级 10）。

引擎合并 `dialog` 通道的 `.scenario` 文件和标记 `[SceneEvent]` 的 C# 类。事件按 `priority` 升序排列，同优先级按 ID 排列。`after:` 指向的事件排在引用它的事件之前。

已完成的一次性剧本和 `condition:` 不成立的候选会被跳过。其余事件依次入队。若首个事件切换了场景，切换时会清空队列。只有过滤前就没有候选事件时才使用 `defaultScenario`。若需要在条件不满足时执行备用事件，请增加排序靠后且条件合适的事件。

例如，`cooking` 添加优先级为 5 的厨房菜单，排在 `cthangover_game` 优先级为 10 的厨房剧本之前。选择离开后进入 `home_vestibule` 并清空剩余厨房事件。

## 添加地点

1. 创建 `scenes/{name}.json` 并加入所用的背景和声音资源。
2. 提供带 `scene: {name}` 的 `.scenario`。如果地点没有注册事件，也可用 `defaultScenario`。只有交互物件的地点可以省略两者。
3. 在已有剧本中添加 `switch_scene {name}` 命令，让玩家能够进入新地点。
4. 需要代码事件时，使用标记 `[SceneEvent]` 的 C# 类。参见[场景事件元数据](../metadata/)。
5. 要将面板或覆盖界面限定在此地点，请在 `manifest.json` 的 `ui` 条目中设置 `"scene": "{name}"`。
