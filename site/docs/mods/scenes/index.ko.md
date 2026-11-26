# 장면

논리 장면은 위치 ID를 기본 리소스와 이벤트에 연결합니다. `switch_scene` 명령으로 지정한 ID에 이동합니다. Godot 장면과 등록된 장면 경로도 같은 명령을 쓰며 `GodotSceneService`에서 로드합니다.

## 장면 정의

예제는 `mods/cthangover_game/scenes/home_kitchen.json`입니다.

```json
{
  "name": "home_kitchen",
  "defaultBackground": "home/kitchen",
  "defaultAmbient": "",
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario"
}
```

| 필드 | 의미 |
| --- | --- |
| `name` | `switch_scene`이 사용하는 고유 장면 ID입니다. |
| `defaultBackground` | `backgrounds/` 기준의 확장자 없는 ID 또는 ID 배열입니다. 여러 개면 입장할 때 무작위로 하나를 고릅니다. |
| `defaultAmbient` | `sounds/` 기준의 반복 재생 소리 ID입니다. 비어 있거나 null이면 환경음을 멈춥니다. 음악은 별도로 고릅니다. [재생 목록](../musics/playlists/)을 참조하세요. |
| `defaultScenario` | 모드 루트 기준의 `.scenario` 경로입니다. 장면에 후보 이벤트가 없을 때만 사용합니다. 로더는 모드 공급자에서 경로를 찾습니다. |
| `shell` | 모드가 등록한 셸 종류입니다. 선택 사항이며 기본값은 `2d`입니다. |
| `saveAllowed` | `true`로 설정하면 저장을 허용하는 시나리오가 없어도 이 위치에서 저장할 수 있습니다. |

## 이동

`switch_scene`을 직접 호출하거나 `option` 분기에서 호출할 수 있습니다.

```scenario
switch_scene home_vestibule
end
```

```scenario
select "[Where to?]" key=home_outside/prompt
option "Enter the house" key=home_outside/opt_enter -> :enter
option "To the town" key=home_outside/opt_town -> :town

:enter
switch_scene home_vestibule
end

:town
switch_scene town_entry
end
```

## 장면에 들어갈 때

논리 장면에서 엔진은 이전 장면의 `scene_exited`를 게시하고 그 큐를 비운 뒤 새 후보를 모읍니다. [이벤트 버스](../events/)에 `scene_entered`를 게시합니다. 구독자는 기본 배경(우선순위 0), 환경음(5), `audio_base`가 로드된 경우 음악(10)을 적용합니다.

엔진은 `dialog` 채널의 `.scenario`와 `[SceneEvent]`가 붙은 C# 클래스를 합칩니다. 이벤트는 `priority` 오름차순, 같은 값이면 ID 순으로 정렬됩니다. `after:`에 지정한 이벤트는 이를 참조한 이벤트보다 앞에 배치됩니다.

완료한 일회성 시나리오와 `condition:`을 충족하지 않는 후보는 건너뜁니다. 조건을 충족한 이벤트는 순서대로 큐에 들어갑니다. 첫 이벤트가 장면을 바꾸면 큐가 비워집니다. 필터링 전에 후보가 아예 없었던 경우 `defaultScenario`를 사용합니다. 조건이 실패할 때 실행할 이벤트는 뒤쪽에 배치하고 알맞은 조건을 지정하세요.

예를 들어 `cooking`의 주방 메뉴는 우선순위가 5이며 `cthangover_game`의 우선순위 10 주방 시나리오보다 먼저 실행됩니다. 나가기를 선택하면 `home_vestibule`로 이동하고 남은 주방 이벤트는 큐에서 지워집니다.

## 위치 추가

1. `scenes/{name}.json`을 만들고 참조하는 배경과 소리 리소스를 추가하세요.
2. `scene: {name}`을 지정한 `.scenario`를 추가하거나 등록 이벤트가 없는 위치에 `defaultScenario`를 사용하세요. 상호작용 오브젝트만 있는 위치는 둘 다 생략할 수 있습니다.
3. 기존 시나리오에 `switch_scene {name}`을 추가해 플레이어가 새 장소로 이동하게 하세요.
4. 코드 이벤트에는 `[SceneEvent]`를 지정한 C# 클래스를 사용하세요. [장면 이벤트 메타데이터](../metadata/)를 참조하세요.
5. 패널이나 오버레이를 이 위치로 제한하려면 `manifest.json`의 `ui` 항목에 `"scene": "{name}"`을 지정하세요.
