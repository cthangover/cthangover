# Scene patches

A mod can modify the `.tscn` scene at a given path with an inherited-scene patch. The patch lists the changes, while the runtime keeps the remaining scene data from the winning base file. Entity patches use a separate format. [Entity patches](index.md)

## Create a patch

In Godot, choose File → New Inherited Scene, select the base and save the result anywhere under the mod’s `patches/scenes/`. The root instances a `PackedScene` resource whose path identifies the target. The resolver recognises `scenes/menu/main_menu.tscn`, `res://scenes/menu/main_menu.tscn` and `res://mods/<mod>/scenes/menu/main_menu.tscn` for the same scene.

```ini
[gd_scene format=3]

[ext_resource type="PackedScene" path="res://mods/my_mod/scenes/menu/main_menu.tscn" id="1_target"]

[node name="MainMenuScene" instance=ExtResource("1_target")]
```

## Apply layers

The runtime first chooses the base scene by ordinary mod override order. It then applies patches in mod load order and sorts patch paths within each mod. Use file prefixes such as `00-` and `10-` to control order within a mod. Every layer sees the result of the previous layers.

For example, `shell2d_base` provides `scenes/ui/base_scene.tscn`. The `dialog_base` patch attaches the dialog script and inserts `DialogCanvas` at index 2 under `Scene`. `rpg` depends on `dialog_base` and inserts `RpgWorldHost` at the same index, putting the tile world beneath the dialog.

```ini
[gd_scene load_steps=4 format=3]

[ext_resource type="PackedScene" path="res://mods/shell2d_base/scenes/ui/base_scene.tscn" id="1_target"]
[ext_resource type="Script" path="res://mods/dialog_base/src/UI/Executable/ExecutableMainEventChain.cs" id="2_chain"]
[ext_resource type="PackedScene" path="res://scenes/ui/dialog_canvas.tscn" id="3_dialog"]

[node name="BaseScene" instance=ExtResource("1_target")]
script = ExtResource("2_chain")

[node name="DialogCanvas" parent="Scene" index="2" instance=ExtResource("3_dialog")]
```

## Operations

A node heading with `type=` or `instance=` adds a node. Without them, the heading overrides an existing path. The runtime logs and skips a missing override path. Write normal Godot operations in the editor and add reserved metadata in the `.tscn` when you need the other operations below.

| Operation | Syntax |
|---|---|
| Override the scene root or a property. | `key = value` |
| Add a node or instantiate a scene. | `type=` / `instance=ExtResource(...)` |
| Replace a script, change sibling order or replace node groups. | `script`, `index`, `groups` |
| Add or remove individual group names. | `metadata/_patch_add_groups` / `metadata/_patch_remove_groups` |
| Rebind exported node references. | `node_paths` / `NodePath(...)` |
| Remove a node or subresource. | `metadata/_patch_delete = true` |
| Delete descendants matching a path mask. | `metadata/_patch_delete_nodes` |
| Remove properties using a key or a mask. | `metadata/_patch_remove` |
| Remove connections by selector. | `metadata/_patch_remove_connections` |
| Remove unused external resources by ID. | `metadata/_patch_remove_ext_resources` |
| Delete unreferenced resources after all patch layers. | `metadata/_patch_gc = true` |
| Change the runtime entry point. | `__entry_point` |

```ini
[node name="TelegramLink" parent="."]
metadata/_patch_delete = true

[node name="LoadBtn" parent="MenuContainer"]
metadata/_patch_remove = PackedStringArray("theme_override_*")
```

Deleting a node removes its descendants, incident connections, and `NodePath` bindings into the subtree. The scene root must remain. Paths start at the root’s children. Masks use `*` for any sequence, including `/`, and `?` for one character. A removed property reverts to the default applied by Godot. Array values are replaced whole.

## Connections and resources

Use a normal `[connection ...]` section to add a connection. Use a path relative to the root in `from`, such as `Panel/Button`, and `to="."` for the destination. The runtime parser retains root targets. The builder checks the source signal and the destination method. To remove connections, set `_patch_remove_connections` on the patch root. Each selector requires `signal` plus `from` or `to`, and can also use `method` and `flags`. Omitted fields match any value.

```ini
[connection signal="pressed" from="MenuContainer/LoadBtn" to="." method="_on_load_pressed"]
```

```ini
[node name="MainMenuScene" instance=ExtResource("1_target")]
metadata/_patch_remove_connections = PackedStringArray(
    "from=MenuContainer/LoadBtn;signal=pressed",
    "to=.;signal=quit"
)
```

The runtime reuses an external resource with the same type and path. If a new resource ID collides with a different resource, it generates a `_pN` suffix and rewrites references. `_patch_gc` collects unused external and subresources once after all layers.

## Debug the effective scene

Godot’s editor shows an individual inherited scene. To inspect the result of several mods, use `ScenePatchDebug.DumpEffective(scene, label)` and the `TSCN` log category. Keep node paths stable when other mods address them. The patch format targets text `.tscn` scenes. Patching a native scene sends it through the runtime scene builder.
