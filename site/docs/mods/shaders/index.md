# Shaders

Put Godot `.gdshader` and `.gdshaderinclude` files in your mod's `shaders/` folder. The resolver names a shader by its path relative to `shaders/` without the extension. For example, `shaders/pixel_art.gdshader` is `pixel_art`.

## Examples from `ui_base`

| Shader | Use |
| --- | --- |
| `pixel_art.gdshader` | Pixel-art sampling for a material. |
| `pixel_art_post_process.gdshader` | Viewport-wide pixelation. |
| `scene_transition.gdshader` | Animated transition with noise and distortion. |
| `timed_sprite.gdshader` | Time-of-day lighting and local lights with optional depth and albedo maps. |
| `interactive_highlight.gdshader` | Highlight for interactive objects. |
| `avatar.gdshader` | Portrait outline and silhouette mode. |
| `default.gdshader` | Default canvas item shader. |
| `effect_anim.gdshader` | Animation for visual effects. |
| `noise_simplex.gdshaderinclude` | Simplex noise helper `snoise(vec3)`. |

## Load a shader from C#

Import `Cthangover.Core.Mods.Resolvers` for `Shaders`. `Collect()` lists `.gdshader` entries by ID, `Resolve(name)` loads one or returns `null`, and `TryGetCached(name)` returns an already loaded shader if Godot still considers it valid.

```csharp
if (node.Material is ShaderMaterial material && Shaders.Resolve("pixel_art") is Shader shader)
{
    material.Shader = shader;
}
```

## Overrides and examples

If two mods provide the same shader ID, the [mod load order](../load-order/) determines the result. `ShaderModReplacer.PatchScene` matches the original filename of a `CanvasItem` material's shader against the mod collection. It also checks textures on `TextureRect` and `Sprite2D`. Use the same filename when replacing an existing shader.

`PixelArtPostProcess` uses a full-viewport `ColorRect` with `pixel_art_post_process`. Its exported `PixelSize` sets the `pixel_size` uniform. `cthangover_game` ships `2d_cubism_*.gdshader` for masking and blend modes. See `mods/cthangover_game/shaders/SHADER_CONTRACT.md` for their contracts.

## Write a shader

Save this example as `shaders/my_grayscale.gdshader`, then attach the shader to a Godot material or resolve `my_grayscale` from C#.

```glsl
shader_type canvas_item;

uniform float intensity : hint_range(0.0, 1.0) = 1.0;

void fragment() {
    vec4 color = texture(TEXTURE, UV);
    float gray = dot(color.rgb, vec3(0.299, 0.587, 0.114));
    COLOR = mix(color, vec4(gray, gray, gray, color.a), intensity);
}
```

## Sharing shader functions

Keep a `.gdshaderinclude` alongside the shader and use a relative include. For archived mods the loader extracts the shader and its includes to the same cache directory. This example assumes you have copied `noise_simplex.gdshaderinclude` from `ui_base` into your mod's `shaders/`.

```glsl
shader_type canvas_item;
#include "noise_simplex.gdshaderinclude"

void fragment() {
    float noise = snoise(vec3(UV * 10.0, 0.0)) * 0.5 + 0.5;
    COLOR = vec4(vec3(noise), 1.0);
}
```
