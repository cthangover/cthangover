# 시나리오 액션

`gd_sources`가 선택한 스크립트에 `get_name()`과 `run(ctx)`를 구현합니다. 로더는 스크립트가 반환한 비어 있지 않은 이름으로 액션을 등록합니다. 시나리오가 액션을 호출하면 `run(ctx)`는 `GDActionContext`를 받습니다.

## 최소 액션

스크립트를 `scripts/greet.gd`로 저장합니다.

```gdscript
extends RefCounted

func get_name():
    return "my.hello"

func run(ctx):
    ctx.Log("EVENT", "Hello from GDScript!")
```

`.scenario` 파일에서 호출합니다.

```scenario
action my.hello
```

## 매개변수가 있는 액션

```gdscript
extends RefCounted

func get_name():
    return "my.announce"

func run(ctx):
    var name = ctx.GetParam("name")
    var count = ctx.GetParam("count")
    if not name:
        name = "Unknown"
    if not count:
        count = "1"
    ctx.Log("EVENT", "Announcing: " + name + " x" + count)
```

```scenario
action my.announce name=Marao count=3
```

## 액션 컨텍스트

| 멤버 | 타입 | 설명 |
| --- | --- | --- |
| `GetParam(name)` | `string` | `key=value`로 전달한 매개변수를 비롯해 시나리오 변수를 읽습니다. 값이 없거나 비어 있으면 미설정으로 처리합니다. |
| `Log(category, msg)` | `void` | 디버그 메시지를 기록합니다. |
| `LogWarning(category, msg)` | `void` | 경고를 기록합니다. |
| `Quests` | `GDQuestService` | 퀘스트를 조회하고 상태, 진행도, 태그를 변경합니다. |
| `Character` | `GDCharacterService` | 파티를 변경하고 스킬을 해금합니다. |
| `Lighting` | `GDLightingService` | 조명과 게임 시간 사용 여부를 제어합니다. |
| `Scene` | `GDSceneNodeService` | 장면 노드를 생성하거나 제거합니다. |
| `Inventory` | `GDInventoryService` | 인벤토리를 조회하고 변경합니다. |
| `ModRegistry` | `GDModRegistryService` | 로드된 모드를 조회합니다. |
| `PublishEvent(key, data)` | `void` | 전역 이벤트 버스로 이벤트를 보냅니다. [이벤트](../../events/)를 참조하세요. |

## 서비스 메서드

### GDQuestService

| 메서드 | 설명 |
| --- | --- |
| `Exists(id)` | 퀘스트가 등록되어 있는지 확인합니다. |
| `SetStatus(id, status)` | 퀘스트 상태를 설정합니다. 예시는 `"Progress"`와 `"End"`입니다. |
| `SetDataStatus(id, level)` | 숫자로 진행도를 설정합니다. |
| `AddTag(id, tag)` | 시나리오 조건에 사용할 태그를 추가합니다. |
| `RemoveTag(id, tag)` | 태그를 제거합니다. |
| `SendNotification(id)` | 퀘스트 갱신 알림을 표시합니다. |

```gdscript
func run(ctx):
    var qid = ctx.GetParam("quest_id")
    if ctx.Quests.Exists(qid):
        ctx.Quests.SetStatus(qid, "Progress")
        ctx.Quests.AddTag(qid, "started_by_gd")
        ctx.Quests.SendNotification(qid)
```

### GDCharacterService

| 메서드 | 설명 |
| --- | --- |
| `AddToParty(type)` | 플레이어 파티에 캐릭터를 추가합니다. |
| `SendNotification(type)` | 새 파티원 알림을 표시합니다. |
| `AddSkill(id)` | ID로 스킬을 해금합니다. |

### GDLightingService

| 메서드 | 설명 |
| --- | --- |
| `ClearDepthMap()` | 조명에 쓰는 깊이 맵과 알베도 맵을 초기화합니다. |
| `SetUseTime(useTime)` | 게임 시간대에 따른 조명을 켜거나 끕니다. |

### GDSceneNodeService

| 메서드 | 설명 |
| --- | --- |
| `Instantiate(scenePath, nodeName)` | PackedScene을 로드하고 이름 있는 노드를 장면 트리에 추가합니다. |
| `Remove(nodeName)` | 지정된 이름의 노드를 제거하고 해제합니다. |

### GDInventoryService

| 메서드 | 설명 |
| --- | --- |
| `HasItem(id)` | 인벤토리에 해당 아이템이 있는지 확인합니다. |
| `CheckCount(id)` | 모든 슬롯에 있는 해당 아이템 수량의 합계를 반환합니다. |
| `Add(id, count)` | 아이템을 추가합니다. 기본 수량은 1입니다. |
| `Remove(id, count)` | 아이템을 제거합니다. 성공하면 `true`를 반환합니다. 기본 수량은 1입니다. |

인벤토리에서는 [GDItem](items.md) 객체를 받는 `HasItemByItem(item)`, `CheckCountByItem(item)`, `AddByItem(item, count)`, `RemoveByItem(item, count)`도 쓸 수 있습니다.

### GDModRegistryService

| 메서드 | 설명 |
| --- | --- |
| `IsLoaded(modId)` | 모드가 로드되었는지 확인합니다. |
| `GetOrderedModIds()` | 로드 순으로 모드 ID를 반환합니다. |

## 완성된 액션 예제

```gdscript
extends RefCounted

func get_name():
    return "my.quest_and_char"

func run(ctx):
    var quest = ctx.GetParam("quest_id")
    var hero = ctx.GetParam("hero")

    ctx.Quests.SetStatus(quest, "Progress")
    ctx.Quests.AddTag(quest, "gds_managed")
    ctx.Quests.SendNotification(quest)

    ctx.Character.AddToParty(hero)
    ctx.Character.SendNotification(hero)

    if ctx.ModRegistry.IsLoaded("cthangover_game"):
        ctx.Log("EVENT", "cthangover_game is loaded")
```
