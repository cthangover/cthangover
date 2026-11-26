# 시나리오와 DSL

`.scenario` 파일에는 대화, 선택지, 게임 액션 명령을 씁니다. 장면에 들어갈 때 자동으로 실행하려면 메타데이터 헤더와 `---` 구분자를 추가하세요. 상호작용 오브젝트나 RPG 이벤트가 직접 실행하는 스크립트는 헤더를 생략할 수 있습니다.

## 파일 구조

```scenario
scene: target_scene_name
priority: 10
condition: QuestId.hasTag("tag_name")
save_allowed: true
is_one_run: false
light_use_time: true
---
# Script body starts after ---
background "path/to/bg"
text "- Hello, traveller." key=locale_key first=marao/smile
select "[What do you do?]" key=choice_key
option "Ask about the town" key=opt_1 -> :town
option "Leave" key=opt_2 -> :exit

:town
text "- The town is just down the road." key=town/directions
end

:exit
switch_scene home_outside
end
```

## `---` 앞의 메타데이터

| 필드 | 타입 | 기본값 | 의미 |
| --- | --- | --- | --- |
| `scene` | `string` | — | 대상 장면 ID입니다. 장면 이벤트로 등록하려면 필요합니다. |
| `channel` | `string` | `dialog` | `dialog`는 주 장면 큐에서, `ambient`는 `npc_barks_base`에서 실행됩니다. [배경 NPC 시나리오](background.md)를 참조하세요. |
| `priority` | `int` | `0` | 값이 작을수록 먼저 실행됩니다. 조건을 충족한 시나리오는 모두 큐에 들어갈 수 있습니다. |
| `after` | `string` | — | 이 이벤트보다 앞서 실행해야 하는 이벤트 ID입니다. |
| `condition` | `expression` | — | 식이 참이면 실행합니다. [조건](dsl/conditions/)을 참조하세요. |
| `save_allowed` | `bool` | `false` | `save_allowed: true`는 장면에서 저장을 허용합니다. 현재 리졸버는 유효한 불리언 값이 있으면 저장을 허용합니다. 이 시나리오가 권한을 주면 안 될 때는 필드를 생략하세요. |
| `is_one_run` | `bool` | `false` | 일회성 시나리오가 끝나면 ID를 기록합니다. 이후 방문에서는 그 ID를 건너뜁니다. |
| `light_use_time` | `bool` | — | 게임 시간에 따른 조명을 켜거나 끕니다. 생략하면 현재 설정을 유지합니다. |

## 게임 예제

### 기본 주방

```scenario
scene: home_kitchen
priority: 10
---
light_set [{"x":0.6731463,"y":0.4611617,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.13467516,"y":0.3151215,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### Cooking 모드의 주방

```scenario
scene: home_kitchen
priority: 5
---
light_set [{"x":0.43052286,"y":0.5760054,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.103702,"y":0.26946074,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit
option "Cook" key=rooms/kitchen/opt_cook -> :cook

:exit
switch_scene home_vestibule
end

:cook
action toggle_cooking_workbench
end
```

우선순위 5인 요리 시나리오가 우선순위 10인 원본보다 먼저 큐에 들어갑니다. 나가기를 선택하면 현관으로 이동하고 남은 주방 이벤트가 삭제됩니다. 장면을 바꾸지 않고 스크립트가 끝나면 다음 이벤트가 실행될 수 있습니다.

### 저장할 수 있는 침실

```scenario
scene: home_bedroom
save_allowed: true
priority: 10
---
select "Your bedroom. You can rest here." key=rooms/bedroom/prompt
option "Leave" key=rooms/bedroom/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### 일회성 상호작용 이벤트

이 예제는 `interactive_base`의 `interactives` 테스트 모음에 있습니다.

```scenario
scene: interactives_test
priority: 10
is_one_run: true
---
interactive_add kitchen_lamp
end
```

램프 시나리오가 완료되면 다음 방문부터 건너뜁니다.

## 시나리오 추가 및 교체

시나리오 ID는 하위 디렉터리와 무관하게 `.scenario`를 뺀 파일 이름입니다. 완료 기록, `after:`, Scenario Studio가 이 ID를 씁니다.

이벤트를 추가하려면 `my_novel_town_shop` 같은 고유한 이름을 고르고 `scene:`에 대상 ID를 쓰세요. 다른 모드의 장면도 지정할 수 있습니다.

교체하려면 이름을 같게 하고 원본 모드를 `depends`에 넣습니다. 의존 모드가 먼저 로드되며 같은 ID의 마지막 정의가 적용됩니다. 대상 장면을 바꾼 경우에도 같습니다. 의존 관계 없는 공급자 충돌은 리소스 아틀라스에 표시됩니다.

## 큐 구성

`dialog` 채널에서 엔진은 시나리오와 `[SceneEvent]` 클래스를 모아 `priority`로 정렬하고 `after:`에 지정한 이벤트를 참조한 이벤트 앞에 둡니다. 완료된 일회성 이벤트와 조건을 충족하지 못한 이벤트를 건너뛴 뒤 나머지는 순서대로 큐에 넣습니다. [장면](../)을 참조하세요.
