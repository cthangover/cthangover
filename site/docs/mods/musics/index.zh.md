# 音乐与播放列表

将 `.ogg`（Vorbis）或 `.wav` 音轨放入模组的 `music/` 目录。ID 相对于 `music/`，省略扩展名。例如 `music/tavern/theme.ogg` 的 ID 是 `tavern/theme`。

## 播放列表文件

在 `music/playlists/` 下新建 JSON。将 `Scene` 设为逻辑场景 ID，或使用 `default` 作为备用。按 `MusicType` 分组，将音轨 ID 填入 `MusicNames`。下面是 `music_pack` 默认列表的一部分。

```json
{
  "Scene": "default",
  "Musics": [
    { "MusicType": "Ambient", "MusicNames": ["Abyssal Void", "Airborne Melody"] },
    { "MusicType": "Combat", "MusicNames": ["Aura of Decay", "Circuit Dreams II"] }
  ]
}
```

`PlaylistFactory.CreatePlaylist(sceneName)` 在场景列表有音轨时使用它，否则使用 `default`。对于所选场景中同一 `MusicType`，最后读取的非空列表会替换之前的列表。参见[播放列表格式](playlists/)。

普通场景使用 `Ambient`。路由可通过 `SceneRouteRegistry` 选择类型。`turn_battle_base` 将 `Battle` 注册为 `Combat`。初始化其他播放列表时，播放器将先前的 `Force` 类型重置为 `Ambient`。播放器随机选曲，有其他音轨时避免立即重复。

## 剧本命令

`music <id>` 开始播放一首背景曲，保留场景当前选中的列表。`music_pause` 暂停，`music_play` 继续。示例使用 `music_pack` 的曲目。

```scenario
music "Abyssal Void"
music_pause
music_play
```

场景的 `defaultAmbient` 设置来自 `sounds/` 的独立循环音。例如 `"defaultAmbient": "locations/wind"` 由 `AudioService.PlayAmbient` 播放。音乐由场景名和路由选择。

## 音乐播放器 API `MusicPlayerBehaviour`

`Cthangover.Mods.Audio.MusicPlayerBehaviour`

| 成员 | 行为 |
| --- | --- |
| `IsCanAutoPlay` | 允许自动选曲及切换场景时播放。 |
| `EnabledAutoPlay()` | 启用自动播放，停止当前音乐，然后在可用时从头播放上一次的曲目。 |
| `DisabledAutoPlay()` | 保存当前播放位置、关闭自动播放并停止。 |
| `UpdateMusicType(scene)` | 根据场景名或 `GodotSceneType` 更新列表和类别。 |
| `PlayMusic(name[, stream][, isLooped])` | 按名称或指定 `AudioStream` 播放。当前不使用 `isLooped`。 |
| `PauseMusic()` / `StopMusic()` | 暂停或停止当前曲目。用 `PlayMusic()` 播放保留的音频流。 |
| `FadeMusic()` | 等待 1 秒，淡出 6 秒，然后停止并恢复音量。 |
| `NextSound()` | 从当前列表类别选择另一首曲目。 |

战斗结束时，播放器尝试恢复保存的背景曲。如果位置超过 0.5 秒且 `OggPacketParser` 可以裁剪 Ogg 流，就从对应位置播放。无法裁剪时会从头播放。
