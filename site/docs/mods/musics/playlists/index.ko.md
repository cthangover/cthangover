# 재생 목록 JSON 참고 자료

음악 재생 목록을 설정하는 형식입니다.

## 전체 스키마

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

새 곡이 필요하면 플레이어가 무작위로 선택하며 다른 곡이 있으면 연속 재생을 피합니다. 재생 목록에는 셔플이나 페이드 설정이 없습니다.

## 필드

| 필드 | 형식 | 설명 |
| --- | --- | --- |
| `Scene` | `string` | 대상 씬 이름입니다. 비어 있지 않은 목록을 찾지 못하면 `"default"`를 사용합니다. |
| `MusicType` | `string` | 일반 씬은 `Ambient`, `turn_battle_base`의 `Battle` 경로는 `Combat`을 사용합니다. 열거형에는 `Force`도 있습니다. 기본 경로는 `Ambient` 또는 `Combat`을 선택합니다. |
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
  "name": "tavern"    // Scene ID — playlists with "Scene": "tavern" apply here
}
```

`defaultAmbient`는 `AudioService.PlayAmbient`로 환경음을 반복 재생합니다.

시나리오의 `music <id>`는 지정한 한 곡을 재생합니다.

## 전환 과정

1. `PlaylistFactory.CreatePlaylist(sceneName)`는 씬의 곡을 찾고, 곡이 없으면 `"default"`를 사용합니다. 사용자 정의 경로는 `musicScene`으로 검색할 이름을 지정할 수 있습니다.
2. `SceneRouteRegistry`에서 종류를 선택합니다. `turn_battle_base`는 `Battle`을 `Combat`으로 등록합니다. 일반 씬으로 돌아오면 `Ambient`를 사용합니다.
3. 새 재생 목록의 같은 유형에 현재 곡이 있으면 재생을 이어갑니다. 전투가 끝나면 저장해 둔 배경 음악을 복원하려고 합니다.
4. 같은 장면과 `MusicType`에서 `PlaylistFactory`가 마지막으로 읽은 비어 있지 않은 목록이 이전 목록을 덮어씁니다.

현재 분류에서 곡을 무작위로 고릅니다.

음악 종류는 `Force`, `Combat`, `Ambient`입니다. `MixerType` 버스는 `Sounds`, `Musics`, `Ambient`이며 음악은 `Musics`로 재생됩니다.
