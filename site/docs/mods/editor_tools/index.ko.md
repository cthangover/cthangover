# 개발 도구

모드는 편집기 창을 등록하고 게임의 도구 메뉴에서 열 수 있습니다. `dev_tools`는 제작 도구 컬렉션이며 `editor_tools`는 기존 도구 일곱 개의 호환 패키지입니다. `tools_base`는 공용 폼과 파일 서비스를, `scenario_tools_base`는 시나리오 파일, 문법과 그래프 모델을 제공합니다.

## 도구 등록

`IToolProvider`에 고유 `Id`, 현지화 키 `LocaleKey`, Godot `Window`를 반환하는 `CreateWindow()`를 구현합니다. `IToolBoxButton`의 `ToolId`를 같은 ID로 맞추고 `LocaleKey`로 문구, `IsVisible()`로 표시 여부를 정합니다. 계약에는 `IconPath`도 있습니다. 현재 도구 메뉴는 공용 아이콘 하나와 텍스트 항목을 표시합니다.

어셈블리 처리기는 모드 로드 시 제공자와 버튼을 찾고 언로드 시 제거합니다. `ToolFactory.Instance.Get(id)`는 제공자를 찾으며 `GetAll()`은 목록을 반환합니다. `ToolBoxButtonFactory.GetVisible()`이 항목을 제공하고 `ToolBox`는 번역 이름으로 정렬합니다. 선택 시 `ToolWindow.ShowWindow(...)`로 엽니다. Scenario Studio 같은 매니페스트 패널은 자체 버튼을 사용합니다.

## 창과 초안

`ToolWindow`는 `Window`에 끌어 이동하는 제목 표시줄, 크기 조정, 최대화, 닫기를 더합니다. `CreateFillContainer()`, `CreateToolbar()`, `CreateSidebar(...)`로 배치합니다. `SetDirty()`와 `MarkClean()`은 저장되지 않은 상태를 표시합니다. 저장하지 않고 닫으면 확인을 묻습니다. 씬 트리를 나갈 때 리소스를 해제하려면 `Cleanup()`을 재정의합니다.

문서 도구는 `IToolDraftState`를 구현해 JSON 초안을 캡처하고 창 교체 때 복원할 수 있습니다. 첨부 파일은 제공된 캐시 폴더에 넣고 실행 중인 편집기를 참조하지 않는 값만 저장합니다. 교체 흐름은 Debug Host를 참고하세요.

## 도구 선택

| 모드 | 용도 |
|---|---|
| `scenario_editor` | .scenario 파일과 그래프를 만들고 헤더를 편집하며 시험 실행합니다. 시험 시나리오가 씬을 바꾼 경우를 제외하면 정지 시 이전 경로로 돌아갑니다. |
| `scene_editor` | 논리 씬, 배경, 환경음과 시나리오 연결을 편집합니다. |
| `scenario_studio` | 실행 중 대화를 일시 정지하고 단계 실행, 중단점, 되돌리기와 편집을 합니다. Background 탭은 병렬 NPC 실행을 관리합니다. |
| `scene_builder` | Godot 노드를 실시간 미리보기로 검사하고 편집합니다. |
| `light_editor`, `interactive_editor`, `map_editor` | 배경 조명, 클릭 영역과 이동 구역을 편집합니다. |
| `items_editor`, `characters_editor` | 아이템과 캐릭터의 번역, 이미지, 게임 데이터를 편집합니다. |
| `rpg_editor`, `rpg_object_editor` | RPG 격자, 충돌, 효과, 배치와 이벤트를 수정하고 칸에서 플레이합니다. 오브젝트 편집기에서 파트, 상태와 변형을 고칩니다. |
| `map2d_editor`, `fog2d_editor`, `map_battle_editor` | 준비된 지형 맵, 안개 프로필과 맵 위 턴제 전투를 만듭니다. |
| `schema_tools` | 스키마에 따라 엔티티를 편집하고 명령 팔레트에서 검증한 줄을 만듭니다. |
| `locale_editor`, `effects_editor` | 빠진 번역을 채우고 환경 효과를 미리 봅니다. |
| `catalog_export` | 카탈로그 메타데이터와 설치 패키지를 생성합니다. |

## 데이터 편집 및 저장

쓸 수 있는 모드를 고른 뒤 바꾼 엔티티나 씬을 저장합니다. 아이템과 캐릭터 편집기는 의존 모드에 대한 변경을 선택한 모드의 최소 패치로 기록합니다. 필드를 초기화하면 원본 값을 상속합니다. 폼에 없는 필드를 보존하고 이름을 현지화 파일에 쓸 수 있습니다. 캐릭터 편집기는 공유 상호작용 뒤에 파티 합류 명령을 추가하고, 아이템 편집기는 RPG 맵 편집기가 있으면 줍는 아이템의 배치를 넘깁니다.

- [사용자 도구 만들기](tutorial.md)
- [RPG 맵](../rpg/)
- [맵 이벤트](../rpg/events.md)
- [스키마](../schemas/)
- [백그라운드 시나리오](../scenes/scenarios/background.md)
- [Debug Host](../../core/debug-host.md)
