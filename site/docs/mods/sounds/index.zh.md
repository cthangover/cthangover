# 音效

单次播放的 `.ogg` 和 `.wav` 音效按类别放置，在剧本中用 `sound` 调用。

## 目录结构

```filestree
sounds/
├── battle/           # combat sounds
│   ├── hit.ogg
│   ├── damage.ogg
│   └── stun.ogg
├── locations/        # ambient location sounds
│   ├── door_open.ogg
│   └── fire_crackle.ogg
├── ui/               # interface feedback
│   ├── click.ogg
│   ├── hover.ogg
│   └── notification.ogg
└── record_scratch.ogg
```

## 文件格式

- 加载器依次尝试并解码 `.ogg`（Vorbis）和 `.wav`。当前 `ModConfig.Load` 读取 `config/mod_config.json` 时保留代码中的默认顺序。
- 建议长度为 0.1–5 秒。
- 音效 ID 是相对于 `sounds/` 的无扩展名路径。例如 `sounds/ui/click.ogg` → `ui/click`。

## 实例 `cthangover_game/sounds/`

```filestree
sounds/
├── record_scratch.ogg         # comedic timing effect
├── locations/
│   └── prolog/
│       ├── police.ogg
│       └── police_go_on.ogg
└── ui/
    ├── button.ogg
    ├── click.ogg
    └── new_character.ogg
```

## 实例 `card_battle/sounds/`

```filestree
sounds/
└── battle/
    ├── card_pick_1.ogg
    ├── card_pick_2.ogg
    ├── card_pick_3.ogg
    ├── card_pick_4.ogg
    ├── card_drop_1.ogg
    ├── card_physics_damage.ogg
    └── card_stun_electro.ogg
```

## 在剧本中使用

```scenario
sound ui/click
text "- ..." key=dialogue_line
sound locations/prolog/police
delay 0.5
sound ui/new_character
```

- `sound` 在 `SoundType.UI` 播放，剧本接着执行。另一条 `sound` 命令会替换该播放器正在播放的音效。
- 不同类型的声音可以同时播放。
- 每种音效类型有自己的播放器。同类型的新音效会取代当前音效。

## 从 C# 调用

`audio_base` 的 `AudioService` 实现 `Cthangover.Core.Audio.IAudioService`。

```csharp
var audio = GetNodeOrNull<AudioService>("/root/AudioService");

// Exact id
audio.PlaySound("ui/click", SoundType.UI);

// With random variations: picks "battle/card_pick_1" .. "battle/card_pick_4"
audio.PlaySound("battle/card_pick", 4, SoundType.CardAction);
```

`SoundType` 选择播放器。新的 `CardEffect` 打断同类型音效，`UI` 则独立播放。可用类型为 `Timed`、`Background`、`Foreground`、`UI`、`Notification`、`CardEffect`、`CardAction`。

### 附加接口

- `IsMusicPlaying()` 返回音乐播放器是否正在播放，供 UI 查询。
- `LinearToDb(float linear)` 通过 `20 * log10(linear)` 将 0–1 振幅转为分贝，下限为 −80 dB。
- `MixerType` 区分 `Sounds`、`Musics` 和 `Ambient` 总线。通过 `SetVolume(MixerType, float)` 和 `SetEnabled(MixerType, bool)` 控制音量与启用。

## 添加音效

1. 将 `.ogg` 或 `.wav` 放入 `sounds/{category}/`。
2. 在剧本中写 `sound category/filename`，省略扩展名。
3. 加载模组时会发现音效。

## 音效类别

可以按需使用不同的子目录。

| 类别 | 用途 |
| --- | --- |
| `battle/` | 攻击、格挡、眩晕和死亡 |
| `locations/` | 门、水、风和火 |
| `ui/` | 点击、悬停和通知 |
| `music/` | 音乐放在 `music/` 中 |

音乐放在 `music/` 下，用 `music`、`music_play` 和 `music_pause` 控制。要循环播放 `sounds/` 中的场景环境音，请在场景 JSON 中设置 `defaultAmbient`。参见[音乐与播放列表](../musics/)。
