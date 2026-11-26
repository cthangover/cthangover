# Eventos del mapa

Un área de interacción invisible se guarda directamente en `Events` del mapa RPG. No necesita imagen, `rpg_object` ni `rpg_placement`. Usa una colocación para un cofre o personaje visible y un evento para una puerta, una zona de historia o un disparador por tecla.

```json
{
  "Id": "greeting", "X": 1, "Y": 1, "Width": 2, "Height": 1,
  "Trigger": "Step", "When": "self.done != 1", "Solid": false,
  "Commands": ["text \"Welcome to the meadow.\"", "flag self.done 1", "end"]
}
```

Es una entrada de `Events` en una entidad `rpg_map`. `Width` y `Height` son 1 por defecto, `Trigger` es `Use` (E/F) y `Solid` es `false`. `When` se evalúa en el ámbito del evento. `Name` es una clave opcional para el aviso. `Scenario` puede ejecutarse antes que `Commands`. `Teleport` sustituye a ambos.

El evento `greeting` de `my_meadow` tiene el ámbito `my_meadow/greeting`, por lo que `flag self.done 1` escribe `my_meadow/greeting:done`. Los IDs son únicos entre eventos y colocaciones del mapa. Al migrar una colocación invisible a `Events`, conserva su ID para preservar los indicadores.

## Editar con el ratón

En el editor de mapas RPG, elige Evento, arrastra el rectángulo y decide si se activa al pisarlo o al usar E/F. Escribe los comandos, aplica el evento y guarda. Puedes definir una condición, un guion compartido o un teletransporte. La selección mueve el rectángulo y sus esquinas lo redimensionan en cualquier proyección. Deshacer restaura un arrastre completo de una vez.

Los eventos guardan `X`, `Y`, `Width` y `Height` en el mapa. Las colocaciones invisibles antiguas siguen usando `Footprint.Size`. Al pintar colisiones se ven ambos tipos. `o` y `#` sustituyen su solidez.

## Ampliar un mapa de otro mod

Declara una dependencia del dueño del mapa y aplícale un parche en `patches/rpg_map/<your_mod>.json`.

```json
{
  "Items": [{
    "Id": "my_meadow",
    "Events$add": [{
      "Id": "my_mod_exit", "X": 3, "Y": 1,
      "Trigger": "Step", "Teleport": {"Map": "rpg_village", "X": 1, "Y": 8, "Dir": "Right"}
    }]
  }]
}
```

`Events` usa `Id` como clave de combinación. `$add` actualiza una coincidencia o añade un evento. `"Events$remove": ["my_mod_exit"]` lo elimina por ID. Los eventos forman parte del parche del mapa. El editor, el validador y el atlas revisan condiciones, comandos, guiones compartidos y destinos.

Implementación en `RpgMap.Events`, `RpgMapEvent`, el gestor de interacción RPG y `mods/rpg_editor/src/Document/RpgMapDocument.Events.cs`.
