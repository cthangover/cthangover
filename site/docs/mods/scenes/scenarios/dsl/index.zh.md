# 脚本 DSL 命令

脚本按顺序执行命令。加载的模组决定可用命令。`dialog_base` 提供以下命令，其他模组可以增加动作或命令，例如 `stat_checks` 的 `check`。

## 选择、标签与分支

在 `select` 后紧接 `option` 行。空行或注释会结束选择块。`key=` 提供本地化键，引号里的文字作为备用。`select` 也支持 `first=` 和 `second=` 头像。`if=` 为假时会隐藏选项。有空格时将整个 `if=...` 参数放入引号。如果所有选项都隐藏，脚本继续。

```scenario
select "What now?" key=choice/prompt
option "Go home" key=choice/home -> :home
option "Explore" key=choice/explore -> :explore
:home
switch_scene home_vestibule
end
:explore
goto target=next
:next
end
```

跳转目标使用本地 `:label`。选项依次优先采用 `-> :label`、`goto=label` 和位置参数 `:label`。`goto` 命令使用箭头或 `target=label`。`when` 检查条件，成功走箭头，失败走 `else=`。设置 `wait=true timeout=8` 时，它等待条件成立，超时后走 `else=`。`end` 结束运行。`empty` 为空操作。

## 对话与临时值

`text` 和 `ptext` 支持 `key=`、`first=character/expression`、`second=character/expression`、`hide_color=true` 和 `wait=false`。`ptext` 在运行时替换 `${var}`。`title` 显示大标题，可以用文本或 `key=`。`show_dialog` 和 `hide_dialog` 切换对话框。后台台词还支持 `who=`、`duration=`、`cue=`。

`set name value` 在当前对话保存字面值。`set name=expression`、`cset name expression` 和 `cset name=expression` 通过 `expressions_base` 计算数值。`flag name value` 保存游戏状态。物件交互或地图事件中的 `flag self.done 1` 写入该实例的作用域。剧情标志会存档，也能唤醒等待它们的脚本。

## 场景、音频与效果

| 命令 | 用途 |
|---|---|
| `background` | 使用不带扩展名的路径从 `backgrounds/` 选择图像。 |
| `background_color` | 用十六进制值或支持的颜色名称设置纯色背景。 |
| `background_show_hide` | 用 `show` 或 `hide` 淡入淡出，通过 `duration=` 设置秒数（默认 1），可选 `wait=true`。 |
| `switch_scene` | 进入逻辑场景或注册的路线，例如 `Battle`。`speed=` 默认 4，`hidden=true` 只显示背景。 |
| `foreground` | 在内容上方设置前景图。空引号清除前景。 |
| `effect` | 通过 ID 播放 `effects/` 中的场景效果。`EffectFactory` 从文件夹模组加载这些封装场景。 |
| `music`, `music_pause`, `music_play` | 选择 `playlists/tavern` 等播放列表、暂停或继续当前音乐。 |
| `sound` | 用不带扩展名的资源 ID 播放一次音效。 |
| `light_set` | 用单行 JSON 数组设置至多十个静态光源。每项可设相对于视口的 `x`、`y`、像素 `radius`、`influence` 和 `color`。无参数调用会清空。 |
| `light_use_time` | 用 `true` 或 `false` 控制时段对光照的影响。 |
| `delay` | 等待指定秒数（默认 1）。用 `hidden` 或 `hidden=true` 隐藏，或将说明作为第二参数并可选 `key=`。 |
| `animation` | 按位置参数的基础图播放，`start=` 默认 0、`count=` 默认 1，也可用 `sprites=` 指定用逗号分隔的 ID。`speed=` 默认 1，`loop=` 默认 `true`。 |

```scenario
background "prolog/villa"
background_show_hide show duration=0.5 wait=true
light_set [{"x":0.43,"y":0.58,"radius":500,"influence":1,"color":"#ffff00"}]
delay 1.5 hidden=true
```

## 交互物件和通知

`interactive_add id` 加入定义，`interactive_remove id` 移除物件，`interactive_clear` 移除全部。`interactive_set id enabled=false` 关闭点击，`interactive_set id visible=false` 隐藏。两个布尔值也接受 `true`。

`notify "文字"` 将通知加入队列。`key=` 可以提供译文。最多同时显示四条，每条显示十秒。

## 包含文件

`#` 开头的行是注释。单独一行 `---` 分隔头部和命令。新脚本可在根文件头部写 `include_syntax: explicit-v1`，在解析前用 `$include{path}` 插入片段。路径相对于当前文件，需要时会尝试 `.json` 后缀。缺失文件或循环引用会报错。旧脚本用 `${path}` 包含文件。显式写法把 `${var}` 留给运行时替换。

```scenario
scene: home_kitchen
include_syntax: explicit-v1
---
$include{common/ambience.txt}
set player_name Marao
ptext "Welcome, ${player_name}!"
end
```

- [条件](conditions/)
- [表达式](../expressions.md)
- [脚本动作](../actions/)
- [NPC 后台脚本](../background.md)
- [交互物件](../../../interactives/)
- [音效](../../../sounds/)
