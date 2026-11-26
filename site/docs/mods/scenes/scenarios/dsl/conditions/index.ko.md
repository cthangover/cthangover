# 공통 시나리오 조건

`condition:`으로 시나리오 시작 여부를 정합니다. `when`, `option … if=`, RPG 오브젝트 상태와 지도 이벤트도 같은 문법을 씁니다. 빈 조건은 참입니다. 문법 오류는 로그에 남고 거짓으로 평가됩니다.

## 퀘스트 검사

`quests_base`가 퀘스트 조건을 제공합니다. 정확한 퀘스트 ID와 멤버 이름을 사용하세요. 퀘스트가 없으면 거짓입니다.

| 식 | 의미 |
| --- | --- |
| `QuestId.hasTag("tag")` | 퀘스트에 태그가 있습니다. |
| `QuestId.notHasTag("tag")` | 퀘스트가 있고 태그는 없습니다. |
| `QuestId.IsActive` | 퀘스트 상태가 `Progress`입니다. |
| `QuestId.Status <op> N` | 상태를 숫자로 비교합니다. `NotStarted` = 0, `Progress` = 1, `End` = 2입니다. |
| `QuestId.DataStatus <op> N` | 퀘스트의 숫자 진행도를 비교합니다. |

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks
```

아래 무라카미 시나리오는 늑대 전투 뒤, 보스 승리 태그가 생기기 전에 조건이 맞습니다. 다른 유효한 이벤트와 함께 큐에 들어갑니다. `priority`가 순서를 정하며 `after:` 의존 이벤트가 앞섭니다. [시나리오](../../)를 참조하세요.

## 스토리 플래그

`flag door open` 또는 `ScenarioCondition.SetFlag`로 설정합니다. 플래그는 저장되며 새 게임에서 초기화됩니다. `set`과 `cset`은 별도의 대화 변수입니다. [표현식](../../expressions.md)을 참조하세요.

```scenario
condition: door_unlocked == "true"
condition: counter >= 3
condition: self.done == 1
```

양쪽을 정수로 읽을 수 있으면 모든 비교 연산자를 사용할 수 있습니다. 다른 값에는 정확한 `==`와 `!=`가 적용됩니다. 플래그가 없으면 `!=`는 참, 나머지는 거짓입니다.

`self.done`은 현재 인스턴스의 `done` 플래그를 읽습니다. 지도 이벤트의 범위는 `<map>/<local_id>`이고 저장된 키는 `<scope>:done`입니다. 배경 시나리오는 기준 역할이 범위를 정합니다. 범위 없는 `self.`는 오류입니다. [RPG 이벤트](../../../../rpg/events.md)와 [배경 시나리오](../../background.md)를 참조하세요.

## 조건 결합

비교 연산자는 `==`, `!=`, `>`, `>=`, `<`, `<=`입니다. `true`, `false`도 불리언 식으로 쓸 수 있습니다. 우선순위는 `!` 부정, `&&` 양쪽 모두, `||` 한쪽 이상 순입니다. 괄호로 그룹을 정합니다.

```scenario
condition: !AwakeningQuest.hasTag("tutorial_done") && (AwakeningQuest.hasTag("woke_up") || AwakeningQuest.hasTag("in_alley"))
condition: AwakeningQuest.Status >= 2
condition: MainQuest.DataStatus >= 10
condition: AwakeningQuest.hasTag("met_marao") && boss_battle == "done"
```

## 모드 조건

| 식 | 모드와 용도 |
| --- | --- |
| `item('money/coin') >= 5` | `items_base`가 인벤토리 수량을 셉니다. |
| `stat(cha) >= 5`, `stat('hero', cha) >= 5` | `stats_base`가 플레이어나 지정 캐릭터의 능력치를 읽습니다. |
| `level() >= 2`, `level('hero') >= 2` | `stats_base`가 레벨을 검사합니다. |
| `archetype(warrior)`, `archetype('hero', warrior)` | `stats_base`가 클래스를 검사합니다. |
| `equipped('classic/iron_sword')` | `equipment`가 장착 아이템을 검사합니다. 첫 인자로 캐릭터를 선택할 수 있습니다. |
| `near("guard", "player", 4)`, `can_hear("guard", "source")` | `npc_barks_base`는 배경 시나리오 역할에 따라 거리 또는 청각을 검사합니다. |

`get_condition_name()`과 `evaluate(flags, args)`를 구현한 스크립트는 `gds.is_rain` 같은 이름을 등록할 수 있습니다. 일반 퀘스트 파서보다 먼저 검사합니다. 인자는 문자열 인덱스로 접근합니다. [GDScript 조건](../../../../src/gdscript/conditions.md)을 참조하세요.
