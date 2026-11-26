# 세계 지도와 이동 구역

`map_base`는 목적지의 씬으로 이동하는 전체 화면 지도를 추가합니다. 모드는 구역과 초기 상태를 정의하고, 시나리오는 이야기에 맞춰 구역을 열거나 닫고, 표시하거나 숨길 수 있습니다.

## 구역 파일

모드의 `map/` 아래에 JSON 파일을 만들고 `Items` 배열을 넣습니다. 로더는 모드 로드 순서대로 `map/*.json`을 읽습니다. 같은 `ID`는 나중에 읽은 정의가 덮어씁니다. 예시는 `mods/cthangover_game/map/map.json`의 두 항목을 간략히 나타냅니다.

```json
{
  "Items": [
    {
      "ID": "home",
      "points": [[0.59, 0.26], [0.62, 0.24], [0.61, 0.19], [0.56, 0.20]],
      "scene": "home_outside",
      "description": "mapzone/home/info",
      "locked": false,
      "hidden": false
    },
    {
      "ID": "home_label",
      "title": "mapzone/home",
      "label_pos": [0.60, 0.15]
    }
  ]
}
```

### 필드 참조

| 필드 | 의미 |
|---|---|
| `ID` | 액션과 저장 데이터가 쓰는 구역 ID입니다. 대문자 `ID`로 씁니다. |
| `points` | 지도 다각형의 꼭짓점입니다. 그릴 수 있고 클릭할 수 있는 영역에는 좌표가 세 개 이상 필요합니다. |
| `title`, `description` | 제목과 선택적 카드 설명의 현지화 키입니다. |
| `scene` | 목적지 씬 ID입니다. ID가 비어 있거나 알 수 없으면 이동이 잠깁니다. 현재 씬은 플레이어의 위치로 표시됩니다. |
| `image`, `image_pos` | 선택적 마커 리소스와 지도 위 위치입니다. |
| `label_pos` | 선택적 텍스트 라벨 위치입니다. 위치가 있고 마커가 없는 구역은 텍스트로만 표시되며 이동 카드와 구역 수에 포함되지 않습니다. |
| `locked`, `hidden` | 초기 잠금 및 표시 상태입니다. 숨긴 구역은 지도와 구역 수에서 빠집니다. |

좌표는 배경 기준 0부터 1 사이의 `[x, y]` 쌍입니다. 목적지는 마커 없이 다각형만 사용할 수 있습니다. `MapWidget`은 `map` 배경 리소스를 로드합니다.

## 지도 열기

`map_base` 매니페스트는 `map` 패널을 `ModBeforeUIPanel`에 등록하고 도구 모음 버튼을 추가합니다. `UiHost`는 `scenes/ui/map_widget.tscn`을 생성합니다. 버튼으로 지도를 열거나 닫습니다. Escape, 닫기 버튼, 이동 완료로도 닫힙니다.

## 시나리오 액션

모든 액션에 `zone_id`를 지정합니다. 알 수 없는 구역이면 엔진이 경고를 기록합니다.

| DSL | 효과 |
|---|---|
| `action map.open_zone` | 씬이 유효하면 구역으로 이동할 수 있게 합니다. |
| `action map.close_zone` | 구역으로의 이동을 막습니다. |
| `action map.show_zone` | 구역을 표시합니다. |
| `action map.hide_zone` | 구역을 숨깁니다. |

```scenario
action map.open_zone zone_id=home
action map.show_zone zone_id=home_label
```

## 저장과 편집

`MapZoneService`는 JSON의 기본값에 변경된 `open`과 `visible`을 반영합니다. 유효 상태가 바뀌면 `MapZoneChangedEvent`를 발행해 열린 지도를 갱신합니다. `RuntimeSerializer`는 변경분을 `__core__`의 `MapZones`에 저장합니다. 새 게임에서는 변경분을 비우고, 손대지 않은 구역은 최신 JSON 기본값을 사용합니다.

`map_editor`에서는 다각형, 마커, 라벨의 좌표와 목적지 씬을 편집하고 실제 게임 지도 위젯으로 미리 볼 수 있습니다. 저장하면 선택한 모드의 `map/*.json`을 쓰고 실행 중인 지도를 갱신합니다. 편집기와 게임은 `MapZoneRules`와 `MapZoneStyle`을 함께 사용합니다.

[사용자 정의 도구 만들기](../editor_tools/tutorial.md)
