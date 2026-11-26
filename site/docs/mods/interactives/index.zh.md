# 交互物件

`interactive_base` 从 `interactives/` 及其子目录的 `.json` 读取可点击物件。每个文件有 `Items` 数组。较晚加载的模组可覆盖相同 ID 的定义。`dialog_base` 提供剧本命令和点击对话执行器。

## 项目中的示例

此定义来自 `interactive_base` 的 `interactives` 测试套件。请将自定义纹理和剧本放在所属模组。RPG 地图与放置项参见 [RPG 事件](../rpg/events.md)。

```json
{
  "Items": [{
    "id": "kitchen_lamp",
    "texture": "lamp",
    "layer": "foreground",
    "zIndex": 10,
    "hitArea": {
      "type": "rect",
      "x": 0.68,
      "y": 0.40,
      "width": 0.08,
      "height": 0.08
    },
    "highlight": {
      "color": "#FFFF0033",
      "scale": 1.1,
      "duration": 0.12
    },
    "cursor": "PointingHand",
    "actions": {
      "onClick": {
        "scenario": "scenarios/kitchen_clicked.scenario"
      },
      "onHoverEnter": "set cursor_hint Кликни_лампу",
      "onHoverLeave": "set cursor_hint \"\""
    }
  }]
}
```

## 定义字段

| 字段 | 含义 |
| --- | --- |
| `id` | 剧本命令使用的 ID。 |
| `texture` | 无扩展名的纹理键。图像铺满内容区域，物件之外应透明。 |
| `layer`, `zIndex` | `background`、`foreground`（默认）或 `ui`，层内可设置整数 `zIndex`。 |
| `enabled`, `visible` | 初始输入与可见性标志，均默认为 `true`。 |
| `cursor` | 可选 Godot 光标名，例如 `PointingHand`。 |
| `hitArea` | 下文所述的碰撞区域。省略时整个内容区域可点击。 |
| `highlight` | 可选悬停高亮。该对象内默认颜色为 `#FFFF0033`、缩放 `1.02`、时长 `0.15` 秒。 |
| `actions` | 指针动作。`onClick.scenario` 运行所属模组内的 `.scenario`。`onClick.commands` 是内联 DSL 行数组。两者都有时，运行器读取剧本后追加命令。`onHoverEnter` 和 `onHoverLeave` 是 DSL 字符串。 |

## 点击区域

坐标相对于内容区域归一化。`(0,0)` 是左上，`(1,1)` 是右下。

| 形状 | 参数 |
| --- | --- |
| `rect` | `x`、`y` 是左上角。`width` 和 `height` 默认各为 `0.1`。这是默认形状。 |
| `circle` | `x`、`y` 是圆心。`radius` 默认是较小内容尺寸的 `0.05`。 |
| `polygon` | 至少三个 `vertices`，每项含 `x` 和 `y`。 |

## 剧本命令

| 命令 | 作用 |
| --- | --- |
| `interactive_add kitchen_lamp` | 按定义 ID 创建可点击物件。 |
| `interactive_set kitchen_lamp enabled=false visible=true` | 设置 `enabled`、`visible` 或两者。 |
| `interactive_remove kitchen_lamp` | 按 ID 移除物件。 |
| `interactive_clear` | 移除所有当前交互物件。 |

请在 JSON 定义中指定图层。当前 `interactive_add` 解析器接受命名参数 `layer`，执行时使用定义中的图层。
