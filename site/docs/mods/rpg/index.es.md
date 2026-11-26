# Mapas RPG, objetos y eventos

`rpg` añade un mundo cuadriculado a `shell2d_base`. Usa WASD o las flechas para andar, Mayús para correr y E/F para interactuar con el objeto o evento de enfrente. El grupo sigue al líder y se reúne tras un teletransporte. El `Charset` del líder aporta la animación. El panel de viaje está descrito en la [guía del mapa del mundo](../map/).

## Crear un mapa

Guarda el ejemplo en `maps/meadow.json`. Incluye `rpg>=0.1.0`, un renderizador de cuadrícula y `village_pack>=0.1.0` como dependencias o en la colección. Define la escena lógica `my_meadow` y entra con `switch_scene my_meadow` o configúrala como escena inicial. El ID del mapa coincide con el nombre de escena y carece de `/`.

```json
{
  "Kind": "rpg_map",
  "Items": [{
    "Id": "my_meadow", "Name": "my_game/meadow/name",
    "Width": 4, "Height": 3,
    "Legend": {"g": "village_pack/ground/grass"},
    "Ground": ["gggg", "gggg", "gggg"],
    "Collision": ["....", "....", "...."],
    "Spawn": {"X": 1, "Y": 1, "Dir": "Down"}
  }]
}
```

| Campo | Significado |
|---|---|
| `Width`, `Height`, `TileSize`, `PatchSize`, `Zoom` | Dimensiones en celdas, píxeles de imagen por celda (32), tamaño de bloque de material (128) y zoom (2). |
| `Legend` | Un carácter por ID de objeto. El punto representa una celda vacía. |
| `Ground`, `Structure` | Filas de celdas de superficie y segmentos conectados. |
| `Collision` | `.` toma la colisión del objeto, `#` bloquea y `o` fuerza el paso. |
| `Strokes` | Ediciones ordenadas sobre las filas base. Los parches fusionan los trazos por `Id`. |
| `Spawn`, `Variant` | `X`, `Y`, `Dir` iniciales y variante de objeto por defecto. |
| `Ambient`, `LightMode`, `Lights` | Tinte, modos `cycle`/`day`/`night` y luces con radio en celdas. |
| `Atmosphere`, `Effects` | Atmósfera del mapa y perfiles o máscaras pintadas adicionales. |
| `Events` | Rectángulos de eventos invisibles. Consulta la referencia de eventos de mapa. |
| `Encounters` | Configuración opcional de encuentros para `rpg__battles`. |

## Objetos y colocaciones

Guarda entidades reutilizables `rpg_object` en `objects/` y colocaciones `rpg_placement` en `placements/`. Usa `<map>/<local_id>` como ID. `surface` usa `Surface`, `segment` usa `Segment` para muros y vallas conectados, `sprite` usa `Parts` y `Footprint`, y `actor` ocupa una celda con `Charset`, `Facing`, `Column` y `Route` opcional.

```json
{
  "Kind": "rpg_placement",
  "Items": [{
    "Id": "my_meadow/chest",
    "Object": "village_pack/chest", "X": 2, "Y": 1,
    "Interact": {"Trigger": "Use", "Commands": [
      "text \"There is a note inside.\"", "flag self.opened 1", "end"
    ]}
  }]
}
```

Las superficies son transitables por defecto y las demás formas son sólidas. `Solid` puede cambiarlo. `Footprint.Size` da ancho y alto, y `Footprint.Solid` marca celdas bloqueadas con `#`. La colisión explícita del mapa tiene prioridad. `Hidden` desactiva dibujo, colisión e interacción.

Usa PNG individuales en `rpg_images/`. Cada parte puede tener `Id`, `Image` sin extensión, `Crop` en píxeles, `At` y `Size` en celdas, `Geometry`, filtro de proyección `Only`, `DrawOrder` y `SortOffset`. `Anchor` fija el punto de apoyo y orden en celdas.

Un objeto puede heredar otro con `Extends` y definir `Variants` con nombre. La colocación superpone sus datos al objeto y su variante. La última entrada de `States` que coincide sustituye sus componentes. En el ejemplo `self.opened` identifica la bandera `my_meadow/chest:opened`.

`Interact` puede ejecutar `Scenario` y `Commands` en línea, empezando por el guion. Los comandos añadidos se mantienen aunque el guion compartido termine con `end`. Usa `Teleport` con `Map`, `X`, `Y` y `Dir` para un traslado directo.

## Combate y teletransporte

Si se seleccionan `rpg` y `turn_battle_base`, el motor carga `rpg__battles`. `rpg.battle` inicia el combate y vuelve a la celda guardada. La victoria pone `win_flag` a `1`. En la interacción de una colocación, `win_flag=self.won` marca esa colocación. Termina el guion tras iniciar el combate.

```scenario
action rpg.battle enemies=rpg_wolf,rpg_slime win_flag=my_wolf_dead
end
```

Para encuentros aleatorios, añade al mapa `"Encounters": {"Steps": 48, "Groups": ["rpg_slime", "rpg_slime,rpg_slime"]}`. Con 0 pasos se desactivan. El comando de teletransporte pertenece a `rpg`.

```scenario
action rpg.teleport map=rpg_village x=1 y=8 dir=right
end
```

## Renderizado, editores y guardado

Usa `tile.renderer: topdown` para una vista superior con cuadrados o `tile.renderer: isometric` para rombos 2:1. Incluye `tile_topdown_base` o `tile_isometric_base` según corresponda. `--tile-renderer=isometric` cambia la proyección para una ejecución. Ambas vistas mantienen las mismas coordenadas e ID de eventos.

RPG Map Editor permite editar cuadrículas, colisión, máscaras, colocaciones y eventos, y probar el juego desde una celda. RPG Object Editor edita objetos, partes, estados y variantes e importa PNG. Ambos usan el renderizador del juego y guardan los cambios a dependencias como parches en el mod editable elegido.

La ranura `rpg` guarda `Position`. Las banderas de historia, incluidas las de `self.`, están en `Flags` del núcleo. Conserva los ID de colocaciones y eventos al actualizar.

- [Definición de escenas](../scenes/)
- [Efectos](../effects/)
- [Eventos del mapa](events.md)
- [Datos guardados](../save/data-model.md)
- [Herramientas de desarrollo](../editor_tools/)
