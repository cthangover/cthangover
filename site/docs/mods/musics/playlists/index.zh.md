# 播放列表 JSON 参考

音乐播放列表的配置格式。

## 完整架构

```jsonc
{
  "Scene": "scene_name",                // Scene name this playlist targets ("default" = fallback for any scene)
  "Musics": [
    {
      "MusicType": "Ambient",  // Category: Ambient (explore), Combat (battle)
      "MusicNames": ["track1", "track2"]   // Track IDs relative to music/ without extensions
    }
  ]
}
```

需要播放新曲目时，播放器会随机选择，并在有其他曲目可选时避免马上重复。播放列表没有随机顺序或淡出设置。

## 字段

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| `Scene` | `string` | 适用的场景名称。当前场景没有非空播放列表时使用 `"default"`。 |
| `MusicType` | `string` | 普通场景使用 `Ambient`，`turn_battle_base` 的 `Battle` 路由使用 `Combat`。枚举还包含 `Force`。内置路由会选择 `Ambient` 或 `Combat`。 |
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
  "name": "tavern"    // Scene ID — playlists with "Scene": "tavern" apply here
}
```

`defaultAmbient` 通过 `AudioService.PlayAmbient` 循环播放环境音效。

`music <id>` 播放一首指定曲目。

## 切换播放列表

1. `PlaylistFactory.CreatePlaylist(sceneName)` 查找该场景的曲目，找不到时用 `"default"`。自定义路由可通过 `musicScene` 指定查找名称。
2. `SceneRouteRegistry` 选择类型。`turn_battle_base` 注册 `Battle` 路由，类型为 `Combat`。返回普通场景时用 `Ambient`。
3. 如果新播放列表的同一类别中仍有当前曲目，就继续播放。战斗结束时，播放器会尝试恢复保存的背景曲目。
4. 对于同一场景和 `MusicType`，`PlaylistFactory` 最后读取的非空列表会替换之前的列表。

系统在当前类别随机选曲。

音乐类型包括 `Force`、`Combat`、`Ambient`。`MixerType` 总线包括 `Sounds`、`Musics` 和 `Ambient`，音乐使用 `Musics`。
