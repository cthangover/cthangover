# 턴제 전투

`turn_battle_base`는 전투 씬, 상태 효과, 보상과 확장 지점을 제공합니다. 전투 규칙은 코어가 정합니다. 컬렉션 설정 `battle.core`에서 Cthangover는 `card_battle`, RPG Plus는 `ff_battle`을 고릅니다.

## 전투 시작

로드된 코어를 명시하려면 `battle.init`보다 먼저 `battle.set_core`를 호출합니다. ID는 대소문자를 구분합니다. 생략하면 `battle.core`, 다음으로 첫 등록 코어를 사용합니다. 현재 배경을 전투에서 쓰려면 먼저 설정합니다. `scene`은 돌아올 씬이고 `enemies`는 쉼표로 구분한 캐릭터 ID입니다.

```scenario
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_1
switch_scene Battle
end
```

`battle.init`은 `BattleData` 요청을 저장합니다. `switch_scene Battle`은 `scenes/battle/battle.tscn`을 로드하고 코어의 `Init`과 `Start`를 호출합니다. `quest_id`와 `new_tag`는 선택 사항입니다. 퀘스트 통합은 승리 후 태그를 추가합니다. RPG 맵에서는 `rpg.battle`이 전환과 돌아올 칸을 함께 처리합니다.

## 전투 코어와 액션

`turn_battle_base`에 의존하는 C# 모드는 `IBattleCore`를 구현할 수 있습니다. 어셈블리 처리기가 `Id`로 등록합니다. `Init(playerChars, enemyChars, ctx)`는 준비, `Start()`는 전투 반복, `ActionProvider`는 코어 전용 실행 처리를 맡습니다.

`IBattleContext`는 `RootNode`, `ApplyDamage`, `ScheduleAnimation`, `EndTurn`, `EndBattle`을 제공합니다. 공용 피해 구현은 `max(0, rawDamage - defence)`를 적용합니다. 코어는 턴과 애니메이션 동작을 정할 수 있습니다. `StatusEffectService.Of(character)`로 캐릭터별 큐를 가져옵니다.

`IActionExecutor.ActionId`는 액션 ID와 맞춥니다. `ActionExecutorHub`는 활성 제공자, 전역 레지스트리 순서로 찾습니다. `Execute(action, user, target)`는 변화량과 성공을 포함하는 `ChangedAttributes`를 반환합니다. 찾지 못하면 `Result = false`입니다. GDScript는 `get_action_id()`와 `execute(action, user, target)`로 전역 실행기를 등록합니다.

## 승리 보상

`WingroundListenerConsumer`가 `IWingroundListener`를 등록합니다. 승리 화면은 경험치 지급 전 `OnBeforeExpAward`, 전리품 지급 전 `OnAfterLootGenerated`, 보고서 표시 전 `OnBeforeShow`에 같은 `WingroundContext`를 전달합니다. 알맞은 단계에서 `PlayerExpGained` 또는 `GeneratedLoot`를 바꿉니다. `DefeatedEnemies`와 `BattleData`는 전투 정보를 줍니다. 처리기 오류는 로그를 남깁니다.

GDScript 감시기는 `get_winground_listener_id()`를 선언하고 `on_winground_before_exp`, `on_winground_after_loot`, `on_winground_before_show`를 구현할 수 있습니다. 브리지는 딕셔너리를 전달합니다. `exp_gained`와 `generated_loot`의 변경은 반영되고 `defeated_enemies`는 스냅샷입니다.

```gdscript
extends RefCounted

func get_winground_listener_id() -> String:
    return "my_mod.double_exp"

func on_winground_before_exp(ctx) -> void:
    for id in ctx["exp_gained"]:
        ctx["exp_gained"][id] *= 2
```

## 연출과 맵 전투

x1, x4, x8 버튼은 `Engine.TimeScale`을 바꾸고 선호 속도를 저장합니다. 전투를 나가면 x1로 돌아갑니다. 코어는 `IBattleAnimation`을 예약하고 `AnimationRegistry`의 `IBattleAnimationPlayer`에서 재생한 후 완료 콜백으로 진행할 수 있습니다.

현재 2D 맵에서 턴제 전투를 열려면 `map_battle`의 `action map_battle.start id=<encounter>`를 씁니다. 맵에 정의한 전투를 사용합니다. 테스트 씬에서는 `map_battle_practice`를 씁니다.

- [상태 효과](../status_effects/)
- [전투 수식](../stats/)
- [RPG 맵과 조우](../rpg/)
- [GDScript 전투 확장](../src/gdscript/battle.md)
