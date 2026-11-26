# RPG maps, objects and events

`rpg` adds a grid world to `shell2d_base`. Walk with WASD or the arrows, run with Shift, and use E/F on the object or event you face. Party members follow the leader and regroup after teleports. The leader’s `Charset` supplies the walking art. The separate travel overlay is covered in the [world map guide](../map/).

## Create a map

Put the example in `maps/meadow.json`. Include `rpg>=0.1.0`, a tile renderer and `village_pack>=0.1.0` in the mod or collection dependencies. Also define a logical scene named `my_meadow` and enter it with `switch_scene my_meadow` or make it the collection entry. The map ID matches the scene name and contains no `/`.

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

| Field | Meaning |
|---|---|
| `Width`, `Height`, `TileSize`, `PatchSize`, `Zoom` | Dimensions in cells, picture pixels per cell (32 by default), surface patch pixels (128), and view zoom (2). |
| `Legend` | One character per object ID. A period represents an empty cell. |
| `Ground`, `Structure` | Cell rows for surfaces and joined segments. |
| `Collision` | `.` uses object collision, `#` blocks and `o` forces passage. |
| `Strokes` | Ordered edits over the base rows. Patches merge strokes by `Id`. |
| `Spawn`, `Variant` | Initial `X`, `Y`, `Dir` and default object variant. |
| `Ambient`, `LightMode`, `Lights` | Lighting tint, `cycle`/`day`/`night`, and lights with radius in cells. |
| `Atmosphere`, `Effects` | Map atmosphere and additional profiles or painted masks. |
| `Events` | Invisible event rectangles. See the map event reference. |
| `Encounters` | Optional random battle settings read by `rpg__battles`. |

## Objects and placements

Define reusable `rpg_object` entities in `objects/` and put `rpg_placement` entities in `placements/`. Use `<map>/<local_id>` for placement IDs. `surface` uses `Surface`, `segment` uses `Segment` for connected walls or fences, `sprite` uses `Parts` and `Footprint`, and `actor` uses one cell with `Charset`, `Facing`, `Column` and an optional `Route`.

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

Surfaces are walkable by default, and other forms are solid. `Solid` can override the default. `Footprint.Size` gives width and height, and `Footprint.Solid` uses `#` to mark blocked cells. Explicit map collision takes priority. `Hidden` disables drawing, collision and interaction.

Use individual PNGs under `rpg_images/`. Each part can set `Id`, `Image` without extension, pixel `Crop`, cell `At` and `Size`, `Geometry`, projection filter `Only`, `DrawOrder` and `SortOffset`. `Anchor` sets the sorting and standing point in cells.

Objects can `Extends` another object and define named `Variants`. A placement adds its overrides over the object and selected variant. The last matching `States` entry wins and replaces the components it specifies. `self.opened` names the scoped flag `my_meadow/chest:opened` in this example.

`Interact` can run `Scenario` and inline `Commands` together, with scenario content first. The host preserves appended commands even if the shared scenario ends with `end`. For a direct move use `Teleport` with `Map`, `X`, `Y` and `Dir`.

## Battles and teleports

When both `rpg` and `turn_battle_base` are selected, the engine loads `rpg__battles`. `rpg.battle` starts a battle and returns to the saved map cell. Victory sets `win_flag` to `1`. In a placement interaction `win_flag=self.won` marks that placement. End the scenario after starting the battle.

```scenario
action rpg.battle enemies=rpg_wolf,rpg_slime win_flag=my_wolf_dead
end
```

Random encounters can use `"Encounters": {"Steps": 48, "Groups": ["rpg_slime", "rpg_slime,rpg_slime"]}` in the map. A step setting of 0 disables encounters. The teleport command belongs to `rpg` itself.

```scenario
action rpg.teleport map=rpg_village x=1 y=8 dir=right
end
```

## Rendering, editors and saves

Choose `tile.renderer: topdown` for a square top-down view or `tile.renderer: isometric` for the 2:1 diamond view. Include the corresponding `tile_topdown_base` or `tile_isometric_base` mod. Override the projection for a run with `--tile-renderer=isometric`. The maps use the same coordinates and event IDs in both views.

Use RPG Map Editor for grids, collision, effect masks, placements, events, and play from a selected cell. RPG Object Editor edits reusable objects, parts, states, variants and PNG imports. The editors use the game renderer and write edits to dependencies as patches in the chosen writable mod.

The `rpg` save slot holds `Position`. Story flags, including `self.` flags, are in the core `Flags` blob. Keep placement and event IDs stable across updates.

- [Scene definitions](../scenes/)
- [Effects](../effects/)
- [Map events](events.md)
- [Save data](../save/data-model.md)
- [Developer tools](../editor_tools/)
