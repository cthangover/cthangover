# Condiciones compartidas

Usa `condition:` para decidir si se puede iniciar un escenario. El mismo analizador sirve para `when`, `option … if=`, estados de objetos RPG y eventos de mapa. Una condición vacía se cumple. Los errores de sintaxis se registran y dan falso.

## Comprobar misiones

`quests_base` aporta condiciones de misión. Usa el ID y el nombre de miembro exactos. Una misión ausente da falso.

| Expresión | Significado |
| --- | --- |
| `QuestId.hasTag("tag")` | La misión tiene la etiqueta. |
| `QuestId.notHasTag("tag")` | La misión existe y carece de la etiqueta. |
| `QuestId.IsActive` | El estado es `Progress`. |
| `QuestId.Status <op> N` | Compara el estado numérico. `NotStarted` = 0, `Progress` = 1, `End` = 2. |
| `QuestId.DataStatus <op> N` | Compara el contador de progreso. |

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks
```

El ejemplo de Murakami se puede ejecutar después del combate con el lobo y antes de la etiqueta de victoria contra el jefe. Entra en cola junto a los demás eventos válidos. `priority` marca el orden y `after:` coloca antes las dependencias. Consulta [Escenarios](../../).

## Marcas de historia

Asigna una marca con `flag door open` o `ScenarioCondition.SetFlag`. Las marcas se guardan y se reinician en una partida nueva. `set` y `cset` crean variables de diálogo independientes. Consulta [Expresiones](../../expressions.md).

```scenario
condition: door_unlocked == "true"
condition: counter >= 3
condition: self.done == 1
```

Si ambos valores son enteros, funcionan todos los operadores de comparación. Los demás valores admiten `==` y `!=` exactos. Una marca ausente hace que `!=` sea cierto y las demás comparaciones falsas.

`self.done` lee la marca `done` de la instancia activa. Para un evento de mapa el ámbito es `<map>/<local_id>` y la clave guardada es `<scope>:done`. En un escenario ambiental lo define el rol de anclaje. `self.` fuera de un ámbito es un error. Consulta [Eventos RPG](../../../../rpg/events.md) y [Escenarios ambientales](../../background.md).

## Combinar condiciones

Las comparaciones usan `==`, `!=`, `>`, `>=`, `<` y `<=`. `true` y `false` son expresiones válidas. De mayor a menor precedencia, `!` niega, `&&` exige ambos lados y `||` exige al menos uno. Los paréntesis controlan el grupo.

```scenario
condition: !AwakeningQuest.hasTag("tutorial_done") && (AwakeningQuest.hasTag("woke_up") || AwakeningQuest.hasTag("in_alley"))
condition: AwakeningQuest.Status >= 2
condition: MainQuest.DataStatus >= 10
condition: AwakeningQuest.hasTag("met_marao") && boss_battle == "done"
```

## Condiciones de mods

| Expresión | Mod y propósito |
| --- | --- |
| `item('money/coin') >= 5` | `items_base` cuenta objetos del inventario. |
| `stat(cha) >= 5`, `stat('hero', cha) >= 5` | `stats_base` consulta un atributo del jugador o de un personaje. |
| `level() >= 2`, `level('hero') >= 2` | `stats_base` comprueba el nivel. |
| `archetype(warrior)`, `archetype('hero', warrior)` | `stats_base` comprueba la clase. |
| `equipped('classic/iron_sword')` | `equipment` comprueba un objeto equipado. El primer argumento opcional selecciona el personaje. |
| `near("guard", "player", 4)`, `can_hear("guard", "source")` | `npc_barks_base` comprueba distancia o audición mediante los roles ambientales. |

Un script con `get_condition_name()` y `evaluate(flags, args)` puede registrar un nombre como `gds.is_rain`. Se comprueba antes del analizador general de misiones. Los argumentos se pasan por índice de cadena. Consulta [Condiciones GDScript](../../../../src/gdscript/conditions.md).
