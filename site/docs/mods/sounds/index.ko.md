# 효과음

한 번 재생하는 `.ogg`, `.wav` 파일을 분류별로 두고 시나리오의 `sound`로 재생합니다.

## 디렉터리 구조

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

## 파일 형식

- 로더는 `.ogg`(Vorbis), `.wav` 순서로 찾아 디코딩합니다. 현재 `ModConfig.Load`는 `config/mod_config.json`을 읽을 때 코드의 기본 순서를 유지합니다.
- 효과음은 0.1~5초 정도를 권장합니다.
- ID는 `sounds/` 기준 상대 경로이며 확장자를 뺍니다. 예: `sounds/ui/click.ogg` → `ui/click`.

## 게임 예시 `cthangover_game/sounds/`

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

## 게임 예시 `card_battle/sounds/`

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

## 시나리오에서 사용

```scenario
sound ui/click
text "- ..." key=dialogue_line
sound locations/prolog/police
delay 0.5
sound ui/new_character
```

- `sound`는 `SoundType.UI`에서 재생하고 시나리오는 바로 이어집니다. 다음 `sound` 명령은 같은 플레이어에서 재생 중인 소리를 바꿉니다.
- 다른 종류의 소리는 동시에 재생할 수 있습니다.
- 종류마다 플레이어가 하나씩 있습니다. 같은 종류의 새 소리는 현재 재생 중인 것을 대체합니다.

## C#에서 사용

`audio_base`의 `AudioService`가 `Cthangover.Core.Audio.IAudioService`를 구현합니다.

```csharp
var audio = GetNodeOrNull<AudioService>("/root/AudioService");

// Exact id
audio.PlaySound("ui/click", SoundType.UI);

// With random variations: picks "battle/card_pick_1" .. "battle/card_pick_4"
audio.PlaySound("battle/card_pick", 4, SoundType.CardAction);
```

`SoundType`으로 플레이어를 선택합니다. 새 `CardEffect`는 이전 효과를 중단시키고 `UI`는 별도로 재생됩니다. 종류는 `Timed`, `Background`, `Foreground`, `UI`, `Notification`, `CardEffect`, `CardAction`입니다.

### 추가 API

- `IsMusicPlaying()`이 전용 음악 플레이어의 재생 여부를 반환하므로 UI에서 조회할 수 있습니다.
- `LinearToDb(float linear)`는 0~1 진폭을 `20 * log10(linear)`로 데시벨로 바꾸며 하한은 −80 dB입니다.
- `MixerType`은 `Sounds`, `Musics`, `Ambient` 버스를 구분합니다. `SetVolume(MixerType, float)`과 `SetEnabled(MixerType, bool)`로 볼륨과 활성 여부를 조절합니다.

## 효과음 추가

1. `.ogg` 또는 `.wav`를 `sounds/{category}/`에 넣습니다.
2. 시나리오에서 확장자 없이 `sound category/filename`을 사용합니다.
3. 모드를 로드할 때 소리를 자동으로 찾습니다.

## 효과음 분류

하위 폴더는 용도에 맞게 구성할 수 있습니다.

| 분류 | 용도 |
| --- | --- |
| `battle/` | 타격, 방어, 기절, 사망 |
| `locations/` | 문, 물, 바람과 불 |
| `ui/` | 클릭, 마우스 오버 및 알림 |
| `music/` | 음악 트랙은 `music/`에 넣습니다 |

음악은 `music/`에 두고 `music`, `music_play`, `music_pause`로 제어합니다. `sounds/`의 장소 소리를 반복 재생하려면 씬 JSON에서 `defaultAmbient`를 설정합니다. [음악과 재생 목록](../musics/)을 참고하세요.
