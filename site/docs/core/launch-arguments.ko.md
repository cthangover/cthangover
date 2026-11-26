# 실행 인수

애플리케이션 인수는 Godot 구분자 `--` 뒤에 둡니다. 스위치는 `--key`, 값이 있는 인수는 `--key=value`로 지정합니다. 공백이 들어 있는 값은 따옴표로 묶어 셸이 각 항목을 인수 하나로 전달하게 합니다.

```shell
godot --path . -- --game=my_game --new --log-file="logs/dev run.log"
```

| 인수 | 용도 |
|---|---|
| `--game=<id>`, `--new`, `--load=<slot>` | 컬렉션을 선택해 새 게임을 시작하거나 저장 슬롯을 불러옵니다 |
| `--with-mods=<id,id>`, `--all-mods` | 선택에 ID를 추가하거나 설치된 일반 모드를 모두 로드합니다 |
| `--scene=<name>`, `--frontend` | 논리 씬을 요청하거나 런처 화면을 유지합니다 |
| `--hot-reload`, `--no-hot-reload` | 파일 감시를 켜거나 끕니다. 명시적인 끄기가 우선합니다 |
| `--development-control`, `--no-development-control`, `--allow-debug-scripts` | 시작 시 [DebugHost](debug-host.md) 기능을 제어합니다 |
| `--run-tests`, `--mod=<id>`, `--test-filter=<pattern>`, `--itest=<id,id>` | 자동화 테스트 또는 통합 테스트 모음을 선택합니다. `--itest`는 반복할 수 있습니다 |
| `--with-test-suites`, `--choices=<id,id>`, `--timeout=<seconds>` | 테스트 모음을 마운트하거나 자동 선택 순서 또는 드라이버 제한 시간을 지정합니다 |
| `--test-fixtures` | 수동 실행에 `tests/fixtures/mods/` 소스를 포함합니다. `--with-mods=<id>`로 픽스처를 선택합니다 |
| `--resource-atlas`, `--locale-atlas`, `--atlas-out=<path>` | 리소스 또는 현지화 보고서를 만듭니다 |
| `--log-file=<path>`, `--wait-for-debugger` | 로그 경로를 바꾸거나 부팅 전에 디버거 연결을 안내합니다 |

## C#에서 인수 읽기

`GameLaunchArgs.Startup`은 엔진 인수와 사용자 인수의 원래 스냅샷입니다. `GameLaunchArgs.Current`는 현재 적용된 스냅샷입니다. `Get<T>()`는 형식이 지정된 인수나 기본값을 반환하고, `Contains<T>()`는 유효하게 지정됐는지 확인하며, `GetAll<T>()`는 반복된 사용자 인수를 순서대로 읽습니다. `--log-file`은 엔진 인수보다 사용자 인수가 우선합니다.

```csharp
using Cthangover.Core.Games;
using Cthangover.Core.Games.LaunchParameters;

var launch = GameLaunchArgs.Current;
var extraMods = launch.Get<WithModsParameter>().Value;
var startFresh = launch.Contains<NewGameParameter>();
```

`Core/Games/LaunchParameters`의 각 정의에는 `Key`, `Documentation`, `Format`이 있습니다. 매개변수 없는 공개 생성자가 기본값을 제공하고 `string`을 받는 공개 생성자는 `=` 뒤를 파싱하거나 값 없는 스위치에서 `null`을 받습니다. 형식이 값의 구조와 유효성을 결정합니다. `--all-mods` 같은 플래그도 형식이 지정된 매개변수입니다.

## 적용된 스냅샷 읽기 및 변경

`args.read`는 시작 시의 엔진·사용자 인수와 현재 사용자 인수를 반환합니다. `args.catalog`는 키, 형식, 소유자, 시작 시 값과 현재 값을 나열합니다. 특정 정의만 요청하려면 `key`를 지정합니다. `args.set`은 완전한 새 사용자 인수 배열 `arguments`를 받아 알려진 값을 검증한 다음 현재 스냅샷을 교체합니다. 보존할 인수도 배열에 포함하세요. 시작 스냅샷과 엔진 인수는 처음 기록된 상태로 남습니다. `Current`를 읽는 코드는 다음 조회 때 새 값을 읽습니다. 스크립트 허용처럼 시작 시 확인하는 설정에는 새 프로세스가 필요합니다.
