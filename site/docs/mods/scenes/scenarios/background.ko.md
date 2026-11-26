# NPC 백그라운드 시나리오

`npc_barks_base`는 RPG 맵에서 여러 `.scenario` 프로그램을 함께 실행합니다. NPC는 말풍선으로 이야기하고 플레이어는 계속 걸을 수 있습니다. 실행마다 `DialogRuntime`, 변수, 대기, 디버거가 따로 있으며 `dialog_base` 파서를 사용합니다.

![Junior Reaper & Paper Grief의 성문에서 동시에 진행되는 두 NPC 대화](/img/docs/npc-concurrent.png)

## 대화 만들기

컬렉션에 `npc_barks_base`를 추가하고 지정한 액터를 배치한 뒤 `scenarios/ambient/greeting.scenario`에 저장합니다. 시나리오 ID는 `ambient/greeting`입니다. 대사 번역에는 `key=`와 모드 현지화 파일을 씁니다.

```scenario
scene: my_meadow
channel: ambient
actor.guard: my_meadow/guard
anchor: guard
condition: near("guard", "player", 4)
cooldown: 30
once: false
priority: 0
---
:greet
action npc.look who=guard target=player
text "Good evening." who=guard duration=3 cue=guard_greeting
end
```

| 헤더 | 의미 |
|---|---|
| `channel: ambient` | 백그라운드 실행을 선택합니다. 생략하면 일반 모달 대화를 사용합니다. |
| `scene` | 논리 씬 ID입니다. |
| `actor.<role>` | 필수 참가자입니다. 전체 배치 ID는 `<scene>/`로 시작해야 합니다. |
| `anchor` | 기본 화자와 `self.` 범위입니다. 생략하면 처음 선언된 역할을 사용합니다. |
| `condition` | 실행 전에 검사할 조건입니다. |
| `cooldown` | 완료 후 기다릴 초입니다. 유한한 0 이상의 값으로 기본값은 30입니다. |
| `once` | `true`면 성공적으로 완료된 뒤 다시 실행되지 않습니다. 기본값은 `false`입니다. |
| `priority` | 값이 낮은 항목을 먼저 검사하고 같으면 ID로 정렬합니다. |
| `variation` | 같은 씬에서 사용할 대화 변형 그룹입니다. 생략할 수 있습니다. |
| `on`, `cue`, `source_actor` | 발화 이벤트 단계, 필수 신호 및 선택적 화자 배치 ID 필터입니다. |

액터는 보이며 정지해 있고 예약할 수 있어야 합니다. 한 실행이 참가자 전원을 함께 예약하고 이동 경로를 일시 정지합니다. 참가자가 겹치지 않으면 최대 32개 대화가 동시에 실행됩니다. E/F로 참가자와 상호작용하면 백그라운드 대화가 중단되고 플레이어가 말을 걸 수 있습니다.

여러 파일에 같은 `variation` 그룹을 지정합니다. 실행기가 ID 순서를 섞고 실제 시작한 항목을 이번 순서에서 뺍니다. 그룹에는 공통 대기 시간이 있으며 중단된 뒤에도 잠깐 쉽니다. `junior_reaper_paper_grief`의 `market_prices`가 예시입니다.

## 명령과 조건

`text`, `ptext`, `when`, `goto`, `delay`, `flag`, `set`, `cset`, `end`, `action npc.look`을 사용할 수 있습니다. 대사는 읽는 시간을 기다리며 `wait=false`를 거부합니다. `who=`는 예약된 역할을 고릅니다. `duration=`은 양수 초이며 생략하면 2~8초로 추정합니다. `npc.look`은 참가자가 대상을 바라보게 합니다.

RPG 맵에서 `near("guard", "player", 4)`는 네 칸 이내인지 검사합니다. 반경은 0~1000 사이 정수입니다. `visible("guard")`는 논리적 표시 상태, `moving("player")`는 이동 여부, `can_hear("guard", "source")`는 여덟 칸의 청취 거리를 검사합니다. `player`와 `source`는 예약 역할입니다. `source`는 반응을 일으킨 화자를 가리킵니다. 다른 공간 호스트는 `BarkSpatialWorld`로 거리와 청취 방식을 구현할 수 있습니다.

`when`은 `wait=true`와 유한한 양수 `timeout`을 지원합니다. 조건이 되면 화살표 위치로, 시간이 끝나면 `else=` 위치로 이동합니다. 해당 위치를 생략하면 다음 줄을 실행합니다. 일반 모달 대화도 같은 형식을 지원합니다.

```scenario
when "!near(\"guard\", \"player\", 5)" wait=true timeout=8 else=still_here -> :left
:still_here
text "Still here?" who=guard
end
:left
text "There they go." who=guard
end
```

## 발화에 반응하기

대사에 `cue=`를 쓰면 이벤트가 발행됩니다. 다른 시나리오는 `speech.started` 또는 `speech.finished`를 구독하고 `source_actor`로 화자를 거를 수 있습니다.

```scenario
scene: my_meadow
channel: ambient
actor.vendor: my_meadow/vendor
on: speech.finished
cue: guard_greeting
source_actor: my_meadow/guard
condition: can_hear("vendor", "source")
cooldown: 30
---
:reply
action npc.look who=vendor target=source
text "Evening!" who=vendor duration=2
end
```

반응은 이후 월드 업데이트에서 처리됩니다. 엔진은 중복, 다른 세션, 시뮬레이션 시간으로 2초가 지난 이벤트와 깊이가 여덟을 넘는 반응을 버립니다. `speech.interrupted`는 별도 단계로 발행됩니다. 반응 트리거는 위의 두 단계를 사용합니다.

## 라벨이 있는 블록 패치

패치는 `patches/scenarios/`에 넣고 원본 시나리오 모드를 의존성으로 지정합니다. `replace`는 지정한 라벨을 유지하면서 다음 라벨 전까지 본문을 바꿉니다. `remove: greet`는 블록을 지웁니다. `append_blocks: true`는 `end`로 끝나는 본문 뒤에 라벨이 있는 블록을 붙입니다. 컴파일러는 중복 라벨과 없는 라벨로 이동하는 코드를 거부합니다.

```scenario
patch_of: ambient/greeting
replace: greet
---
text "The market closes soon." who=guard duration=3
end
```

## 편집과 저장

Scenario Editor에서 백그라운드 실행을 검증하고 미리 볼 수 있습니다. 저장한 변경은 이후 실행에 적용됩니다. Scenario Studio의 Background 탭은 정의와 실행을 보여 줍니다. 실행을 선택해 일시 정지, 단계 실행, 계속, 시간 진행, 중지, 재시작할 수 있습니다. 중단점은 소스 ID를, 실행 선택은 실행 ID를 사용합니다.

![Scenario Studio에서 실행 중인 백그라운드 시나리오](/img/docs/npc-studio.png)

차단 메뉴는 시뮬레이션과 읽기 시계를 멈춥니다. 편집 도구는 멈추지 않고 관찰할 수 있고 Studio는 월드 일시 정지도 지원합니다. 씬을 나가거나 월드 또는 모드를 다시 로드하면 액터가 해제됩니다. `npc_barks_base` 저장 슬롯의 `History`는 완료된 ID, 대기 시간, 변형 상태를 보존합니다. 현재 실행과 발화 이벤트는 일시적입니다. 중단한 실행은 완료 표시 없이 끝납니다. 이야기 플래그는 평소처럼 저장됩니다.
