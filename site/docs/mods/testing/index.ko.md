# 실행, 테스트와 진단 도구

Godot 4.6.3 .NET과 .NET SDK 10.0.201 이상 안정 .NET 10 기능 밴드를 사용하세요. `dotnet build Cthangover.csproj`는 커널을 빌드합니다. `mods/`의 모드는 실행 중 Roslyn으로 컴파일되므로 실행 중 컴파일 로그도 확인하세요.

## 게임 또는 장면 선택

Godot 사용자 인자는 `--` 뒤에 전달합니다.

```text
godot --path . -- --game=novel_template --new
godot --path . -- --game=rpg_plus --load=slot_1
godot --path . -- --game=junior_reaper_paper_grief --new
godot --path . -- --game=rpg_plus --new --with-mods=rpg_object_editor --studio
```

| 인자 | 효과 |
| --- | --- |
| `--game=<collection_id>` | 컬렉션을 로드하고 게임에 진입합니다. |
| `--new`, `--load=<slot>` | 새 게임을 시작하거나 지정한 저장 슬롯을 불러옵니다. 기본값은 새 게임입니다. |
| `--with-mods=a,b` | 이번 실행에 지정한 모드와 필수 의존 모드를 추가합니다. |
| `--all-mods` | 설치된 일반 모드를 모두 로드합니다. 픽스처와 비활성 테스트 모음은 제외합니다. |
| `--frontend` | 게임 또는 전체 모드 선택이 우선하지 않으면 런처 구성만 로드합니다. |
| `--scene=<logical_id>` | 부팅 뒤 등록된 논리 장면으로 이동합니다. 없는 ID는 오류를 기록하고 정상 실행 흐름을 유지합니다. |
| `--tile-renderer=topdown` / `isometric` | 컬렉션의 타일 렌더러를 바꿉니다. |
| `--studio` | 사용할 수 있으면 Scenario Studio를 엽니다. |
| `--hot-reload`, `--no-hot-reload` | 기본 파일 감시 정책을 바꿉니다. |
| `--wait-for-debugger` | 부팅 전에 디버거 연결 대화상자를 표시합니다. |

선택 순서는 `--all-mods`, `--game=`, `--frontend`, 마지막으로 `--scene=`, `--itest=`, `--run-tests` 같은 개발 인자가 요청하는 전체 모드입니다. 이런 옵션이 없으면 런처만 로드합니다. 네이티브 장면을 직접 열려면 `.tscn`을 Godot의 위치 인자로 전달하세요.

## 통합 테스트 실행기

```text
dotnet run --project tests/Cthangover.TestRunner -- --list
dotnet run --project tests/Cthangover.TestRunner -- --test unit --filter <VSTest-expression>
dotnet run --project tests/Cthangover.TestRunner -- --mod <id> --filter <pattern>
dotnet run --project tests/Cthangover.TestRunner -- --test resource_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test locale_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test coverage
```

선택자가 없으면 `tests/tests.manifest.json`의 기본 모음을 실행합니다. `requiresExplicitSelection: true` 항목은 정확한 테스트 ID가 필요합니다. `--no-build`는 기존 빌드 결과를 검증합니다. 보고서와 실행 로그는 `tests/artifacts/runs/<run-id>/`에 있습니다. 종료 코드 0은 성공입니다.

xUnit 테스트는 `tests/Cthangover.Tests`에 있습니다. `test_sources`에 선언한 모드 테스트는 별도 어셈블리로 컴파일됩니다. `--run-tests [--mod=<id>]`로 직접 실행합니다. `test_suites`에서 선언한 GUI 모음은 활성화 접두사가 맞거나 `--with-test-suites`를 지정하면 `<host>__<suite>`로 연결합니다. `tests/fixtures/mods/`의 픽스처는 `--test-fixtures`와 `--with-mods=<id>`로 고릅니다. 창 테스트에는 실제 렌더러와 화면이 필요합니다.

공유 `/workspace`에서 전체 모음과 무거운 작업은 `hostserver/client.py action`으로 Windows 호스트에서 실행합니다. `--description-ru`를 쓰고 `action-status <id> --wait`로 결과를 기다린 뒤 종료 코드와 로그를 확인하세요. 컨테이너에서는 지정 테스트나 컴포넌트를 하나씩 실행합니다. `/workspace/AGENTS.md`와 `/workspace/hostserver/README.md`를 참조하세요.

## 자동 플레이와 캡처

`--choices=0,1 --timeout=30`은 `dialog_base__autoplay`를 켜서 대화를 넘기고 인덱스로 답을 고릅니다. 계속 활동하는 허브 게임에서는 `--dialogs=N`으로 대화 N개 뒤에 종료합니다. `[TEST_RESULT]`, 오류와 컴파일 로그를 확인하세요.

게임에 `--itest=doc_shots --doc-steps=<file> --shots=<directory>`를 지정하면 `dialog_base__doc_shots`가 켜집니다. 장면 이동, 패널 조작, 입력 전송과 실제 프레임 저장을 할 수 있습니다. 사이트 이미지는 `cthangover_game__site_shots`와 `site/make-shots.ps1`로 준비합니다. 원본 화면과 분석 자료는 모드 저장소 밖에 두세요.

## 검증기와 아틀라스

`validator`는 데이터와 시나리오 참조, 스키마, 조건, 알 수 없는 매개변수를 검사합니다. `resource_atlas`는 전이 의존이 없는 리소스 참조, 제공자 충돌, 의존 관계 없는 패치를 찾습니다. 지도 이벤트 스크립트와 순간이동 링크도 검사합니다. 제공자가 없으면 경고입니다.

`locale_atlas`는 문자열 선언과 사용을 연결합니다. 미선언 키, 잘못된 텍스트나 인코딩, 모순되는 선언은 오류입니다. 번역이 없으면 경고와 대체 텍스트를 사용합니다. 번역 편집기는 결과를 읽어 리소스를 소유한 모드의 파일에 기록합니다.

`--resource-atlas`와 `--locale-atlas`를 직접 실행하면 보고서를 쓰고 종료합니다. 비활성 테스트 리소스를 포함하려면 `--with-test-suites`를 추가하세요.

## 스크린샷 색상

일반 렌더러와 `rendering/viewport/hdr_2d=true`를 유지하세요. `Cthangover.Mods.Interface.View.ViewportCapture.SavePng(viewport, path)` 또는 `Take(viewport)`를 쓰고 `Take`가 반환한 이미지를 해제하세요. RenderingDevice의 HDR 2D에서는 8비트 양자화 전에 선형 RGB를 sRGB로 변환합니다. Compatibility가 인코딩된 색을 반환하면 변환하지 않습니다. `Convert(Rgba8)`만으로는 변환되지 않습니다. 연속 촬영 전 프레임 하나를 확인하세요.
