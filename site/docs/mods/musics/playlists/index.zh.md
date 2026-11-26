# 播放列表 JSON 参考

音乐播放列表的配置格式。

## 完整架构

```jsonc
{
  "Scene": "scene_name",                // Scene name this playlist targets ("default" = fallback for any scene)
  "Musics": [
    {
      "MusicType": "Force | Combat | Ambient",  // Category: Ambient (explore), Combat (battle), Force (transient)
      "MusicNames": ["track1", "track2", "..."]   // Track IDs relative to music/ without extensions
    }
  ]
}
```

播放下一首时随机选择曲目。播放列表没有随机开关，淡出由代码控制。

## 字段

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| `Scene` | `string` | 适用的场景名称。当前场景没有非空播放列表时使用 `"default"`。 |
| `MusicType` | `string` | `Ambient` 用于探索，`Combat` 用于战斗，`Force` 表示临时强制播放。场景路由决定类型，战斗路由由 `turn_battle_base` 注册。普通场景使用 `Ambient`。 |
| `MusicNames` | `string[]` | 曲目 ID 相对于 `music/`，省略扩展名。加载器支持 `.ogg` 和 `.wav`。 |

## 默认播放列表示例

```jsonc
{
  "Scene": "default",               // Scene name; "default" is the fallback playlist
  "Musics": [
    {
      "MusicType": "Ambient",       // Exploration music
      "MusicNames": [
        "Abyssal Void", "Airborne Melody", "Binary Prelude",
        "Cinders of Dawn", "Melancholic Journey",
        "Nebula Pulse Echoes", "Quantum Archive", "Twilight Interlude"
      ]
    },
    {
      "MusicType": "Combat",        // Battle music — auto-switched by engine
      "MusicNames": [
        "Aura of Decay", "Circuit Dreams II", "Crimson Echoes",
        "Crimson Horizon", "Glass Symphony", "Hex Doom Cart",
        "Iron Resonance", "Iron Resonance II", "Luminous Twilight",
        "Rusty Frequencies", "Skull Resonance", "Venom's Embrace",
        "Empty Save Room"
      ]
    }
  ]
}
```

## 同一文件中的多个类别

一个文件可按 `MusicType` 定义多组曲目。

```jsonc
// music/playlists/tavern.json — applies to the scene named "tavern"
{
  "Scene": "tavern",
  "Musics": [
    { "MusicType": "Ambient", "MusicNames": ["Tavern_Day", "Tavern_Night"] },
    { "MusicType": "Combat", "MusicNames": ["Tavern_Fight_01", "Tavern_Fight_02"] }
  ]
}
```

## 场景集成

进入场景时，`PlaylistFactory.CreatePlaylist(sceneName)` 按 `Scene` 选择列表。找不到时回退到 `"default"`。

```jsonc
{
  "name": "town_tavern"    // Scene ID — playlists with "Scene": "town_tavern" apply here
}
```

`defaultAmbient` 通过 `AudioService.PlayAmbient` 循环播放环境音效。

`music <id>` 播放一首指定曲目。

## 切换播放列表

1. 进入时由 `PlaylistFactory.CreatePlaylist(sceneName)` 选择当前列表或 `"default"`。普通场景从 `Ambient` 开始。
2. `SceneRouteRegistry` 选择类型。`turn_battle_base` 注册 `Battle` 路由，类型为 `Combat`。返回普通场景时用 `Ambient`。
3. 切换场景时启用新列表，淡出由代码负责。
4. 对于同一场景和 `MusicType`，`PlaylistFactory` 最后读取的非空列表会替换之前的列表。

系统在当前类别随机选曲。

音乐类型包括 `Force`、`Combat`、`Ambient`。`MixerType` 总线包括 `Sounds`、`Musics` 和 `Ambient`，音乐使用 `Musics`。
