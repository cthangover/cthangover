# 상태 효과

`turn_battle_base`는 강화, 약화, 기절 같은 전투 효과를 캐릭터별 큐에 저장합니다. 전투 코드는 `StatusEffectService.Of(character)`로 큐를 가져옵니다.

## JSON 정의

이 정의는 `mods/turn_battle_base/status_effects/status_effects.json`에 들어 있습니다. `Kind: status_effect`를 지정하고 각 정의를 `Items`에 넣습니다.

```json
{
  "Kind": "status_effect",
  "Items": [
    {
      "Id": "effect/physics/stun",
      "Name": "status/",
      "Description": "",
      "Icon": "characters/effects/stun",
      "Type": "Stun",
      "Duration": 3,
      "Actions": "basic/stun"
    }
  ]
}
```

| 필드 | 의미 |
|---|---|
| `Id` | 정의의 고유 ID입니다. |
| `Name`, `Description` | 표시할 이름과 설명입니다. 번역하려면 모드의 현지화 파일에 있는 키를 사용합니다. |
| `Icon` | `characters` 리소스 그룹에 있는 효과 아이콘입니다. |
| `Type` | `Buff`, `Debuff`, `Stun` 중 하나입니다. 전투 코어는 `HasStun()`으로 기절한 캐릭터의 차례를 건너뛸 수 있습니다. |
| `Duration` | 턴이 시작될 때마다 감소하는 횟수입니다. 0 이하면 명시적으로 제거할 때까지 유지됩니다. |
| `Actions` | 등록된 `IStatusActions` 구현의 ID입니다. |

## 큐와 지속 시간

- `Add(id, duration)`은 정의를 찾아 `OnApply`를 호출하고 인스턴스를 추가합니다. 양수 인수는 `Duration`과 `RemainingTurns`를 모두 덮어씁니다. 알 수 없는 ID는 `false`를 반환합니다.
- `OnTurnStart()`는 각 효과의 턴 시작 처리를 호출합니다. 남은 시간이 양수인 기간제 효과의 `RemainingTurns`를 1 줄입니다. 0이 되면 `OnFinalAction`을 호출하고 효과를 제거합니다.
- `OnTurnEnd()`는 턴 종료 처리를 호출합니다. 남은 시간은 턴이 시작될 때 줄어듭니다.
- `Remove(id)`는 처음 일치하는 효과의 `OnRemove`를 호출한 뒤 제거합니다. `ClearAll()`은 모든 효과에서 `OnRemove`를 호출한 뒤 큐를 비웁니다.
- `OnDealDamage`와 `OnTakeDamage`는 큐 순서대로 주는 피해와 받는 피해의 값을 각 처리에 참조로 전달합니다.
- `ActiveStatusEffects`는 목록의 복사본을 반환합니다. `Copy(newOwner)`는 효과와 남은 시간을 복사하고 처리기를 공유하며 새 소유자에 대해 `OnApply`를 호출합니다.

## 사용자 정의 동작

`turn_battle_base`에 의존하는 모드에 `IStatusActions`를 구현합니다. 런타임의 `StatusActionsConsumer`가 모드를 로드할 때 구현을 등록하고 언로드할 때 등록을 해제합니다. 클래스의 `ID`와 정의의 `Actions`를 맞춥니다. 같은 ID에서는 먼저 등록된 구현이 사용됩니다.

```csharp
using Cthangover.Core.Cards.StatusEffect;
using Cthangover.Core.Characters;

public sealed class GuardStatusActions : IStatusActions
{
    public string ID => "example/guard";

    public void OnApply(Character target) { }
    public void OnTurnStart(Character target) { }
    public void OnTurnEnd(Character target) { }
    public void OnDealDamage(Character source, Character target, ref int damage) { }
    public void OnTakeDamage(Character target, Character source, ref int damage)
    {
        damage /= 2;
    }

    public void OnRemove(Character target) { }
    public void OnFinalAction(Character target) { }
    public void ModifyAttributes(CharacterAttributes attributes) { }
}
```

내장 `basic/stun`의 콜백은 비어 있습니다. 전투 코어는 `HasStun()`으로 `Stun` 분류를 감지합니다. 능력치를 바꾸는 효과는 이를 사용하는 전투 시스템에 적용 로직을 추가합니다.
