# Status effects

`turn_battle_base` stores combat effects such as buffs, debuffs, and stun in one queue per character. Battle code accesses the queue through `StatusEffectService.Of(character)`.

## JSON definition

This definition ships in `mods/turn_battle_base/status_effects/status_effects.json`. Use `Kind: status_effect` and put the definitions in `Items`.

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

| Field | Meaning |
|---|---|
| `Id` | Unique definition ID. |
| `Name`, `Description` | Display name and description. Use locale keys with translations in the mod’s locale files. |
| `Icon` | Effect icon from the `characters` resource group. |
| `Type` | `Buff`, `Debuff`, or `Stun`. Battle cores can use `HasStun()` to skip a stunned character’s turn. |
| `Duration` | Number of start-of-turn ticks. A value of zero or less gives the effect no natural expiry. |
| `Actions` | ID of the registered `IStatusActions` implementation. |

## Queue and duration

- `Add(id, duration)` resolves the definition, calls `OnApply`, and appends an instance. A positive argument overrides both `Duration` and `RemainingTurns`. An unknown ID returns `false`.
- `OnTurnStart()` calls the effects’ start hooks. For timed effects with a positive counter it subtracts one from `RemainingTurns`. When the counter reaches zero it calls `OnFinalAction` and drops the effect.
- `OnTurnEnd()` calls the end hooks. The countdown happens at the start of the turn.
- `Remove(id)` removes the first match after calling `OnRemove`. `ClearAll()` calls `OnRemove` for every effect before clearing the queue.
- `OnDealDamage` and `OnTakeDamage` pass damage by reference through the outgoing and incoming hooks in queue order.
- `ActiveStatusEffects` returns a copy of the list. `Copy(newOwner)` copies the effects with their counters, shares their action handlers, and calls `OnApply` for the new owner.

## Custom behaviour

Implement `IStatusActions` in a mod that depends on `turn_battle_base`. The runtime uses `StatusActionsConsumer` to register implementations when their mod loads and unregister them when it unloads. Use the same value for the class’s `ID` and the definition’s `Actions`. The first registered implementation of a given ID wins.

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

The built-in `basic/stun` implementation uses empty callbacks. The battle core detects the `Stun` category through `HasStun()`. For effects that change attributes, add the corresponding logic to the battle system that consumes them.
