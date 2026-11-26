# World map and travel zones

`map_base` adds a full-screen map with destinations that lead to scenes. Mods define the zones and their starting state. Scenarios can open, close, reveal, or hide them as the story advances.

## Zone files

Put an `Items` array in a JSON file under `map/` in your mod. The loader reads `map/*.json` in mod load order. A later definition with the same `ID` replaces the earlier one. This example simplifies two entries from `mods/cthangover_game/map/map.json`.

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

### Field reference

| Field | Meaning |
|---|---|
| `ID` | Zone ID used in actions and save data. Use the uppercase `ID` spelling. |
| `points` | Polygon vertices in map coordinates. Use three or more points for a painted and clickable area. |
| `title`, `description` | Locale keys for the title and optional card description. |
| `scene` | Destination scene ID. An empty or unknown ID keeps the destination locked. The current scene appears as the player's location. |
| `image`, `image_pos` | Optional marker asset and its position on the map. |
| `label_pos` | Optional position for a text label. A zone with this position and no marker is a plain inscription with no travel card or counter entry. |
| `locked`, `hidden` | Initial lock and visibility. A hidden zone is left off the map and counter. |

Coordinates are `[x, y]` pairs between 0 and 1 relative to the background. A destination can use a polygon without a marker. `MapWidget` loads the background resource `map`.

## Opening the map

The `map_base` manifest registers `map` as a panel in `ModBeforeUIPanel` with a toolbar button. `UiHost` instantiates `scenes/ui/map_widget.tscn`. The toolbar button toggles it. Escape, the close button, and a successful transition also close it.

## Scenario actions

Each action takes `zone_id`. The engine logs a warning if the zone is unknown.

| DSL | Effect |
|---|---|
| `action map.open_zone` | Opens travel to the zone when its scene is valid. |
| `action map.close_zone` | Locks travel to the zone. |
| `action map.show_zone` | Shows the zone. |
| `action map.hide_zone` | Hides the zone. |

```scenario
action map.open_zone zone_id=home
action map.show_zone zone_id=home_label
```

## Saving and editing

`MapZoneService` overlays the changed `open` and `visible` values on the file’s defaults. It publishes `MapZoneChangedEvent` on effective changes so the open map can refresh. `RuntimeSerializer` stores the overrides as `MapZones` in `__core__`. A new game clears them, and an untouched zone uses the latest authoring defaults.

Use `map_editor` to edit polygon, marker and label coordinates, choose the target scene, and preview the result through the actual map widget. Saving writes the chosen mod’s `map/*.json` and refreshes the runtime map. The editor and game use `MapZoneRules` and `MapZoneStyle`.

[Creating a custom tool](../editor_tools/tutorial.md)
