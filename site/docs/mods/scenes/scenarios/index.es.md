# Escenarios y DSL

Un archivo `.scenario` contiene comandos de diálogo, opciones y acciones. Para ejecutarlo al entrar en una escena, añade una cabecera de metadatos seguida de `---`. Un script que invoque directamente un objeto interactivo o un evento RPG puede omitir la cabecera.

## Estructura del archivo

```scenario
scene: target_scene_name
priority: 10
condition: QuestId.hasTag("tag_name")
save_allowed: true
is_one_run: false
light_use_time: true
---
# Script body starts after ---
background "path/to/bg"
text "- Hello, traveller." key=locale_key first=marao/smile
select "[What do you do?]" key=choice_key
option "Ask about the town" key=opt_1 -> :town
option "Leave" key=opt_2 -> :exit

:town
text "- The town is just down the road." key=town/directions
end

:exit
switch_scene home_outside
end
```

## Metadatos antes de `---`

| Campo | Tipo | Valor inicial | Significado |
| --- | --- | --- | --- |
| `scene` | `string` | — | ID de la escena de destino. Hace falta para registrar el archivo como evento de escena. |
| `channel` | `string` | `dialog` | `dialog` se ejecuta en la cola principal. `npc_barks_base` ejecuta `ambient`. Consulta [Escenarios ambientales de PNJ](background.md). |
| `priority` | `int` | `0` | Los valores menores se ejecutan antes. Todos los escenarios válidos pueden entrar en cola. |
| `after` | `string` | — | ID de un evento que debe ejecutarse primero. |
| `condition` | `expression` | — | Se ejecuta si la expresión es cierta. Consulta [Condiciones](dsl/conditions/). |
| `save_allowed` | `bool` | `false` | Usa `save_allowed: true` para permitir guardar en la escena. El resolutor actual activa el permiso con cualquier booleano válido, así que omite el campo si este escenario no debe concederlo. |
| `is_one_run` | `bool` | `false` | Registra el ID al completar un escenario de una sola ejecución. Las visitas posteriores omiten ese ID. |
| `light_use_time` | `bool` | — | Activa o desactiva la iluminación por hora del juego. Si se omite, se conserva el ajuste actual. |

## Ejemplos del juego

### Cocina predeterminada

```scenario
scene: home_kitchen
priority: 10
---
light_set [{"x":0.6731463,"y":0.4611617,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.13467516,"y":0.3151215,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### Cocina con el mod Cooking

```scenario
scene: home_kitchen
priority: 5
---
light_set [{"x":0.43052286,"y":0.5760054,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.103702,"y":0.26946074,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit
option "Cook" key=rooms/kitchen/opt_cook -> :cook

:exit
switch_scene home_vestibule
end

:cook
action toggle_cooking_workbench
end
```

El escenario de cocina con prioridad 5 entra en cola antes del original con prioridad 10. Al elegir salir se va al vestíbulo y se vacía la cola de la cocina. Si un script termina sin cambiar de escena, puede ejecutarse el siguiente evento en cola.

### Dormitorio con guardado habilitado

```scenario
scene: home_bedroom
save_allowed: true
priority: 10
---
select "Your bedroom. You can rest here." key=rooms/bedroom/prompt
option "Leave" key=rooms/bedroom/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### Evento interactivo de una sola ejecución

Este ejemplo procede de la suite de pruebas `interactives` de `interactive_base`.

```scenario
scene: interactives_test
priority: 10
is_one_run: true
---
interactive_add kitchen_lamp
end
```

Una vez completado el script de la lámpara, se omite en las visitas posteriores.

## Añadir o sustituir un escenario

El ID de un escenario es su nombre de archivo sin `.scenario`, independientemente de la subcarpeta. El historial, `after:` y Scenario Studio usan ese ID.

Para añadir un evento, elige un nombre único, como `my_novel_town_shop`, e indica el ID en `scene:`. Puede ser una escena de otro mod.

Para sustituirlo, usa el mismo nombre de archivo y declara el mod original en `depends`. Las dependencias se cargan antes. Gana la última definición del ID, aunque cambie de escena. El atlas de recursos marca proveedores en conflicto sin una dependencia.

## Cómo se construye la cola

Para `dialog`, el motor recopila los escenarios y clases `[SceneEvent]`, los ordena por `priority` y coloca cada dependencia `after:` antes del evento que la requiere. Omite los eventos únicos ya completados y los que no cumplen su condición. Los demás entran en cola por orden. Consulta [Escenas](../).
