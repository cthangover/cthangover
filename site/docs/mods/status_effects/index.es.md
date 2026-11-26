# Efectos de estado

`turn_battle_base` guarda los efectos de combate, como mejoras, penalizaciones y aturdimiento, en una cola por personaje. El código de combate accede a ella con `StatusEffectService.Of(character)`.

## Definición en JSON

Esta definición se incluye en `mods/turn_battle_base/status_effects/status_effects.json`. Usa `Kind: status_effect` y coloca las definiciones en `Items`.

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

| Campo | Significado |
|---|---|
| `Id` | ID único de la definición. |
| `Name`, `Description` | Nombre y descripción visibles. Usa claves de localización con traducciones en los archivos del mod. |
| `Icon` | Icono del efecto en el grupo de recursos `characters`. |
| `Type` | `Buff`, `Debuff` o `Stun`. El núcleo de combate puede usar `HasStun()` para saltar el turno de un personaje aturdido. |
| `Duration` | Número de inicios de turno que cuenta el efecto. Con cero o menos, dura hasta que se retire de forma explícita. |
| `Actions` | ID de la implementación de `IStatusActions` registrada. |

## Cola y duración

- `Add(id, duration)` busca la definición, llama a `OnApply` y añade una instancia. Un argumento positivo reemplaza `Duration` y `RemainingTurns`. Si el ID se desconoce, devuelve `false`.
- `OnTurnStart()` llama a los manejadores de inicio de turno. Para los efectos temporales con contador positivo resta uno de `RemainingTurns`. Al llegar a cero llama a `OnFinalAction` y retira el efecto.
- `OnTurnEnd()` llama a los manejadores de fin de turno. La cuenta atrás ocurre al inicio del turno.
- `Remove(id)` encuentra la primera coincidencia, llama a `OnRemove` y la retira. `ClearAll()` llama a `OnRemove` para cada efecto antes de vaciar la cola.
- `OnDealDamage` y `OnTakeDamage` pasan el daño por referencia a los manejadores de daño infligido y recibido, en orden de cola.
- `ActiveStatusEffects` devuelve una copia de la lista. `Copy(newOwner)` copia los efectos y sus contadores, comparte los manejadores y llama a `OnApply` para el nuevo dueño.

## Comportamiento personalizado

Implementa `IStatusActions` en un mod que dependa de `turn_battle_base`. El motor usa `StatusActionsConsumer` para registrar las implementaciones al cargar su mod y retirarlas al descargarlo. El `ID` de la clase debe coincidir con `Actions` en la definición. Para un mismo ID se usa la primera implementación registrada.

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

La implementación integrada `basic/stun` tiene manejadores vacíos. El núcleo detecta la categoría `Stun` mediante `HasStun()`. Para los efectos que cambian atributos, añade la lógica correspondiente al sistema de combate que los aplica.
