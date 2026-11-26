# RPG 地图、物件与事件

`rpg` 为 `shell2d_base` 添加格子世界。用 WASD 或方向键行走，Shift 跑步，E/F 与面前的物件或事件交互。队友跟随队长，传送后会重新集合。队长的 `Charset` 提供行走图像。跨场景旅行界面见[世界地图指南](../map/)。

## 创建地图

将示例保存到 `maps/meadow.json`。在模组依赖或合集中加入 `rpg>=0.1.0`、格子地图渲染器和 `village_pack>=0.1.0`。定义同名逻辑场景 `my_meadow`，用 `switch_scene my_meadow` 进入，也可以把它设为合集入口。地图 ID 与场景名一致，且没有 `/`。

```json
{
  "Kind": "rpg_map",
  "Items": [{
    "Id": "my_meadow", "Name": "my_game/meadow/name",
    "Width": 4, "Height": 3,
    "Legend": {"g": "village_pack/ground/grass"},
    "Ground": ["gggg", "gggg", "gggg"],
    "Collision": ["....", "....", "...."],
    "Spawn": {"X": 1, "Y": 1, "Dir": "Down"}
  }]
}
```

| 字段 | 含义 |
|---|---|
| `Width`, `Height`, `TileSize`, `PatchSize`, `Zoom` | 格子尺寸、每格图像像素数（32）、表面材质块大小（128）和缩放（2）。 |
| `Legend` | 每个字符对应一个物件 ID。句点表示空格。 |
| `Ground`, `Structure` | 分别存放地表和相连区段的格子行。 |
| `Collision` | `.` 采用物件碰撞，`#` 阻挡，`o` 强制通行。 |
| `Strokes` | 在基础行之上依序应用的单元格编辑。补丁按 `Id` 合并笔划。 |
| `Spawn`, `Variant` | 初始 `X`、`Y`、`Dir` 和默认物件变体。 |
| `Ambient`, `LightMode`, `Lights` | 光照色调、`cycle`/`day`/`night` 模式，以及以格为半径的光源。 |
| `Atmosphere`, `Effects` | 地图氛围及附加配置或绘制的遮罩。 |
| `Events` | 不可见的事件矩形。详细说明见地图事件。 |
| `Encounters` | 由 `rpg__battles` 读取的可选随机战斗设置。 |

## 物件和放置项

在 `objects/` 中定义可复用的 `rpg_object`，在 `placements/` 中定义 `rpg_placement`，其 ID 为 `<map>/<local_id>`。`surface` 用 `Surface`，`segment` 用 `Segment` 连接墙或栅栏，`sprite` 用 `Parts` 和 `Footprint`，`actor` 占一格并使用 `Charset`、`Facing`、`Column` 和可选的 `Route`。

```json
{
  "Kind": "rpg_placement",
  "Items": [{
    "Id": "my_meadow/chest",
    "Object": "village_pack/chest", "X": 2, "Y": 1,
    "Interact": {"Trigger": "Use", "Commands": [
      "text \"There is a note inside.\"", "flag self.opened 1", "end"
    ]}
  }]
}
```

默认情况下地表可行走，其他形态会阻挡。`Solid` 可以覆盖默认值。`Footprint.Size` 指定宽高，`Footprint.Solid` 用 `#` 标记阻挡格。显式地图碰撞优先。`Hidden` 关闭绘制、碰撞和交互。

在 `rpg_images/` 下使用独立的 PNG。部件可设 `Id`、无扩展名的 `Image`、像素 `Crop`、格子单位的 `At` 和 `Size`、`Geometry`、投影筛选 `Only`、`DrawOrder` 和 `SortOffset`。`Anchor` 以格为单位指定排序与站立锚点。

物件可通过 `Extends` 继承另一个物件，并定义命名的 `Variants`。放置项在物件及其变体之上覆盖字段。最后一个匹配的 `States` 条目替换其指定的组件。示例中的 `self.opened` 代表 `my_meadow/chest:opened`。

`Interact` 可以同时执行 `Scenario` 与内联 `Commands`，先执行脚本。共享脚本即使以 `end` 结束，也会保留附加命令。直接传送使用包含 `Map`、`X`、`Y`、`Dir` 的 `Teleport`。

## 战斗与传送

同时选入 `rpg` 和 `turn_battle_base` 时，引擎加载 `rpg__battles`。`rpg.battle` 开始战斗，随后返回保存的地图格。胜利时把 `win_flag` 设为 `1`。放置项交互中的 `win_flag=self.won` 只标记该放置项。开始战斗后结束脚本。

```scenario
action rpg.battle enemies=rpg_wolf,rpg_slime win_flag=my_wolf_dead
end
```

地图可以用 `"Encounters": {"Steps": 48, "Groups": ["rpg_slime", "rpg_slime,rpg_slime"]}` 配置随机遭遇。步数设为 0 会禁用遭遇。传送命令由 `rpg` 提供。

```scenario
action rpg.teleport map=rpg_village x=1 y=8 dir=right
end
```

## 渲染、编辑器与存档

`tile.renderer: topdown` 使用俯视方格，`tile.renderer: isometric` 使用 2:1 菱形。加入对应的 `tile_topdown_base` 或 `tile_isometric_base`。用 `--tile-renderer=isometric` 可覆盖一次运行的设置。两种视图共用地图坐标和事件 ID。

RPG 地图编辑器支持格子、碰撞、效果遮罩、放置项、事件和从选定格开始试玩。RPG 物件编辑器编辑复用定义、部件、状态和变体，也可导入 PNG。两个编辑器都用游戏渲染器，并把对依赖模组的修改保存为选定可写模组中的补丁。

`rpg` 存档槽保存 `Position`。剧情标志（含 `self.`）在核心 `Flags` 中。更新内容时保持放置项和事件 ID 稳定。

- [场景定义](../scenes/)
- [效果](../effects/)
- [地图事件](events.md)
- [存档数据](../save/data-model.md)
- [开发工具](../editor_tools/)
