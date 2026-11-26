# 상호작용 오브젝트

`interactive_base`는 `interactives/`와 하위 디렉터리의 `.json`에서 클릭할 수 있는 오브젝트를 로드합니다. 파일마다 `Items` 배열이 있습니다. 나중에 로드된 모드가 같은 ID 정의를 바꿀 수 있습니다. `dialog_base`는 시나리오 명령과 클릭 대화 실행기를 제공합니다.

## 프로젝트 예제

`interactive_base`의 `interactives` 테스트 모음에서 가져온 정의입니다. 텍스처와 시나리오를 소유 모드에 두세요. RPG 지도와 배치는 [RPG 이벤트](../rpg/events.md)를 참조하세요.

```json
{
  "Items": [{
    "id": "kitchen_lamp",
    "texture": "lamp",
    "layer": "foreground",
    "zIndex": 10,
    "hitArea": {
      "type": "rect",
      "x": 0.68,
      "y": 0.40,
      "width": 0.08,
      "height": 0.08
    },
    "highlight": {
      "color": "#FFFF0033",
      "scale": 1.1,
      "duration": 0.12
    },
    "cursor": "PointingHand",
    "actions": {
      "onClick": {
        "scenario": "scenarios/kitchen_clicked.scenario"
      },
      "onHoverEnter": "set cursor_hint Кликни_лампу",
      "onHoverLeave": "set cursor_hint \"\""
    }
  }]
}
```

## 정의 필드

| 필드 | 의미 |
| --- | --- |
| `id` | 시나리오 명령에서 사용하는 ID입니다. |
| `texture` | 확장자 없는 텍스처 키입니다. 화면 요소가 콘텐츠 영역을 채우므로 오브젝트 바깥은 투명하게 두세요. |
| `layer`, `zIndex` | `background`, `foreground`(기본값), `ui` 중 하나입니다. 레이어 안에서 정수 `zIndex`를 씁니다. |
| `enabled`, `visible` | 초기 입력과 표시 상태입니다. 둘 다 기본값은 `true`입니다. |
| `cursor` | `PointingHand` 같은 선택 Godot 커서 이름입니다. |
| `hitArea` | 아래에 설명한 클릭 범위입니다. 생략하면 전체 콘텐츠 영역을 클릭할 수 있습니다. |
| `highlight` | 선택 호버 강조입니다. 기본 색은 `#FFFF0033`, 확대는 `1.02`, 시간은 `0.15`초입니다. |
| `actions` | 포인터 동작입니다. `onClick.scenario`는 소유 모드의 `.scenario`를 실행합니다. `onClick.commands`는 인라인 DSL 줄 배열입니다. 둘 다 있으면 시나리오를 읽은 뒤 명령을 붙입니다. `onHoverEnter`와 `onHoverLeave`는 DSL 문자열입니다. |

## 클릭 범위

좌표는 콘텐츠 영역 기준으로 정규화합니다. `(0,0)`은 왼쪽 위, `(1,1)`은 오른쪽 아래입니다.

| 모양 | 매개변수 |
| --- | --- |
| `rect` | `x`, `y`는 왼쪽 위입니다. `width`와 `height`는 기본값이 각각 `0.1`입니다. 기본 모양입니다. |
| `circle` | `x`, `y`는 중심입니다. `radius`의 기본값은 짧은 쪽 길이의 `0.05`입니다. |
| `polygon` | `x`, `y`가 있는 `vertices`가 세 개 이상 필요합니다. |

## 시나리오 명령

| 명령 | 효과 |
| --- | --- |
| `interactive_add kitchen_lamp` | 정의 ID로 클릭할 수 있는 오브젝트를 만듭니다. |
| `interactive_set kitchen_lamp enabled=false visible=true` | `enabled`나 `visible`, 또는 둘을 바꿉니다. |
| `interactive_remove kitchen_lamp` | ID로 오브젝트 하나를 제거합니다. |
| `interactive_clear` | 현재 상호작용 오브젝트를 모두 제거합니다. |

레이어는 JSON 정의에서 고릅니다. 현재 `interactive_add` 파서는 명명 인자 `layer`를 받지만 실행기는 정의의 값을 씁니다.
