# Objetos interactivos

`interactive_base` carga objetos pulsables desde `.json` en `interactives/` y sus subdirectorios. Cada archivo contiene `Items`. Un mod posterior puede sustituir una definición con el mismo ID. `dialog_base` aporta los comandos y ejecuta el diálogo al pulsar.

## Ejemplo del proyecto

La definición viene de la suite `interactives` de `interactive_base`. Pon tus texturas y escenarios en el mod propietario. Para mapas y colocaciones RPG, consulta [Eventos RPG](../rpg/events.md).

```json
{
  "Items": [{
    "id": "kitchen_lamp",
    "texture": "lamp",
    "layer": "foreground",
    "zIndex": 10,
    "hitArea": {
      "type": "rect",
      "x": 0.68,
      "y": 0.40,
      "width": 0.08,
      "height": 0.08
    },
    "highlight": {
      "color": "#FFFF0033",
      "scale": 1.1,
      "duration": 0.12
    },
    "cursor": "PointingHand",
    "actions": {
      "onClick": {
        "scenario": "scenarios/kitchen_clicked.scenario"
      },
      "onHoverEnter": "set cursor_hint Кликни_лампу",
      "onHoverLeave": "set cursor_hint \"\""
    }
  }]
}
```

## Campos de definición

| Campo | Significado |
| --- | --- |
| `id` | ID usado en comandos. |
| `texture` | Clave de textura sin extensión. La imagen cubre toda el área de contenido. Usa transparencia fuera del objeto. |
| `layer`, `zIndex` | `background`, `foreground` (predeterminado) o `ui`, con `zIndex` entero dentro de la capa. |
| `enabled`, `visible` | Estado inicial de entrada y visibilidad. Ambos son `true` por defecto. |
| `cursor` | Cursor opcional de Godot, como `PointingHand`. |
| `hitArea` | Geometría pulsable descrita abajo. Si se omite, se puede pulsar toda el área. |
| `highlight` | Resaltado opcional. Dentro del objeto los valores iniciales son color `#FFFF0033`, escala `1.02` y duración `0.15` segundos. |
| `actions` | Acciones del puntero. `onClick.scenario` ejecuta un `.scenario` del mod propietario. `onClick.commands` es una lista de líneas DSL. Si hay ambos, el ejecutor añade las líneas tras leer el escenario. `onHoverEnter` y `onHoverLeave` son cadenas DSL. |

## Área pulsable

Las coordenadas se normalizan al área de contenido. `(0,0)` es arriba a la izquierda y `(1,1)` abajo a la derecha.

| Forma | Parámetros |
| --- | --- |
| `rect` | `x`, `y` indican la esquina superior izquierda. `width` y `height` valen `0.1` por defecto. Es el tipo predeterminado. |
| `circle` | `x`, `y` indican el centro. `radius` es por defecto `0.05` de la dimensión menor. |
| `polygon` | Al menos tres `vertices`, cada uno con `x` e `y`. |

## Comandos de escenario

| Comando | Efecto |
| --- | --- |
| `interactive_add kitchen_lamp` | Crear un objeto por su ID de definición. |
| `interactive_set kitchen_lamp enabled=false visible=true` | Cambiar `enabled`, `visible` o ambos. |
| `interactive_remove kitchen_lamp` | Quitar un objeto por ID. |
| `interactive_clear` | Quitar todos los objetos interactivos actuales. |

Elige la capa en JSON. Actualmente el analizador acepta `layer` en `interactive_add`, pero el ejecutor usa el valor de la definición.
