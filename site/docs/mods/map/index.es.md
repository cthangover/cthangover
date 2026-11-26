# Mapa del mundo y zonas de viaje

`map_base` añade un mapa a pantalla completa con destinos que llevan a escenas. Los mods definen las zonas y su estado inicial. Los guiones pueden abrirlas, cerrarlas, mostrarlas u ocultarlas a medida que avanza la historia.

## Archivos de zonas

Coloca una lista `Items` en un JSON de la carpeta `map/` del mod. El cargador lee `map/*.json` en orden de carga. Una definición posterior con el mismo `ID` sustituye a la anterior. El ejemplo simplifica dos entradas de `mods/cthangover_game/map/map.json`.

```json
{
  "Items": [
    {
      "ID": "home",
      "points": [[0.59, 0.26], [0.62, 0.24], [0.61, 0.19], [0.56, 0.20]],
      "scene": "home_outside",
      "description": "mapzone/home/info",
      "locked": false,
      "hidden": false
    },
    {
      "ID": "home_label",
      "title": "mapzone/home",
      "label_pos": [0.60, 0.15]
    }
  ]
}
```

### Referencia de campos

| Campo | Significado |
|---|---|
| `ID` | ID de la zona para acciones y partidas guardadas. Escribe `ID` en mayúsculas. |
| `points` | Vértices del polígono. Usa al menos tres puntos para dibujar un área seleccionable. |
| `title`, `description` | Claves de traducción del título y de la descripción opcional en la tarjeta. |
| `scene` | ID de la escena de destino. Un ID vacío o desconocido mantiene cerrada la zona. La escena actual se marca como ubicación del jugador. |
| `image`, `image_pos` | Recurso opcional para el marcador y su posición. |
| `label_pos` | Posición opcional de una etiqueta. Con esta posición y sin marcador, la zona es un rótulo que carece de tarjeta de viaje y queda fuera del contador. |
| `locked`, `hidden` | Bloqueo y visibilidad iniciales. Las zonas ocultas quedan fuera del mapa y el contador. |

Las coordenadas son pares `[x, y]` entre 0 y 1 con respecto al fondo. Un destino puede usar un polígono sin marcador. `MapWidget` carga el recurso de fondo `map`.

## Abrir el mapa

El manifiesto de `map_base` registra el panel `map` en `ModBeforeUIPanel` y le asigna un botón de la barra. `UiHost` crea `scenes/ui/map_widget.tscn`. El botón muestra u oculta el mapa. Escape, el botón de cierre y una transición completada también lo cierran.

## Acciones de guion

Cada acción recibe `zone_id`. El motor registra un aviso si desconoce la zona.

| DSL | Efecto |
|---|---|
| `action map.open_zone` | Abre el viaje a la zona si la escena es válida. |
| `action map.close_zone` | Cierra el viaje. |
| `action map.show_zone` | Muestra la zona. |
| `action map.hide_zone` | Oculta la zona. |

```scenario
action map.open_zone zone_id=home
action map.show_zone zone_id=home_label
```

## Guardado y edición

`MapZoneService` aplica los cambios `open` y `visible` sobre los valores iniciales. Al cambiar el estado efectivo publica `MapZoneChangedEvent` para actualizar el mapa abierto. `RuntimeSerializer` guarda los cambios como `MapZones` en `__core__`. Una partida nueva los borra. Las zonas intactas usan los valores más recientes del JSON.

Usa `map_editor` para editar las coordenadas del polígono, el marcador y la etiqueta, elegir la escena y previsualizar el resultado en el componente real. Al guardar se escribe en `map/*.json` del mod elegido y se actualiza el mapa en ejecución. El editor y el juego usan `MapZoneRules` y `MapZoneStyle`.

[Crear una herramienta personalizada](../editor_tools/tutorial.md)
