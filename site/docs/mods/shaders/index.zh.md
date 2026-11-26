# 着色器

将 Godot `.gdshader` 和 `.gdshaderinclude` 文件放在模组的 `shaders/` 目录中。着色器 ID 是相对于 `shaders/` 的路径，不含扩展名。例如 `shaders/pixel_art.gdshader` 的 ID 是 `pixel_art`。

## `ui_base` 中的示例

| 着色器 | 用途 |
| --- | --- |
| `pixel_art.gdshader` | 用于材质的像素风采样。 |
| `pixel_art_post_process.gdshader` | 整个视口的像素化。 |
| `scene_transition.gdshader` | 带噪声和扭曲的动态过渡。 |
| `timed_sprite.gdshader` | 时段光照和局部光源，可使用深度图和反照率图。 |
| `interactive_highlight.gdshader` | 高亮交互物件。 |
| `avatar.gdshader` | 肖像描边和剪影模式。 |
| `default.gdshader` | 2D 元素的默认着色器。 |
| `effect_anim.gdshader` | 视觉效果动画。 |
| `noise_simplex.gdshaderinclude` | 单纯形噪声函数 `snoise(vec3)`。 |

## 从 C# 加载

使用 `Shaders` 时导入 `Cthangover.Core.Mods.Resolvers`。`Collect()` 按 ID 列出 `.gdshader`，`Resolve(name)` 加载着色器或返回 `null`，`TryGetCached(name)` 返回 Godot 中仍然有效的已加载着色器。

```csharp
if (node.Material is ShaderMaterial material && Shaders.Resolve("pixel_art") is Shader shader)
{
    material.Shader = shader;
}
```

## 覆盖与示例

多个模组提供同一着色器 ID 时，结果取决于[模组加载顺序](../load-order/)。`ShaderModReplacer.PatchScene` 用 `CanvasItem` 材质中原着色器的文件名查找模组资源，也会检查 `TextureRect` 和 `Sprite2D` 的纹理。使用相同文件名可替换现有着色器。

`PixelArtPostProcess` 通过全视口 `ColorRect` 使用 `pixel_art_post_process`，导出的 `PixelSize` 属性设置 `pixel_size` 参数。`cthangover_game` 的 `2d_cubism_*.gdshader` 用于遮罩和混合，约定见 `mods/cthangover_game/shaders/SHADER_CONTRACT.md`。

## 编写着色器

将示例保存为 `shaders/my_grayscale.gdshader`，然后将其赋给 Godot 材质，或通过 C# 加载 `my_grayscale`。

```glsl
shader_type canvas_item;

uniform float intensity : hint_range(0.0, 1.0) = 1.0;

void fragment() {
    vec4 color = texture(TEXTURE, UV);
    float gray = dot(color.rgb, vec3(0.299, 0.587, 0.114));
    COLOR = mix(color, vec4(gray, gray, gray, color.a), intensity);
}
```

## 共享着色器函数

把 `.gdshaderinclude` 与着色器放在一起，并使用相对路径包含。对于归档模组，加载器将着色器及包含文件解压到同一个缓存目录。运行示例前，把 `ui_base` 的 `noise_simplex.gdshaderinclude` 复制到你的 `shaders/`。

```glsl
shader_type canvas_item;
#include "noise_simplex.gdshaderinclude"

void fragment() {
    float noise = snoise(vec3(UV * 10.0, 0.0)) * 0.5 + 0.5;
    COLOR = vec4(vec3(noise), 1.0);
}
```
