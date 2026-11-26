# Escenas

Una escena lógica asocia el ID de una ubicación con sus recursos iniciales y sus eventos. `switch_scene` navega al ID indicado. Las escenas Godot y las rutas registradas usan el mismo comando, pero las carga `GodotSceneService`.

## Definición de una escena

Este ejemplo es `mods/cthangover_game/scenes/home_kitchen.json`.

```json
{
  "name": "home_kitchen",
  "defaultBackground": "home/kitchen",
  "defaultAmbient": "",
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario"
}
```

| Campo | Significado |
| --- | --- |
| `name` | ID único de la escena, usado por `switch_scene`. |
| `defaultBackground` | Un ID o una lista de ID relativos a `backgrounds/`, sin extensión. Al entrar se elige uno al azar si hay varios. |
| `defaultAmbient` | ID del sonido en bucle, relativo a `sounds/`. Un valor vacío o nulo detiene el ambiente. La música se elige por separado. Consulta [Listas de reproducción](../musics/playlists/). |
| `defaultScenario` | Ruta a un `.scenario` desde la raíz de un mod. Solo se usa si la escena no tiene eventos candidatos. El cargador busca la ruta en los proveedores de mods. |
| `shell` | Tipo de contenedor opcional registrado por un mod. El valor predeterminado es `2d`. |
| `saveAllowed` | Usa `true` para permitir guardar en la ubicación aunque ningún escenario conceda permiso de guardado. |

## Navegación

Usa `switch_scene` directamente o como destino de una rama `option`.

```scenario
switch_scene home_vestibule
end
```

```scenario
select "[Where to?]" key=home_outside/prompt
option "Enter the house" key=home_outside/opt_enter -> :enter
option "To the town" key=home_outside/opt_town -> :town

:enter
switch_scene home_vestibule
end

:town
switch_scene town_entry
end
```

## Al entrar en una escena

En una escena lógica, el motor publica `scene_exited` para la escena anterior, vacía su cola y reúne los nuevos candidatos. Publica `scene_entered` en el [bus de eventos](../events/). Los suscriptores aplican el fondo (prioridad 0), el ambiente (5) y la música si se cargó `audio_base` (10).

El motor combina los archivos `.scenario` del canal `dialog` con las clases C# marcadas con `[SceneEvent]`. Ordena los eventos por `priority` ascendente y después por ID. Una dependencia nombrada en `after:` se coloca antes del evento que la menciona.

Se omiten los escenarios de una sola ejecución ya completados y los candidatos que no cumplen `condition:`. Los eventos válidos entran en cola en orden. Si el primero cambia de escena, la transición vacía su cola. `defaultScenario` se usa cuando no había candidatos antes del filtrado. Si quieres una alternativa al fallar una condición, añade un evento posterior con una condición adecuada.

Por ejemplo, `cooking` añade un menú de cocina con prioridad 5, antes del escenario de cocina de `cthangover_game` con prioridad 10. Al elegir salir se va a `home_vestibule` y se borran de la cola los demás eventos de la cocina.

## Añadir una ubicación

1. Crea `scenes/{name}.json` y añade los fondos y sonidos que uses.
2. Añade un `.scenario` con `scene: {name}` o usa `defaultScenario` si la ubicación no tiene eventos registrados. Una ubicación con solo objetos interactivos puede omitir ambos.
3. Añade `switch_scene {name}` a un escenario existente para llegar a la ubicación.
4. Para eventos definidos en código, usa una clase C# marcada con `[SceneEvent]`. Consulta [Metadatos de eventos de escena](../metadata/).
5. Para limitar un panel o capa a esta ubicación, añade `"scene": "{name}"` a su entrada `ui` en `manifest.json`.
