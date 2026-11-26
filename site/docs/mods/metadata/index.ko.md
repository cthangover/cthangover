# 씬 이벤트와 모드 메타데이터

논리 씬의 이벤트 체인에 코드를 더하려면 `[SceneEvent]`를 씁니다. 매니페스트는 모드의 식별자, 의존성, 라이브러리, UI를 정합니다.

## 씬 이벤트 클래스

`IExecutableEvent`를 구현하는 클래스에 `[SceneEvent]`를 붙입니다. `dialog_base`의 `ExecutableEvent` 기본 클래스는 이미 구현합니다. 필수 인수는 씬 이름입니다. 전체 타입 이름이 이벤트 ID로 등록되며 다른 이벤트의 `After`에 쓸 수 있습니다.

```csharp
using Cthangover.Core.Scenes;
using Cthangover.Mods.Dialog;
using Cthangover.Mods.Dialog.Executable;

namespace ExampleMod
{
    [SceneEvent("home_kitchen", Priority = 5)]
    public partial class KitchenWelcome : ExecutableEvent
    {
        protected override void CreateDialog(DialogQueue dialog)
        {
            dialog.PText("Welcome to the kitchen.");
        }
    }
}
```

`Priority`가 낮을수록 먼저 실행하며 기본값은 0입니다. `After`는 먼저 실행해야 할 이벤트 ID입니다. `Condition`은 시나리오 조건 문법을 씁니다. `SceneManager`는 C# 이벤트와 `.scenario`를 하나의 체인으로 합치고 대기열에 넣기 전에 `scene_entered`를 발행합니다. 씬을 나갈 때는 `scene_exited`를 구독합니다.

매니페스트 `ui`는 패널이나 오버레이 씬을 지정한 슬롯에 장착합니다. 우선순위는 슬롯 안의 표시 순서입니다. `scene`으로 논리 씬을 제한할 수 있습니다.

## 매니페스트 필드와 모드 ID

소문자 `snake_case`의 고정 `id`를 사용합니다. 엔진은 `dialog_base`, 게임 기능은 `cooking`, 게임 콘텐츠는 `cthangover_game`, 이야기 장은 `cthangover_murakami`, 리소스는 `town_pack`, 도구는 `map_editor` 같은 이름을 씁니다. 실행할 게임은 이러한 패키지의 컬렉션입니다.

```json
{
  "id": "example_mod",
  "name": "Example Mod",
  "version": "0.1.0",
  "depends": ["dialog_base>=0.1.0", "cthangover_game>=0.1.0"],
  "sources": ["src/**/*.cs"],
  "categories": ["gameplay", "RPG"]
}
```

| 필드 | 역할 |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `legacy_save_id` | 식별자, 표시 이름, 버전, 작성자, 설명입니다. `legacy_save_id`는 이전 저장 슬롯 ID를 연결합니다. |
| `sources`, `gd_sources`, `references` | C# 및 GDScript 소스 패턴과 동봉한 관리형 어셈블리 참조입니다. |
| `depends`, `depends_native`, `conflicts_with` | 모드 의존성, 네이티브 라이브러리 패턴, 카탈로그 충돌 정보입니다. |
| `test_sources`, `test_suites`, `fixture` | 테스트 전용 C# 파일, 테스트 묶음과 픽스처입니다. |
| `integrations` | 필요한 모드가 있을 때 장착되는 가상 모드입니다. |
| `ui`, `main_menu` | 게임 내 패널과 오버레이, 메인 메뉴 항목입니다. |
| `categories` | 카탈로그 분류와 필터입니다. |

## 의존성과 라이브러리

의존성에 ID만 쓰면 모든 버전을 허용합니다. `>=`, `<=`, `>`, `<`는 점으로 나눈 구간을 비교하며 부족한 구간을 0으로 채웁니다. `=`는 전체 버전, `^`는 지정한 앞부분을 비교합니다. 끝의 `?`는 의존성이 없어도 허용하며, 선택했다면 버전을 확인합니다. 의존 모드는 먼저 로드됩니다. `conflicts_with`는 카탈로그에 정보를 주고 선택 모드의 해석은 로더가 맡습니다.

`depends_native`는 네이티브 `.dll`, `.so`, `.dylib` 파일을 지정합니다. 로더는 현재 플랫폼 파일을 `user://mod_cache/native/`에 풀고 P/Invoke 리졸버를 설정합니다. 미리 컴파일한 .NET 어셈블리는 `dll/`에 넣을 수 있습니다. 시작 시 `sources`를 컴파일하기 전에 로드하고 일반 절차로 등록합니다. 소스가 사용하는 관리형 라이브러리는 `references`에 씁니다.

## 카탈로그 분류

`categories`는 문자열 배열입니다. 양끝 공백과 빈 값을 제거하고 대소문자 구분 없이 중복을 합치며 첫 표기와 순서를 보존합니다. 첫 항목이 주 분류입니다. 빈 배열은 `other`로 표시합니다. 필터에는 설치된 모드 및 카탈로그의 분류가 나타납니다.

편집기는 자유 입력과 주 분류 선택을 지원합니다. 분류 저장은 개발 폴더의 매니페스트를 수정합니다. 설치된 패키지와 압축 파일의 분류는 읽기 전용입니다. `locale/`의 `mod_category/<이름>`으로 번역합니다. 소문자 키도 조회하며 번역이 없으면 작성자 표기를 유지합니다.

분류 필드가 잘못되면 매니페스트를 거부하거나 카탈로그 기록을 건너뜁니다. Keyserver 입력 제한은 문자열 32개, 각 Unicode 문자 64개이며 제어 문자는 허용하지 않습니다.

- [구성과 매니페스트](../configs/)
- [로드 순서](../load-order/)
- [UI 래퍼](../wrappers/)
- [이벤트 버스](../events/)
