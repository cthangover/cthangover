# 状态效果

`turn_battle_base` 为每个角色维护一条队列，存放增益、减益和眩晕等战斗效果。战斗代码通过 `StatusEffectService.Of(character)` 获取队列。

## JSON 定义

这个定义来自 `mods/turn_battle_base/status_effects/status_effects.json`。使用 `Kind: status_effect`，将各项定义放进 `Items`。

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

| 字段 | 含义 |
|---|---|
| `Id` | 定义的唯一 ID。 |
| `Name`, `Description` | 显示名称和描述。需要翻译时，使用模组本地化文件中的键。 |
| `Icon` | `characters` 资源组中的效果图标。 |
| `Type` | `Buff`、`Debuff` 或 `Stun`。战斗核心可以通过 `HasStun()` 跳过眩晕角色的回合。 |
| `Duration` | 效果在回合开始时计数的次数。值小于或等于零时，效果会一直存在，直到被显式移除。 |
| `Actions` | 已注册的 `IStatusActions` 实现的 ID。 |

## 队列与持续时间

- `Add(id, duration)` 查找定义、调用 `OnApply`，并将实例加入队列。正数参数同时覆盖 `Duration` 和 `RemainingTurns`。未知 ID 会返回 `false`。
- `OnTurnStart()` 调用各个效果的回合开始回调。限时效果的计数器大于零时，将 `RemainingTurns` 减一。到零时调用 `OnFinalAction` 并移除效果。
- `OnTurnEnd()` 调用回合结束回调。计数只在回合开始时更新。
- `Remove(id)` 对第一项匹配效果调用 `OnRemove`，随后将其移除。`ClearAll()` 对所有效果调用 `OnRemove`，然后清空队列。
- `OnDealDamage` 和 `OnTakeDamage` 按队列顺序，将伤害按引用传给造成伤害和受到伤害的回调。
- `ActiveStatusEffects` 返回列表副本。`Copy(newOwner)` 复制效果及其计数器，共享处理器，并为新所有者调用 `OnApply`。

## 自定义行为

在依赖 `turn_battle_base` 的模组中实现 `IStatusActions`。运行时通过 `StatusActionsConsumer` 在模组加载时注册实现，在卸载时注销。类的 `ID` 应与定义中的 `Actions` 一致。同一个 ID 采用最先注册的实现。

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

内置 `basic/stun` 的回调均为空。战斗核心通过 `HasStun()` 识别 `Stun` 类别。改变属性的效果需要在使用它的战斗系统中添加相应逻辑。
