# Эффекты состояния

Мод `turn_battle_base` хранит боевые эффекты, например усиления, ослабления и оглушение, в отдельной очереди для каждого персонажа. Боевой код получает очередь через `StatusEffectService.Of(character)`.

## Описание в JSON

Это определение входит в `mods/turn_battle_base/status_effects/status_effects.json`. Укажите `Kind: status_effect`, а определения поместите в массив `Items`.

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

| Поле | Назначение |
|---|---|
| `Id` | Уникальный идентификатор определения. |
| `Name`, `Description` | Отображаемое название и описание. Для перевода используйте ключи из файлов локализации мода. |
| `Icon` | Иконка эффекта из группы ресурсов `characters`. |
| `Type` | `Buff`, `Debuff` или `Stun`. Боевое ядро может использовать `HasStun()`, чтобы пропустить ход оглушённого персонажа. |
| `Duration` | Количество срабатываний в начале хода. При значении ноль или меньше эффект действует до явного удаления. |
| `Actions` | Идентификатор зарегистрированной реализации `IStatusActions`. |

## Очередь и длительность

- `Add(id, duration)` находит определение, вызывает `OnApply` и добавляет экземпляр в очередь. Положительный аргумент задаёт новые `Duration` и `RemainingTurns`. Для неизвестного ID метод возвращает `false`.
- `OnTurnStart()` вызывает обработчики начала хода. У временных эффектов с положительным счётчиком метод уменьшает `RemainingTurns` на единицу. При достижении нуля он вызывает `OnFinalAction` и удаляет эффект.
- `OnTurnEnd()` вызывает обработчики конца хода. Отсчёт длительности происходит в начале хода.
- `Remove(id)` вызывает `OnRemove` для первого совпадения и удаляет его. `ClearAll()` вызывает `OnRemove` для каждого эффекта и очищает очередь.
- `OnDealDamage` и `OnTakeDamage` передают величину урона по ссылке через обработчики исходящего и входящего урона в порядке очереди.
- `ActiveStatusEffects` возвращает копию списка. `Copy(newOwner)` копирует эффекты вместе со счётчиками, сохраняет общие экземпляры обработчиков и вызывает `OnApply` для нового владельца.

## Свои обработчики

Реализуйте `IStatusActions` в моде, который зависит от `turn_battle_base`. При загрузке мода `StatusActionsConsumer` регистрирует реализации, а при выгрузке удаляет их из реестра. Поля `ID` класса и `Actions` определения должны совпадать. Для одного ID используется первая зарегистрированная реализация.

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

У встроенного `basic/stun` пустые обработчики. Боевое ядро определяет категорию `Stun` через `HasStun()`. Для эффектов, которые изменяют характеристики, добавьте применение эффекта в боевую систему.
