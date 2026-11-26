# 世界地图与旅行区域

`map_base` 提供全屏地图，可从目的地进入对应场景。模组定义区域和初始状态，脚本可以随剧情推进开放、关闭、显示或隐藏它们。

## 区域文件

在模组的 `map/` 目录下新建 JSON 文件，并加入 `Items` 数组。系统按模组加载顺序读取 `map/*.json`。同一个 `ID` 采用后加载的定义。示例简化了 `mods/cthangover_game/map/map.json` 中的两个条目。

```json
{
  "Items": [
    {
      "ID": "home",
      "points": [[0.59, 0.26], [0.62, 0.24], [0.61, 0.19], [0.56, 0.20]],
      "scene": "home_outside",
      "description": "mapzone/home/info",
      "locked": false,
      "hidden": false
    },
    {
      "ID": "home_label",
      "title": "mapzone/home",
      "label_pos": [0.60, 0.15]
    }
  ]
}
```

### 字段说明

| 字段 | 含义 |
|---|---|
| `ID` | 脚本和存档使用的区域 ID。请使用大写 `ID`。 |
| `points` | 地图多边形的顶点。至少需要三个点才能绘制并点击区域。 |
| `title`, `description` | 标题与可选卡片描述的本地化键。 |
| `scene` | 目标场景 ID。空值或未知 ID 会锁定目的地。当前场景显示为玩家所在位置。 |
| `image`, `image_pos` | 可选的标记资源及其地图位置。 |
| `label_pos` | 可选的文字标签位置。指定位置且没有标记时，该区域显示为纯文字，未计入区域数量，也没有旅行卡片。 |
| `locked`, `hidden` | 初始锁定与可见状态。隐藏区域从地图和计数中移除。 |

坐标是相对于背景的 `[x, y]` 数值对，范围为 0 到 1。目的地可以只使用可点击的多边形。`MapWidget` 加载名为 `map` 的背景资源。

## 打开地图

`map_base` 清单将面板 `map` 注册到 `ModBeforeUIPanel` 并添加工具栏按钮。`UiHost` 实例化 `scenes/ui/map_widget.tscn`。工具栏按钮负责显示和隐藏地图。按 Escape、点击关闭按钮或成功传送也会关闭地图。

## 脚本动作

每个动作接受 `zone_id`。遇到未知区域时，引擎会记录警告。

| DSL | 效果 |
|---|---|
| `action map.open_zone` | 目标场景有效时开放前往该区域。 |
| `action map.close_zone` | 关闭前往该区域。 |
| `action map.show_zone` | 显示区域。 |
| `action map.hide_zone` | 隐藏区域。 |

```scenario
action map.open_zone zone_id=home
action map.show_zone zone_id=home_label
```

## 存档与编辑

`MapZoneService` 将更改后的 `open` 和 `visible` 应用到文件默认值上。有效状态变化时会发布 `MapZoneChangedEvent`，已打开的地图随即刷新。`RuntimeSerializer` 将覆盖值写入 `__core__` 的 `MapZones`。新游戏会清空覆盖值，从未被修改的区域使用 JSON 中最新的默认值。

用 `map_editor` 编辑多边形、标记和标签坐标，选择目标场景，并在游戏实际使用的地图组件中预览。保存会写入选定模组的 `map/*.json` 并刷新地图。编辑器和游戏共用 `MapZoneRules` 和 `MapZoneStyle`。

[创建自定义工具](../editor_tools/tutorial.md)
