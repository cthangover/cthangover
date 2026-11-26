# 시나리오 액션

`action`은 시나리오에서 게임 기능을 호출합니다. 커널과 활성 컬렉션의 모드가 액션을 제공합니다. C#은 `IScenarioAction`을, GDScript는 `get_name()`과 `run(ctx)`를 구현합니다.

## 액션 호출

```scenario
action namespace.action_name param1=value1 param2=value2
```

`=` 주변에 공백 없이 `key=value`를 씁니다. 명명 인자는 대화 변수에 기록되며 액션이 `GetParam`으로 읽습니다. DSL은 `name`과 `key`를 예약하므로 해당 인자를 쓰는 액션에는 변수를 별도로 설정합니다. 액션 누락이나 예외는 로그에 기록하고 시나리오를 계속합니다.

## 전투 준비

```scenario
background "town/meetingmurakami/00031-3535505844"
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

이 액션은 `turn_battle_base`에서 제공합니다. 배경을 먼저 설정하세요. `battle.set_core`는 `card_battle`, `ff_battle` 같은 로드된 코어의 대소문자까지 맞는 ID를 선택합니다. `battle.init`으로 조우를 준비하고 `switch_scene Battle`로 진입합니다. `scene`은 돌아갈 위치, `enemies`는 쉼표로 구분한 적 ID입니다.

`quest_id`와 `new_tag`는 선택입니다. 퀘스트 통합이 로드된 경우 승리하면 태그를 추가합니다.

## 자주 사용하는 액션

| 액션 | 대화 변수 | 용도 |
| --- | --- | --- |
| `party.add` | `id` | 캐릭터 템플릿을 파티에 추가합니다. |
| `character.send_notification` | `type` | 새 파티원 알림을 표시합니다. |
| `character.add_skill` | `skill_id` | 스킬을 부여하고 `GrantsAction`이 있으면 행동 카드를 풀에 넣습니다. |
| `quest.set_status` | `quest_id`, `status` | 퀘스트 상태를 설정합니다. `NotStarted`, `Progress`, `End`를 쓰며 대소문자는 구분하지 않습니다. |
| `quest.set_data_status` | `quest_id`, `level` | 숫자로 퀘스트 진행도를 설정합니다. |
| `quest.add_tag` | `quest_id`, `tag` | 퀘스트 태그를 추가합니다. |
| `quest.remove_tag` | `quest_id`, `tag` | 퀘스트 태그를 제거합니다. |
| `quest.send_notification` | `quest_id` | 퀘스트 갱신 알림을 표시합니다. |
| `scene.instantiate` | `path`, `name` | Godot `PackedScene`을 이름 있는 노드로 생성합니다. |
| `scene.remove_object` | `name` | 이름 있는 노드를 제거합니다. |
| `ui.toggle_panel` | `name` | 장면의 `Control`을 이름으로 토글하거나 매니페스트의 `ui` 항목을 ID로 토글합니다. 아래 Cooking 예제를 참조하세요. |
| `lighting.clear_map` | — | 조명의 깊이 맵과 알베도 맵을 지웁니다. |
| `map.open_zone` / `map.close_zone` | `zone_id` | 월드맵 구역으로 이동을 허용하거나 차단합니다. |
| `map.show_zone` / `map.hide_zone` | `zone_id` | 월드맵 구역을 표시하거나 숨깁니다. 변경은 저장됩니다. |

```scenario
set name cooking_workbench
action ui.toggle_panel
```

Cooking 모드는 작업대용 `action toggle_cooking_workbench`도 제공합니다. 전체 스키마는 [액션 매개변수 목록](catalog.md)을 참조하세요.

## 액션 작성

어셈블리 소비자가 C# 액션을 자동 등록합니다. 명시적 통합에서는 `ScenarioActionFactory.Instance.RegisterAssembly(assembly, modId)`를 쓸 수 있습니다. 이름이 같으면 결정된 로드 순서가 뒤인 모드가 우선하며, 앞선 모드의 GDScript가 나중에 등록되어도 같습니다. 새 이름에 모드 접두사를 사용하세요.

`IActionContext`로 게임 서비스와 로그를 사용합니다. `GetParam`은 문자열을 반환하므로 숫자를 변환하고 누락을 처리하세요. `manifest.json`에 C# 소스를 선언하세요. 스크립트는 `gd_sources`를 사용하며 [GDScript 액션 컨텍스트](../../../src/gdscript/actions.md)를 참조하세요.

```csharp
using Cthangover.Core.Actions;

public class TreasureAction : IScenarioAction
{
    public string Name => "my_mod.treasure";

    public void Run(IActionContext ctx)
    {
        var itemId = ctx.GetParam("item");
        if (string.IsNullOrEmpty(itemId) ||
            !int.TryParse(ctx.GetParam("count"), out var count) || count <= 0)
            return;

        ctx.Inventory.Add(itemId, count);
    }
}
```

```scenario
action my_mod.treasure item=food/ration count=5
```
