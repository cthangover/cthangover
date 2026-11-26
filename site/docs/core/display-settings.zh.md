# 显示设置

`GameConfig` 从 `config/game_config.json` 读取安装默认值。`SettingsData` 从 `user://settings.json` 加载设备配置。配置缺失或格式错误时，会使用默认值。保存时先完整写入临时文件，再用它替换配置文件。

| 设置 | 作用 |
|---|---|
| `WindowMode`, `CurrentScreen`, `ResolutionWidth`, `ResolutionHeight` | 选择窗口模式和显示器。宽度和高度用于窗口模式 |
| `VsyncEnabled`, `MaxFps` | 控制垂直同步和帧率上限。`MaxFps = 0` 表示不限制 |
| `RenderScale3D` | 覆盖 `Viewport.Scaling3DScale`。未指定或值为 `null` 时，使用项目设置 `rendering/scaling_3d/scale` |

`DisplaySettingsService.Apply` 应用整个设备配置，包括 3D 缩放比例。缩放会改变 3D 渲染的内部分辨率，可以减轻较慢设备的 GPU 负载。Godot 将它应用于视口的 3D 渲染。窗口大小和 2D 界面布局各有独立设置。

## 查看和修改运行中的设置

`settings.read` 返回当前进程的 `effective` 值以及用户配置中的 `profile` 值。`settings.apply` 接受 `preset: "low_power"`、`values` 或两者。`values` 中的字段覆盖预设中的相应字段。

| `values` 字段 | 有效值 |
|---|---|
| `max_fps` | 0 到 1000 的整数（含端点） |
| `vsync_enabled` | 布尔值 |
| `render_scale_3d` | 0.25 到 1.0 的数值 |

`low_power` 预设将帧率限制为 30 FPS，并将 3D 缩放比例限制为 0.75。已有的更低上限会保留。默认只修改当前运行的值。发送 `persist: true` 可同时保存到设备配置。响应包含 `restore_id`，将其传给 `settings.restore` 可撤销对应的修改。无窗口模式不支持垂直同步。

```json
{"command":"settings.apply","values":{"max_fps":30,"render_scale_3d":0.75}}
```
