# 음악과 재생 목록

`.ogg`(Vorbis) 또는 `.wav` 트랙을 모드의 `music/`에 넣습니다. ID는 `music/` 기준 상대 경로에서 확장자를 뺀 값입니다. 예를 들어 `music/tavern/theme.ogg`의 ID는 `tavern/theme`입니다.

## 재생 목록 파일

`music/playlists/`에 JSON을 추가하세요. `Scene`에는 논리 장면 ID 또는 예비 목록용 `default`를 지정합니다. `MusicType`별로 `MusicNames`에 트랙 ID를 넣습니다. 아래는 `music_pack` 기본 목록 일부입니다.

```json
{
  "Scene": "default",
  "Musics": [
    { "MusicType": "Ambient", "MusicNames": ["Abyssal Void", "Airborne Melody"] },
    { "MusicType": "Combat", "MusicNames": ["Aura of Decay", "Circuit Dreams II"] }
  ]
}
```

`PlaylistFactory.CreatePlaylist(sceneName)`는 트랙이 있을 때 해당 장면의 목록을 쓰고, 없으면 `default`를 사용합니다. 선택한 장면의 같은 `MusicType`에 대해서는 마지막으로 읽은 비어 있지 않은 목록이 이전 목록을 덮어씁니다. [재생 목록 형식](playlists/)을 참조하세요.

일반 장면은 `Ambient`를 사용합니다. 경로는 `SceneRouteRegistry`로 다른 타입을 고를 수 있습니다. `turn_battle_base`는 `Battle`에 `Combat`을 등록합니다. 다른 목록을 초기화할 때 이전 `Force` 타입을 `Ambient`로 되돌립니다. 무작위로 트랙을 고르며 다른 곡이 있으면 같은 곡을 바로 반복하지 않습니다.

## 시나리오 명령

`music <id>`로 배경 트랙 하나를 재생합니다. 장면의 목록 선택은 유지됩니다. `music_pause`는 일시 정지, `music_play`는 재개입니다. 예제는 `music_pack`의 트랙을 사용합니다.

```scenario
music "Abyssal Void"
music_pause
music_play
```

장면의 `defaultAmbient`는 `sounds/`에서 별도의 반복 소리를 선택합니다. 예를 들어 `"defaultAmbient": "locations/wind"`는 `AudioService.PlayAmbient`로 재생합니다. 음악은 장면 이름과 경로를 따릅니다.

## 음악 플레이어 API `MusicPlayerBehaviour`

`Cthangover.Mods.Audio.MusicPlayerBehaviour`

| 멤버 | 동작 |
| --- | --- |
| `IsCanAutoPlay` | 자동 선곡과 장면 전환 시 재생을 허용합니다. |
| `EnabledAutoPlay()` | 자동 재생을 켜고 현재 재생을 멈춘 뒤 마지막 트랙이 있으면 처음부터 재생합니다. |
| `DisabledAutoPlay()` | 현재 위치를 저장하고 자동 재생을 끈 뒤 트랙을 멈춥니다. |
| `UpdateMusicType(scene)` | 장면 이름이나 `GodotSceneType`으로 목록과 범주를 갱신합니다. |
| `PlayMusic(name[, stream][, isLooped])` | 이름이나 전달된 `AudioStream`으로 재생합니다. `isLooped`는 현재 사용하지 않습니다. |
| `PauseMusic()` / `StopMusic()` | 현재 트랙을 일시 정지하거나 종료합니다. `PlayMusic()`으로 유지된 스트림을 재생합니다. |
| `FadeMusic()` | 1초 대기하고 6초간 볼륨을 낮춘 뒤 재생을 멈추고 볼륨을 복구합니다. |
| `NextSound()` | 활성 범주에서 다른 트랙을 선택합니다. |

전투가 끝나면 앞서 저장한 배경 트랙을 복구합니다. 위치가 0.5초를 넘고 `OggPacketParser`로 Ogg 스트림을 자를 수 있으면 해당 위치에서 시작합니다. 자를 수 없으면 처음부터 재생합니다.
