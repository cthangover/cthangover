# UI 패널, 오버레이와 템플릿

`manifest.json`의 `ui` 배열에서 UI를 선언합니다. `UiHost`는 루트가 `Control`인 `.tscn`을 구성합니다. `panel`에는 도구 모음 버튼이 있고 `overlay`는 장면 입장 시나 코드, 액션으로 표시할 수 있습니다.

## 패널과 오버레이 예제

아래 패널은 `mods/map_base/manifest.json`에 있습니다. 버튼은 UI 아이콘과 현지화한 도움말을 사용합니다. [지도와 이동 구역](../map/)을 참조하세요.

```json
{
  "ui": [
    {
      "id": "map",
      "kind": "panel",
      "slot": "ModBeforeUIPanel",
      "scene_path": "scenes/ui/map_widget.tscn",
      "button": {
        "icon": "map",
        "locale": "ui/map/title",
        "index": 10
      },
      "priority": 10
    }
  ]
}
```

아래 오버레이는 `mods/cooking/manifest.json`에서 가져왔습니다. 작업대는 처음 사용할 때 캐시되며 처음에는 숨겨집니다. 식량 패널은 주방 입장 시 표시되고 나갈 때 해제됩니다.

```json
{
  "ui": [
    {
      "id": "cooking_workbench",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "ModLastPanel",
      "scene_path": "scenes/cooking_panel.tscn",
      "once": true,
      "show_on_start": false,
      "priority": 10
    },
    {
      "id": "ration_stats",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "Lastground",
      "scene_path": "scenes/ration_statistics_panel.tscn",
      "once": false,
      "show_on_start": true,
      "priority": 20
    }
  ]
}
```

## 항목 필드

| 필드 | 의미 |
| --- | --- |
| `id` | 활성 컬렉션 전체에서 고유한 ID를 사용하세요. 호스트가 조회와 캐시에 사용합니다. |
| `kind` | 도구 모음 버튼은 `panel`, 버튼 없는 요소는 `overlay`입니다. |
| `scene` | 선택 논리 장면 ID입니다. 지정한 요소는 그 장면에서 쓸 수 있고 떠날 때 숨기거나 해제합니다. |
| `slot` | 매니페스트에 필요한 앵커 이름입니다. 임시 오버레이는 여기 붙습니다. 패널과 `once` 오버레이는 지속 호스트 레이어를 사용합니다. |
| `scene_path` | 모드 기준 `.tscn` 상대 경로입니다. 루트는 `Control`이어야 합니다. [런타임 TSCN](../scenes/tscn-runtime/)을 참조하세요. |
| `once` | 현재 호스트에 오버레이를 유지합니다. `false`이면 장면에 묶인 오버레이를 퇴장할 때 해제합니다. 패널은 항상 `once`처럼 동작합니다. |
| `show_on_start` | 장면 입장 시 오버레이를 표시합니다. 장면 지정이 없으면 셸 준비 시 표시합니다. |
| `priority` | 모드 안의 항목 순서입니다. 기본값 10이며 같으면 ID 순입니다. |
| `button` | 패널에는 필수이고 오버레이에는 허용되지 않습니다. `icon`, `locale`, 선택 `index`를 지정합니다. 버튼은 인덱스, 모드 순서, ID로 정렬합니다. |

`UiRegistry`는 잘못된 선언을 기록하고 건너뜁니다. 시나리오에서 `cooking_workbench`를 토글하려면 먼저 대화 변수 `name`을 설정하세요. [시나리오 액션](../scenes/scenarios/actions/)을 참조하세요.

```scenario
set name cooking_workbench
action ui.toggle_panel
```

## 장면 이벤트

장면 큐에는 `.scenario` 또는 `[SceneEvent]` C# 클래스를 추가합니다. 장면 수명 주기 알림은 [이벤트 버스](../events/)에서 구독할 수 있습니다. [장면](../scenes/)과 [이벤트 메타데이터](../metadata/)를 참조하세요.

## 기존 `.wrappertmpl` 파일

`WrapperTemplateResolver`는 로드한 모드의 `wrappers/`를 재귀로 읽습니다. `WrapperTemplates.Collect()`는 `ModId`, 확장자 없는 `Name`, 원본 `Content`를 반환합니다. 모드에서 직접 사용할 수 있습니다. 예전 `subscriptions`로 템플릿을 장면에 연결하던 기능은 제거됐습니다.

## C#에서 위젯 만들기

`ui_base`의 `Cthangover.Mods.Interface.Base.Lists.ModWidget`을 상속하고 `Construct()`를 재정의합니다. `UiHost`는 `IUiLazyConstruct`에서 `EnsureConstructed()`를 호출합니다. 직접 생성하는 경우 표시 전에 호출하세요. 반복 생성은 막으며, 구성된 컨트롤은 트리를 나갈 때 `Destruct()`를 호출합니다.

```csharp
using Cthangover.Mods.Interface.Base.Lists;
using Godot;

public partial class MyPanel : ModWidget
{
    protected override void Construct()
    {
        AddChild(new Label { Text = "Hello from mod!" });
    }
}
```
