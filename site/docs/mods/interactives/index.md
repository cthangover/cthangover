# Interactive objects

`interactive_base` loads clickable objects from `.json` files under `interactives/`, including subdirectories. Each file has an `Items` array. A later mod can replace a definition with the same ID. `dialog_base` provides the scenario commands and click-dialog runner.

## Example from the project

This definition is from `interactive_base`'s `interactives` test suite. Place your own textures and scenario files in the owning mod. For RPG maps and placements, see [RPG events](../rpg/events.md).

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

## Definition fields

| Field | Meaning |
| --- | --- |
| `id` | ID used by scenario commands. |
| `texture` | Texture key without an extension. The visual fills the content area, so use transparency outside the object. |
| `layer`, `zIndex` | `background`, `foreground` (default) or `ui`, with integer `zIndex` inside the layer. |
| `enabled`, `visible` | Initial input and visibility flags. Both default to `true`. |
| `cursor` | Optional Godot cursor name such as `PointingHand`. |
| `hitArea` | Collider geometry described below. Omit it to make the whole content area clickable. |
| `highlight` | Optional hover settings. Defaults within this object are color `#FFFF0033`, scale `1.02`, duration `0.15` seconds. |
| `actions` | Pointer actions. `onClick.scenario` runs a `.scenario` from the owning mod. `onClick.commands` is an array of inline DSL lines. With both, the runner appends commands after reading the scenario. `onHoverEnter` and `onHoverLeave` are inline DSL strings. |

## Hit area

Coordinates are normalized to the content area. `(0,0)` is top left and `(1,1)` is bottom right.

| Shape | Parameters |
| --- | --- |
| `rect` | `x`, `y` mark the top left. `width` and `height` each default to `0.1`. This is the default type. |
| `circle` | `x`, `y` mark the center. `radius` defaults to `0.05` of the smaller content dimension. |
| `polygon` | At least three `vertices`, each an object with `x` and `y`. |

## Scenario commands

| Command | Effect |
| --- | --- |
| `interactive_add kitchen_lamp` | Create a clickable object by definition ID. |
| `interactive_set kitchen_lamp enabled=false visible=true` | Set `enabled` and/or `visible`. |
| `interactive_remove kitchen_lamp` | Remove one object by ID. |
| `interactive_clear` | Remove every current interactive object. |

Choose the layer in the JSON definition. The current `interactive_add` parser accepts `layer` as a named argument but its executor uses the definition.
