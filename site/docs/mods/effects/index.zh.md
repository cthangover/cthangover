# 特效与环境配置

`effects_base` 提供场景特效和持续的环境效果。剧本命令 `effect <id>` 从 `effects/` 中加载特效场景。环境效果使用含发射器数据的 `atmosphere` 实体，可覆盖整张地图，也可只覆盖绘制的格子。

## 配置示例

```json
{
  "Kind": "atmosphere",
  "Items": [{
    "Id": "my_game/ash", "Name": "my_game/ash/name",
    "Emitters": [{
      "Type": "particles", "Shape": "flake", "Count": 80,
      "Color": "#a0a0a070", "Velocity": [0.1, 0.02, -0.4],
      "Height": [0.1, 5], "Size": [0.5, 1.2], "Sway": 0.2, "Seed": 17
    }]
  }]
}
```

将配置放在 `atmospheres/` 中。地图的 `Atmosphere` 选择全图配置。`Effects` 列表添加额外配置，可选用 `Cells` 遮罩。RPG 地图编辑器的“特效”工具绘制和擦除遮罩。特效编辑器调整参数，也能打开地图编辑器并选中该配置。删除最后一个格子会删除对应放置项。v2 模型支持遮罩。

`particles` 支持 `flake`、`leaf`、`glow`、`dust` 和 `streak`。`Velocity` 是每秒的 XYZ 世界单位，Z 轴正方向向上。`Height` 为世界单位范围，`Size` 为像素半径范围。`Pulse` 改变周期性淡化，`Trail` 控制拖尾时长。每个发射器允许 0 到 512 个粒子，每个配置最多 2048 个。`ripples` 在指定 `Region` 中绘制投影圆环。格子地图提供 `water`。区域不存在时不绘制。视觉特效的随机数独立于玩法。

## 扩展与运行

在依赖 `effects_base` 的模组中实现 `IAtmosphereEmitterFactory`。`Id` 对应 JSON 的 `Type`。`Create` 接收 `AtmosphereEmitterInfo`（含自定义 `ExtraFields`），返回 `IAtmosphereEmitter`。`Advance` 每帧更新一次。`Draw` 通过上下文的投影绘制。`Dispose` 释放自有资源。模组加载流程负责注册或移除工厂，并报告重复或未知的类型及无效范围。

在 RPG 地图外使用 `AtmosphereView`。调用 `Configure(profileId, context)`，提供边界与 `Func<Vector3, Vector2>` 投影，然后每帧调用 `Advance(delta)`。手动销毁前调用 `Release()`。离开场景树也会释放资源。环境系统可独立于 RPG 使用。离开场景、切换渲染器或更改配置时会释放发射器资源。兼容的几何变化会保留动画状态。

实现见 `mods/effects_base/src/Atmosphere/`、`mods/effects_editor/`、环境配置架构和 `mods/rpg/src/Model/RpgMap.cs`。
