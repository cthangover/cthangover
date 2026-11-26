# 재생 목록 JSON 참고 자료

음악 재생 목록을 설정하는 형식입니다.

## 전체 스키마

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

다음 곡은 무작위로 선택합니다. 셔플 설정은 없으며 페이드는 코드에서 제어합니다.

## 필드

| 필드 | 형식 | 설명 |
| --- | --- | --- |
| `Scene` | `string` | 대상 씬 이름입니다. 비어 있지 않은 목록을 찾지 못하면 `"default"`를 사용합니다. |
| `MusicType` | `string` | `Ambient`는 탐험, `Combat`은 전투, `Force`는 임시 강제 재생입니다. 씬 경로가 종류를 고르고 `turn_battle_base`가 전투 경로를 등록합니다. 일반 씬은 `Ambient`를 사용합니다. |
| `MusicNames` | `string[]` | `music/` 기준 확장자 없는 트랙 ID입니다. `.ogg`, `.wav`가 지원됩니다. |

## 기본 목록 예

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

## 여러 분류

한 파일에 서로 다른 `MusicType`의 곡 목록을 지정할 수 있습니다.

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

## 씬 연동

씬 진입 시 `PlaylistFactory.CreatePlaylist(sceneName)`가 `Scene`을 비교해 목록을 선택하고 없으면 `"default"`를 사용합니다.

```jsonc
{
  "name": "town_tavern"    // Scene ID — playlists with "Scene": "town_tavern" apply here
}
```

`defaultAmbient`는 `AudioService.PlayAmbient`로 환경음을 반복 재생합니다.

시나리오의 `music <id>`는 지정한 한 곡을 재생합니다.

## 전환 과정

1. 씬에 진입하면 `PlaylistFactory.CreatePlaylist(sceneName)`가 씬의 목록이나 `"default"`를 선택합니다. 일반 씬은 `Ambient`로 시작합니다.
2. `SceneRouteRegistry`에서 종류를 선택합니다. `turn_battle_base`는 `Battle`을 `Combat`으로 등록합니다. 일반 씬으로 돌아오면 `Ambient`를 사용합니다.
3. 씬을 바꾸면 새 목록을 쓰고 페이드는 코드에서 처리합니다.
4. 같은 장면과 `MusicType`에서 `PlaylistFactory`가 마지막으로 읽은 비어 있지 않은 목록이 이전 목록을 덮어씁니다.

현재 분류에서 곡을 무작위로 고릅니다.

음악 종류는 `Force`, `Combat`, `Ambient`입니다. `MixerType` 버스는 `Sounds`, `Musics`, `Ambient`이며 음악은 `Musics`로 재생됩니다.
