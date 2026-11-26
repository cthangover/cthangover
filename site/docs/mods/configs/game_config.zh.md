# 安装默认设置 — game_config.json

`GameConfig` 读取 `res://config/game_config.json`，向 `SettingsData` 提供音频、语言和显示的初始值。设置菜单将用户更改写入 `user://settings.json`。日志记录器直接读取安装配置。

## 配置示例

```json
{
  "audio": {
    "sounds_enabled": true,
    "musics_enabled": true,
    "ambient_enabled": true,
    "sounds_volume": 100,
    "musics_volume": 15,
    "ambient_volume": 100
  },
  "language": "en-en",
  "display": {
    "window_mode": 3,
    "resolution_width": 2560,
    "resolution_height": 1440,
    "current_screen": 0,
    "vsync_enabled": false,
    "max_fps": 0
  },
  "logging": {
    "enabled": true,
    "console_enabled": true,
    "minimum_level": "Debug",
    "max_file_size_mb": 10,
    "max_files": 3
  }
}
```

## 音频

| 字段 | 含义 |
| --- | --- |
| `sounds_enabled`, `musics_enabled`, `ambient_enabled` | 音效、音乐和循环环境音的开关。 |
| `sounds_volume`, `musics_volume`, `ambient_volume` | 各通道音量为 0 到 100 的整数。随附文件为 100、15 和 100，代码默认为 100、5 和 5。 |

## 语言

`language` 为语言代码。随附文件使用 `en-en`。游戏读取主要子标签，因此 `en-en` 与 `en` 选择相同语言。当前合集的 `settings.language` 优先于保存的语言设置。不受支持的代码回退到 `ru`。

## 显示

| 字段 | 含义 |
| --- | --- |
| `window_mode` | Godot 窗口模式。`0` 窗口、`1` 最小化、`2` 最大化、`3` 全屏、`4` 独占全屏。 |
| `resolution_width`, `resolution_height` | 窗口宽高，以像素为单位。随附文件为 2560×1440，代码默认为 1920×1080。全屏使用显示器分辨率。 |
| `current_screen` | 从 0 开始的显示器索引。 |
| `vsync_enabled` | 垂直同步。 |
| `max_fps` | 帧率上限。`0` 表示不限。 |

基础视口为 1920×1024，使用 `canvas_items` 拉伸。`RenderScale3D` 可以在用户配置中覆盖。参见[显示设置](/docs/core/display-settings)。

## 日志

| 字段 | 含义 |
| --- | --- |
| `enabled` | 开启日志。有独立执行上下文的测试使用专属日志。 |
| `console_enabled` | 添加控制台输出。 |
| `minimum_level` | 最低严重程度。可用值有 `Debug`、`Message`、`Warning`、`Error`。无效值回退到 `Debug`。 |
| `enabled_categories` | 记录器读取该列表。当前未启用分类过滤。随附文件包含带 `LOG_` 的旧名称。 |
| `max_file_size_mb`, `max_files` | 轮换限制包括文件最大大小（MiB）和每个输出保留的文件总数（包括当前文件）。默认分别为 10 和 3，最小均为 1。 |

## 日志文件和分类

主日志为 `user://logs/cthangover.log`。错误也写入 `user://logs/cthangover_errors.log`。普通启动时可用 `--log-file=<path>` 修改主日志路径。测试运行器为隔离运行提供独立路径。

分类是传给 `GameLogger.Log` 的字符串，例如 `CONFIG` 配置、`MODS_COMPILE` 编译、`MODS_REGISTRY` 模组注册、`LANG` 本地化、`SCENE` 场景切换、`BATTLE` 战斗、`SAVE` 存档与读档。
