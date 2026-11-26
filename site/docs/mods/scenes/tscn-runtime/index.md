# Loading TSCN scenes at runtime

Cthangover can instantiate Godot 4 text scenes shipped in mod folders and ZIP packages. The loader reads them through `IModFileProvider` and constructs the supported nodes and resources when the game runs.

## From file to node tree

Use `TscnScenes.LoadAndBuild("scenes/my_scene.tscn")`. `TscnSceneResolver` resolves the path in mod order, reads the winning file, parses it through `TscnLexer` and `TscnParser`, and applies any scene patches. `SceneBuilder` creates the resources and node tree, resolves exported node references and connects signals. Each caller receives a fresh instance from the cached build.

Use mod-relative paths in resource entries. The resolver normalizes `res://` and on-disk forms such as `res://mods/<mod>/scenes/...`. When no mod provides a scene, the resolver can load a native `PackedScene`. Native text scenes with patches are built through the runtime pipeline. Binary `.scn` or `.escn` files use the native loader when available.

## Scene syntax

The format below combines a root, a styled button and an optional script. Keep the script class name aligned with its file name.

```ini
[gd_scene format=3]

[ext_resource type="Script" path="src/MyPanel.cs" id="1_script"]

[node name="MyPanel" type="Control"]
script = ExtResource("1_script")

[node name="StartButton" type="Button" parent="."]
text = "Start"
theme_override_font_sizes/font_size = 18

[connection signal="pressed" from="StartButton" to="." method="OnStart"]
```

| Section or field | Runtime meaning |
|---|---|
| `[gd_scene]` | Godot 4 text scene header. Editor identifiers such as `uid` and `load_steps` are metadata. |
| `[ext_resource]` | Resource type, path and scene-local ID. Packed scenes instantiate recursively. An exported `PackedScene` property receives a packed scene. |
| `[node]` | A named Godot type or an `instance=ExtResource(...)`. Parent paths are relative to the root. `groups` registers memberships and `node_paths` declares exported node bindings. |
| `[sub_resource]` | An inline resource. Built-in builders include `StyleBoxFlat`, `StyleBoxEmpty`, `ShaderMaterial`, `ImageTexture`, `Gradient`, `GradientTexture1D`, `Curve` and `FontFile`. |
| `[connection]` | Use a root-relative `from`, signal and method, with `to="."` as the destination. Optional `flags` are parsed. The runtime parser retains root destinations. Bind and unbind arguments are outside this format. |

Property values include scalars, node paths, string names, vectors, rectangles, colors, transforms, packed arrays, `ExtResource(...)` and `SubResource(...)`. The parser stores value descriptions and the builder converts them to Godot values. Check unusual resources or properties in the running game. The runtime implements a subset of Godot’s full scene format.

## Scripts and entry points

```csharp
using Godot;

public partial class MyPanel : Control
{
    public void OnStart()
    {
        GetNode<Button>("StartButton").Disabled = true;
    }
}
```

A `script = ExtResource(...)` reference to compiled C# lets `ScriptTypeRegistry` resolve a `Godot.Node` type. For an explicit callback after the runtime tree is built, set `__entry_point` on the root to a class implementing `ITscnSceneEntryPoint`. `OnSceneBuilt` runs after node paths and signals have been resolved. The resolver can duplicate a cached tree, so use node lifecycle methods for work that every instance must perform.

## Extending the builder

Implement `ISectionParser`, `IPropertyResolver`, `ISubResourceBuilder` or `IExtResourceBuilder` in a mod to add an extension. The corresponding assembly consumers register and unregister implementations with the mod. Use `TSCN` and `TSCN_BUILD` logs to inspect resolution and build failures.

- [Scene patches](../../patches/scenes.md)
- [C# source in mods](../../src/)
- [UI wrappers](../../wrappers/)
