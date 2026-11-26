# Guiones de fondo de NPC

`npc_barks_base` ejecuta varios programas `.scenario` a la vez en un mapa RPG. Los NPC hablan con bocadillos mientras el jugador puede seguir andando. Cada ejecución tiene su propio `DialogRuntime`, variables, esperas y depurador, y usa el analizador de `dialog_base`.

![Dos conversaciones en las puertas de Junior Reaper & Paper Grief](/img/docs/npc-concurrent.png)

## Crear una conversación

Añade `npc_barks_base` a la colección, coloca los actores indicados y guarda el archivo en `scenarios/ambient/greeting.scenario`. Su ID es `ambient/greeting`. Usa `key=` para traducir las líneas en los archivos de localización del mod.

```scenario
scene: my_meadow
channel: ambient
actor.guard: my_meadow/guard
anchor: guard
condition: near("guard", "player", 4)
cooldown: 30
once: false
priority: 0
---
:greet
action npc.look who=guard target=player
text "Good evening." who=guard duration=3 cue=guard_greeting
end
```

| Cabecera | Significado |
|---|---|
| `channel: ambient` | Selecciona la ejecución de fondo. Sin ella se usa el diálogo modal. |
| `scene` | ID de la escena lógica. |
| `actor.<role>` | Participante obligatorio. Su ID completo empieza por `<scene>/`. |
| `anchor` | Hablante por defecto y ámbito de `self.`. Se usa el primer rol declarado si se omite. |
| `condition` | Condición evaluada antes de iniciar. |
| `cooldown` | Segundos de espera tras terminar. Debe ser un número finito y no negativo. El valor inicial es 30. |
| `once` | Con `true`, al terminar con éxito se impiden nuevas ejecuciones. El valor por defecto es `false`. |
| `priority` | Se prueban primero los valores menores. Los empates se ordenan por ID. |
| `variation` | Grupo opcional de conversaciones alternativas en la misma escena. |
| `on`, `cue`, `source_actor` | Fase del diálogo, señal obligatoria y filtro opcional por ID exacto del hablante. |

Los actores deben estar visibles, quietos y disponibles. La ejecución reserva a todos los participantes y pausa sus rutas. Pueden coexistir hasta 32 conversaciones con actores distintos. Usar E/F sobre un participante interrumpe su conversación para dar paso a la interacción del jugador.

Con `variation`, indica el mismo grupo en varios archivos. El director baraja sus ID y retira una entrada de la ronda cuando se inicia. El grupo comparte un intervalo de espera, incluida una pausa breve tras una interrupción. Véase el grupo `market_prices` de `junior_reaper_paper_grief`.

## Comandos y condiciones

Se admiten `text`, `ptext`, `when`, `goto`, `delay`, `flag`, `set`, `cset`, `end` y `action npc.look`. El diálogo espera el tiempo de lectura y rechaza `wait=false`. `who=` selecciona un rol reservado. `duration=` indica segundos positivos, con una estimación de 2 a 8 si se omite. `npc.look` mantiene al actor mirando al objetivo.

`near("guard", "player", 4)` comprueba una distancia de hasta cuatro celdas en mapas RPG. El radio debe ser un entero entre 0 y 1000. `visible("guard")` comprueba visibilidad lógica, `moving("player")` detecta movimiento y `can_hear("guard", "source")` comprueba el alcance de ocho celdas. `player` y `source` son roles reservados. `source` corresponde a quien disparó la reacción. Otros entornos pueden definir su propia geometría y audición con `BarkSpatialWorld`.

`when` también admite `wait=true` con un `timeout` positivo y finito. Espera la condición, sigue la flecha al cumplirse o toma `else=` cuando vence el plazo. Si falta el destino correspondiente, continúa en la línea siguiente. Esta forma también funciona en el diálogo modal.

```scenario
when "!near(\"guard\", \"player\", 5)" wait=true timeout=8 else=still_here -> :left
:still_here
text "Still here?" who=guard
end
:left
text "There they go." who=guard
end
```

## Reaccionar al diálogo

`cue=` en una línea publica eventos. Un segundo guion puede escuchar `speech.started` o `speech.finished` y filtrar el origen con `source_actor`.

```scenario
scene: my_meadow
channel: ambient
actor.vendor: my_meadow/vendor
on: speech.finished
cue: guard_greeting
source_actor: my_meadow/guard
condition: can_hear("vendor", "source")
cooldown: 30
---
:reply
action npc.look who=vendor target=source
text "Evening!" who=vendor duration=2
end
```

Las reacciones se procesan en una actualización posterior. El director descarta duplicados, eventos de otra sesión o de más de dos segundos de simulación y cadenas de reacción de profundidad superior a ocho. `speech.interrupted` se publica como fase independiente. Las reacciones usan las dos fases anteriores.

## Parchear un bloque con etiqueta

Coloca el parche en `patches/scenarios/` y declara una dependencia del mod dueño del guion. `replace` conserva la etiqueta y sustituye el cuerpo hasta la siguiente. `remove: greet` elimina el bloque. `append_blocks: true` añade bloques con etiqueta tras un cuerpo que termina en `end`. El compilador rechaza etiquetas duplicadas y saltos a etiquetas ausentes.

```scenario
patch_of: ambient/greeting
replace: greet
---
text "The market closes soon." who=guard duration=3
end
```

## Edición y partidas guardadas

Scenario Editor valida y previsualiza ejecuciones de fondo. Guardar publica los cambios para las ejecuciones posteriores. La pestaña Background de Scenario Studio muestra definiciones y ejecuciones activas. Permite pausar, avanzar paso a paso, continuar, adelantar el reloj, detener o reiniciar una ejecución. Los puntos de interrupción usan el ID de origen y la selección usa el ID de ejecución.

![Scenario Studio muestra una ejecución de fondo activa](/img/docs/npc-studio.png)

Los menús bloqueantes pausan la simulación y la lectura. Las herramientas de edición pueden observar sin pausar y Studio también ofrece una pausa global. Salir de la escena o recargar el mundo o los mods libera a los actores. `History` en la ranura `npc_barks_base` guarda ID completados, intervalos de espera y el estado de variantes. Las ejecuciones activas y los eventos son transitorios. Una ejecución interrumpida queda sin marca de completada. Las banderas de historia se guardan como siempre.
