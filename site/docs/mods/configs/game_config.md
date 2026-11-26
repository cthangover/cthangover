# Installation defaults — game_config.json

`GameConfig` reads `res://config/game_config.json`. It supplies the initial audio, language and display values for `SettingsData`. The settings menu writes per-user changes to `user://settings.json`. Logging reads the installation configuration directly.

## Example configuration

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

## Audio

| Fields | Meaning |
| --- | --- |
| `sounds_enabled`, `musics_enabled`, `ambient_enabled` | Switches for sound effects, music and looping ambient sounds. |
| `sounds_volume`, `musics_volume`, `ambient_volume` | Integer volume for each corresponding channel, from 0 to 100. The shipped values are 100, 15 and 100. The code defaults are 100, 5 and 5. |

## Language

`language` is a locale code. The shipped value is `en-en`. The game uses the primary subtag, so `en-en` and `en` select the same language. An active collection's `settings.language` takes precedence over the saved language. Unsupported codes fall back to `ru`.

## Display

| Fields | Meaning |
| --- | --- |
| `window_mode` | Godot window mode. `0` windowed, `1` minimized, `2` maximized, `3` fullscreen, `4` exclusive fullscreen. |
| `resolution_width`, `resolution_height` | Window dimensions in pixels. The shipped values are 2560×1440 and the code defaults are 1920×1080. Fullscreen uses the monitor resolution. |
| `current_screen` | Monitor index starting at 0. |
| `vsync_enabled` | Vertical synchronization. |
| `max_fps` | Frame-rate cap. `0` leaves it unlimited. |

The base viewport is 1920×1024 and uses `canvas_items` stretch. `RenderScale3D` is an optional user-profile override. See [Display settings](/docs/core/display-settings).

## Logging

| Fields | Meaning |
| --- | --- |
| `enabled` | Enables logging. Test runs with an explicit test execution context maintain their own sinks. |
| `console_enabled` | Adds console output. |
| `minimum_level` | Minimum severity. Use `Debug`, `Message`, `Warning` or `Error`. An invalid value falls back to `Debug`. |
| `enabled_categories` | The logger reads this list. Category filtering is currently disabled. Some entries in the shipped file use historical `LOG_` names. |
| `max_file_size_mb`, `max_files` | File rotation: maximum size per file in MiB and total retained files per sink, including its active file. Defaults are 10 and 3. Both have a minimum of 1. |

## Log files and categories

The main log is `user://logs/cthangover.log`. Error entries are copied to `user://logs/cthangover_errors.log`. `--log-file=<path>` changes the main path during an ordinary launch. The test runner supplies separate paths for its isolated runs.

Categories are the exact strings passed to `GameLogger.Log`. For example, `CONFIG` covers configuration, `MODS_COMPILE` compilation, `MODS_REGISTRY` discovery and mod registration, `LANG` localization, `SCENE` scene transitions, `BATTLE` battles and `SAVE` save/load.
