# 游戏时间

游戏时钟推进时间，并通过 `light_use_time` 驱动昼夜光照。模组可以响应 `TimeTickEvent`。

## 时间数据

`TimeData` 根据分钟计数器计算时钟属性。日历每月 30 天，每年 12 个月，共 360 天。

| 属性 | 类型 | 含义 |
| --- | --- | --- |
| `Tick` | `long` | 从起点起经过的分钟数 |
| `Years` | `int` | 当前年份 |
| `Months` | `int` | 当前月份（0–11） |
| `Days` | `int` | 当前日期（0–29） |
| `Hours` | `int` | 当前小时（0–23） |
| `Minutes` | `int` | 当前分钟（0–59） |
| `Text` | `string` | 显示格式为 `"HH:MM"` |

### 时段属性

| 属性 | 含义 |
| --- | --- |
| `IsMorning` | 06:00 至 09:59 为真 |
| `IsDay` | 10:00 至 17:59 为真 |
| `IsEvening` | 18:00 至 21:59 为真 |
| `IsNight` | 22:00 至 05:59 为真 |
| `Phase` | `PhaseType` 时段：`Morning`、`Day`、`Evening` 或 `Night` |
| `Normalized` | 小数小时 `Hours + Minutes / 60f`，范围约 0 至 23.983，供光照着色器使用。 |

## 时段

| 时段 | 时间范围 | 含义 |
| --- | --- | --- |
| `Morning` | 06:00–09:59 | 黎明光照 |
| `Day` | 10:00–17:59 | 日间光照 |
| `Evening` | 18:00–21:59 | 黄昏光照 |
| `Night` | 22:00–05:59 | 夜间昏暗，可用灯具 |

## 推进时间

- 启用时，`TimeTickController` 使用实时定时器。
- 模组代码可以用 `GameData.Instance.Runtime.Time.SetTime(minutes)` 设置绝对分钟数。烹饪和制作面板通过 `AddTime` 按配方耗时推进时钟。
- `TimeData.AddTick()` 增加一分钟并重新计算派生属性。
- `TimeData.AddTime(years, months, days, hours, minutes)` 增加指定时长。

## 光照集成

`light_use_time` 命令和元数据字段启用随时段变化的光照。

```scenario
light_use_time true
```

着色器根据 `TimeData.Normalized` 调整场景色温和灯光强度。玩家灯具的 `LampData` 提供夜间用的光照半径和影响强度。

剧本元数据示例。

```yaml
scene: home_kitchen
priority: 10
light_use_time: true
---
# scenario body
```

## 存档

存档以 `long` 保存分钟计数器。读档时重新计算时段等派生属性。
