# DebugHost

`DebugHost`는 실행 중인 게임에 JSON 명령을 보냅니다. Godot 스레드에서 순차 처리하며 트리가 일시 정지해도 쓸 수 있습니다. 터미널 클라이언트와 선택 MCP 어댑터가 같은 디스패처를 사용합니다.

## 터미널 또는 MCP 연결

게임을 실행할 때 `--` 뒤에 `--development-control`을 전달하거나 `config/mod_config.json`의 `development_control`을 켭니다. 각 프로세스에는 같은 사용자용 로컬 파이프가 있습니다. `--no-development-control`은 외부 연결을 차단합니다. 검색 파일을 발행하려면 `development_discovery`에 `user://dev_host.json` 같은 경로를 지정합니다. 예시의 PID를 Godot PID로 바꿉니다.

```shell
godot --path . -- --development-control
python3 -B DebugClient/dev_control.py --pid 12345 status
```

MCP는 활성 컬렉션에 `debug_client`를 추가하거나 `--` 뒤에 `--with-mods=debug_client`를 지정합니다. MCP 클라이언트에 Python 3과 `DebugClient/mcp_stdio.py` 절대 경로를 설정합니다. 게임과 어댑터는 같은 OS와 사용자로 실행하고 Linux에서는 `TMPDIR`을 공유합니다. 게임이 여럿이면 `--pid`를 추가합니다.

## 명령 검색과 요청 추적

| 명령 | 용도 |
|---|---|
| `status`, `commands`, `describe` | 프로세스를 확인하거나 명령 계약을 나열합니다. 모드가 명령을 추가할 수 있습니다. |
| `diagnose`, `errors.pull` | 시작 진단과 오류를 읽습니다. 반환된 `next`를 다음 `since`로 사용합니다. |
| `inspect`, `node.inspect` | 노드, 리소스 또는 등록 상태를 검사합니다. `node.inspect`에 `list_properties=true`를 주면 속성과 타입을 나열합니다. |
| `args.read`, `args.catalog`, `args.set` | 유효한 실행 인수를 읽거나 바꿉니다. |
| `memory.stats`, `memory.inspect` | 등록된 메모리 지표와 미리보기를 읽습니다. |
| `settings.read`, `settings.apply`, `settings.restore` | 화면 설정을 읽고 적용하거나 복원합니다. |
| `scene.switch`, `assets.refresh`, `mod.attach`, `mod.reload` | 씬 전환, 리소스 갱신, 모드 연결 또는 다시 로드를 요청합니다. |
| `operation.status` | `operation_id`로 명령 상태를 확인합니다. |

상태 변경 요청에는 `operation_id` UUID를 줍니다. 연결이 끊기면 다시 보내기 전에 같은 UUID로 `operation.status`를 확인합니다. `--connect-timeout`은 파이프 연결 시간입니다. 접수 응답은 예약만 알려줄 수 있습니다. 결과나 테스트 출력으로 완료를 확인합니다. `--pid PID raw -`는 표준 입력에서 JSON을 읽습니다. 별도 위치 인수 형태는 `PID -`입니다.

## 실행 중 씬 검사

`inspect`의 `area=node`와 `query` 또는 `type`으로 노드 경로를 찾습니다. `node.set`, `node.tween`, `node.sine`, `node.motion.stop`에는 `path`와 `property`를 줍니다. 3D 벡터는 `[x, y, z]`입니다. 새 동작은 같은 속성의 이전 동작을 교체합니다. 사인파는 현재값을 중심으로 하고 멈추면 그 값을 유지합니다. `node.inspect`로 결과를 확인합니다.

| 명령 | 용도 |
|---|---|
| `node.set` | `property="scale"`, `value=[1.5,1.5,1.5]` |
| `node.tween` | `property="rotation_degrees"`, `value=[-15,40,0]`, `duration_s=6` |
| `node.sine` | `property="position"`, `amplitude=[0,0.2,0]`, `period_s=4` |
| `node.motion.stop` | `property="position"` |

지원하는 3D 위치에서 F7은 자유 카메라입니다. 마우스로 보고 WASD로 움직입니다. Space/Ctrl은 상하, Shift는 가속, Alt는 포인터 해제입니다. F7이나 Esc로 이전 보기로 돌아갑니다.

## 한 프로세스에서 여러 변형 측정

`perf_overlay`를 로드해 `perf.configure`로 표본을 초기화하고 `perf.read`로 읽습니다. 임시 화면 변경은 `persist`를 끈 `settings.apply`의 `restore_id`를 받아 측정 후 `settings.restore`에 넘깁니다. 시드, 경로, 그래픽 기준, 예열 시간, 측정 시간을 맞춥니다. 콜드 시작은 별도 프로세스로 측정합니다. 개발 작업 공간에서 전체 Windows 테스트는 hostserver 절차를 따릅니다.

```powershell
$gamePid = 12345
py -3 -B DebugClient/dev_control.py --pid $gamePid --connect-timeout 45 status
@{ provider = 'perf_overlay'; command = 'perf.configure'; enabled = $true; overlay = $false; reset = $true; operation_id = [guid]::NewGuid().ToString() } |
    ConvertTo-Json -Compress | py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
'{"provider":"perf_overlay","command":"perf.read"}' |
    py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
```

예를 들어 Ognishchanin 전투 테스트의 `ognishchanin_game__battle_profile`은 `battle.status`와 `battle.profile`을 제공합니다. 여러 변형을 같은 Godot 프로세스에 예약할 수 있습니다. 보고서 `process_id`와 `scene_host_id`로 재사용과 씬 재설정을 확인합니다. `result.scheduled`는 예약 개수입니다. 첫 실험에서 첫 공격이 실패한 사례가 있어 충돌 성능 비교에는 쓸 수 없었습니다.

<a id="repeated-location-preparation-after-editing-textures"></a>

## 리소스 갱신과 도구 교체

텍스처 파일이 바뀌면 감시기가 2분 동안 다시 로드 버튼을 표시합니다. 변경 사항을 적용하려면 버튼을 누르거나 `Ctrl+Shift+R`을 누릅니다. `MODS_RELOAD`, 씬 인스턴스와 프레임 수를 비교합니다. DebugHost가 준비되어도 씬은 준비 중일 수 있습니다. `terrain.species.refresh`에 `world`, `species` ID를 주면 저장한 리소스를 다시 읽고 해당 종만 바꿉니다. `updated_sessions`와 씬·지형 ID가 유지되는지 확인합니다. 실제 표시 프레임과 창 가시성은 별도로 검사할 수 있습니다.

`IToolDraftState`를 지원하는 도구를 교체하는 동안 `ui_base`를 켜 둡니다. `tool.draft.suspend`를 실행하고 도구 모드를 다시 로드한 뒤 반환된 `capture_id`로 `tool.draft.reopen`을 호출합니다. 요청마다 새 UUID를 씁니다. 임시 `cthangover-tool-drafts`는 JSON과 첨부를 저장합니다. `tool.draft.capture`는 열린 창을 캡처하고 `tool.draft.inspect`는 읽으며 `tool.draft.restore`는 기존 창에 복원합니다.

```jsonl
{"provider":"ui_base","command":"tool.draft.suspend","path":"<window path>","tool":"vegetation3d_editor","operation_id":"<UUID>"}
{"command":"mod.reload","mod":"vegetation3d_editor","checkpoint":false,"operation_id":"<UUID>"}
{"provider":"ui_base","command":"tool.draft.reopen","capture_id":"<capture_id>","operation_id":"<UUID>"}
```

`mapping_complete`, `unmapped`, `preview_succeeded`를 확인합니다. 완료된 요청에도 매핑되지 않은 필드의 원래 값과 이유가 들어갈 수 있습니다. 다시 열 때 번역을 갱신합니다. 꽃 편집기 검사에서는 편집기와 생성기 어셈블리가 바뀌었고 PID와 씬 ID가 유지됐습니다. 임시 스냅샷은 초안을 보존합니다. 모드에 기록하려면 문서를 별도로 저장합니다.

## 신뢰할 수 있는 C# 일회 실행

`script.run`은 처음 인수와 유효 인수 모두 `--allow-debug-scripts`가 필요합니다. `--no-development-control`은 차단합니다. `source`에 최대 32 KiB의 공개 `IDebugRuntimeScript` 클래스를 넣고 `mods`로 참조를 추가할 수 있습니다. `timeout_ms`는 100~30000, 기본은 5000입니다. 응답은 별도 JSON과 진단, 어셈블리 해제 상태를 포함합니다. 게임의 권한으로 실행되므로 취소 요청을 확인하는 신뢰할 수 있는 소스를 사용합니다.

- [실행 인수](launch-arguments.md)
- [메모리 지표](memory.md)
- [화면 설정](display-settings.md)
- [모드 구성](../mods/configs/mod_config.md)
- [개발 도구](../mods/editor_tools/)
