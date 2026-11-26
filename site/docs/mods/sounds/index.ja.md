# 効果音

単発の `.ogg` や `.wav` を用途別に置き、シナリオの `sound` で再生します。

## ディレクトリ構成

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

## ファイル形式

- ローダーは `.ogg`（Vorbis）、`.wav` の順に探してデコードします。現在の `ModConfig.Load` は `config/mod_config.json` の読み込み時もコードの既定順を使います。
- 単発の効果音には0.1～5秒程度を推奨します。
- IDは `sounds/` からの相対パスで、拡張子を省きます。例：`sounds/ui/click.ogg` → `ui/click`。

## 実例 `cthangover_game/sounds/`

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

## 実例 `card_battle/sounds/`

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

## シナリオで使う

```scenario
sound ui/click
text "- ..." key=dialogue_line
sound locations/prolog/police
delay 0.5
sound ui/new_character
```

- `sound` は `SoundType.UI` で再生し、シナリオはそのまま続きます。次の `sound` コマンドは同じプレーヤーの音を置き換えます。
- 異なる種類の音は同時に鳴らせます。
- 各種類にプレイヤーがあり、同じ種類の新しい音が再生中の音に置き換わります。

## C#から使う

`audio_base` の `AudioService` が `Cthangover.Core.Audio.IAudioService` を実装します。

```csharp
var audio = GetNodeOrNull<AudioService>("/root/AudioService");

// Exact id
audio.PlaySound("ui/click", SoundType.UI);

// With random variations: picks "battle/card_pick_1" .. "battle/card_pick_4"
audio.PlaySound("battle/card_pick", 4, SoundType.CardAction);
```

`SoundType` でプレイヤーを選びます。新しい `CardEffect` は前の音を中断し、`UI` は独立して鳴ります。種類は `Timed`、`Background`、`Foreground`、`UI`、`Notification`、`CardEffect`、`CardAction` です。

### 追加のAPI

- `IsMusicPlaying()` で専用の音楽プレイヤーが再生中かを調べられます。
- `LinearToDb(float linear)` は振幅0～1を `20 * log10(linear)` でdBに変換します。下限は−80 dBです。
- `MixerType` は `Sounds`、`Musics`、`Ambient` バスを識別します。`SetVolume(MixerType, float)` と `SetEnabled(MixerType, bool)` で各バスを調整します。

## 効果音を追加する

1. `.ogg` または `.wav` を `sounds/{category}/` に置きます。
2. シナリオで拡張子なしの `sound category/filename` を使います。
3. Modの読み込み時に効果音が見つかります。

## カテゴリ

フォルダー構成は自由に整理できます。

| カテゴリ | 用途 |
| --- | --- |
| `battle/` | 打撃、ガード、気絶、死亡 |
| `locations/` | ドア、水、風、火 |
| `ui/` | クリック、ホバー、通知 |
| `music/` | 音楽トラックは `music/` へ置きます |

曲は `music/` に置き、`music`、`music_play`、`music_pause` で操作します。`sounds/` の環境音をループするには、シーンの JSON に `defaultAmbient` を設定します。[音楽とプレイリスト](../musics/)を参照してください。
