# 모드 매니페스트 — manifest.json

각 모드 루트에 `manifest.json`이 필요합니다. 매니페스트는 식별 정보, 의존 관계, 소스, 테스트, 통합과 진입점을 정의합니다. 게임 컬렉션에서 선택하거나 `--with-mods=my_first_mod`로 한 번의 실행에 추가할 수 있습니다. 코드가 없는 모드도 정해진 디렉터리의 리소스가 검색됩니다.

## 최소 모드

예제를 `mods/my_first_mod/manifest.json`으로 저장하세요.

```json
{
  "id": "my_first_mod",
  "name": "My First Mod",
  "version": "0.1.0"
}
```

## 필드 참조

| 필드 | 의미 |
| --- | --- |
| `id` | 의존 관계와 카탈로그에 쓰는 고정 ID입니다. 생략하면 폴더나 아카이브 이름을 사용합니다. |
| `name`, `author`, `description` | 표시 이름, 작성자, 설명입니다. 카탈로그 키는 [현지화](../locale/)를 참조하세요. |
| `version` | 비교, 저장 호환성, 중복 ID 선택에 쓰는 릴리스 버전입니다. |
| `legacy_save_id` | 이름 변경 전 저장 소유자 ID입니다. [저장 호환성](../save/versioning.md)을 참조하세요. |
| `categories` | 범주 문자열 배열입니다. 첫 항목이 기본 범주입니다. 앞뒤 공백을 잘라 내고 대소문자 차이를 무시해 중복을 제거하되 첫 표기를 남깁니다. 비어 있으면 `other`입니다. 번역 키는 `mod_category/<name>`입니다. [카탈로그](../catalog/)를 참조하세요. |
| `sources` | Roslyn으로 컴파일할 C# 소스 패턴입니다. |
| `gd_sources` | Godot GDScript 소스 패턴입니다. [모드의 GDScript](../src/gdscript/)를 참조하세요. |
| `references` | `lib/*.dll` 같은 관리 DLL 참조입니다. 런타임 컴파일과 생성 IDE 프로젝트에서 사용합니다. 예전 `dll/` 디렉터리는 자동 포함됩니다. |
| `depends_native` | `ModNativeLoader`가 처리하는 네이티브 라이브러리(`.dll`, `.so`, `.dylib`) 패턴입니다. |
| `depends` | 의존 모드 ID에 버전 비교 또는 `?` 접미사를 붙일 수 있습니다. [로드 순서](../load-order/)를 참조하세요. |
| `conflicts_with` | 모드 상세와 카탈로그에 표시할 비호환 ID입니다. 런타임 로드에는 강제하지 않습니다. |
| `ui` | 셸 슬롯의 패널 또는 오버레이입니다. [UI 래퍼](../wrappers/)를 참조하세요. |
| `main_menu` | 모드 장면을 여는 시작 메뉴 버튼입니다. `MenuRegistry`가 수집합니다. |
| `integrations` | `id`, `with`, 선택 `path`를 쓰는 조건부 통합입니다. [통합](../src/integrations.md)을 참조하세요. |
| `test_sources` | 모드 테스트 모드에서 별도로 컴파일하는 C# 테스트입니다. |
| `test_suites` | 선택해서 활성화하는 가상 테스트 모드입니다. 항목에는 `id`, 선택 `path`, `activate` 접두사가 있습니다. |
| `fixture` | 테스트 픽스처는 `--with-mods=<id>`처럼 명시적으로 켭니다. [테스트](../testing/)를 참조하세요. |

## C#과 GDScript 소스 선택

C# 컴파일러는 디렉터리를 재귀 탐색합니다. `src/*.cs`와 `src/**/*.cs`는 모두 중첩된 `.cs`를 포함합니다. 패턴에 맞는 파일이 없으면 모드의 보이는 파일에서 `.cs`를 찾습니다. 테스트는 일반 소스 디렉터리 바깥에 두고 프로덕션 패턴이 파일을 찾는지 확인하세요. `sources`를 생략하면 컴파일하지 않습니다. `scripts/*.gd`도 재귀 검색합니다.

## 의존 관계와 장면 이벤트

커널은 선택한 모드를 의존 순서대로 배치합니다. `ui_base>=0.1.0`은 해당 버전 이상을 요구하며 `stats_base?`는 선택 사항입니다. C# 컴파일은 선언한 직접 및 전이 의존을 참조합니다. 순환 의존은 유효하지 않습니다. `cthangover_game`은 선택되거나 필요한 경우 로드되는 콘텐츠 모드입니다.

장면 이벤트는 `.scenario` 헤더 또는 `[SceneEvent]` C# 클래스로 선언합니다. 입장과 퇴장의 전역 이벤트는 [이벤트 버스](../events/)에서 구독합니다. UI를 붙이려면 `ui`의 `scene`과 `slot`을 지정하세요. [장면](../scenes/), [시나리오](../scenes/scenarios/), [장면 이벤트 메타데이터](../metadata/)를 참조하세요.

## Cooking 예제

`mods/cooking/manifest.json`에서 가져온 예제입니다. `home_kitchen` 오버레이 두 개를 설정합니다. 조리대는 한 번 생성되고 처음에는 숨겨집니다. 식량 패널은 입장할 때 생성되어 바로 표시됩니다.

```json
{
  "id": "cooking",
  "depends": [
    "cthangover_game>=0.1.0",
    "ui_base>=0.1.0",
    "items_base>=0.1.0",
    "time_base>=0.1.0",
    "crafting>=0.1.0"
  ],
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

## 테스트 모음

`test_suites/<id>/` 또는 지정된 `path`에 일반 `manifest.json`을 두세요. 활성화 접두사가 일치하거나 `--with-test-suites`를 지정하면 `<host>__<id>`로 마운트합니다. 테스트 모음은 호스트에 암묵적으로 의존하며 추가 의존 모드를 선언할 수 있습니다. 일반 실행과 `--all-mods`에는 테스트 드라이버와 자료가 포함되지 않습니다.

예를 들어 `interactive_base`는 `--itest=interactives`로 `interactives` 모음을 활성화합니다.

```json
{
  "test_suites": [
    {
      "id": "interactives",
      "activate": [
        "--itest=interactives"
      ]
    }
  ]
}
```
