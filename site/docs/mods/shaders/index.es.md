# Sombreadores

Coloca los archivos Godot `.gdshader` y `.gdshaderinclude` en `shaders/` de tu mod. El ID es la ruta relativa a `shaders/` sin extensión. Por ejemplo, el ID de `shaders/pixel_art.gdshader` es `pixel_art`.

## Ejemplos de `ui_base`

| Sombreador | Uso |
| --- | --- |
| `pixel_art.gdshader` | Muestreo de píxel para un material. |
| `pixel_art_post_process.gdshader` | Pixelado de toda la vista. |
| `scene_transition.gdshader` | Transición animada con ruido y distorsión. |
| `timed_sprite.gdshader` | Iluminación según la hora y luces locales con mapas opcionales de profundidad y albedo. |
| `interactive_highlight.gdshader` | Resaltado de objetos interactivos. |
| `avatar.gdshader` | Contorno y modo de silueta de retratos. |
| `default.gdshader` | Sombreador base para elementos 2D. |
| `effect_anim.gdshader` | Animación de efectos visuales. |
| `noise_simplex.gdshaderinclude` | Función de ruido simplex `snoise(vec3)`. |

## Cargar desde C#

Importa `Cthangover.Core.Mods.Resolvers` para usar `Shaders`. `Collect()` enumera `.gdshader` por ID, `Resolve(name)` carga uno o devuelve `null` y `TryGetCached(name)` devuelve un sombreador cargado si su objeto sigue siendo válido en Godot.

```csharp
if (node.Material is ShaderMaterial material && Shaders.Resolve("pixel_art") is Shader shader)
{
    material.Shader = shader;
}
```

## Sustituciones y ejemplos

Si dos mods proporcionan el mismo ID, decide el [orden de carga de mods](../load-order/). `ShaderModReplacer.PatchScene` busca el nombre de archivo original del sombreador de un material `CanvasItem` en la colección de mods. También comprueba las texturas de `TextureRect` y `Sprite2D`. Usa el mismo nombre para sustituir un sombreador.

`PixelArtPostProcess` usa un `ColorRect` de toda la vista con `pixel_art_post_process`. Su propiedad exportada `PixelSize` ajusta `pixel_size`. `cthangover_game` incluye `2d_cubism_*.gdshader` para máscaras y modos de mezcla. Sus convenciones se explican en `mods/cthangover_game/shaders/SHADER_CONTRACT.md`.

## Escribir un sombreador

Guarda el ejemplo como `shaders/my_grayscale.gdshader` y asigna el sombreador a un material de Godot o carga `my_grayscale` desde C#.

```glsl
shader_type canvas_item;

uniform float intensity : hint_range(0.0, 1.0) = 1.0;

void fragment() {
    vec4 color = texture(TEXTURE, UV);
    float gray = dot(color.rgb, vec3(0.299, 0.587, 0.114));
    COLOR = mix(color, vec4(gray, gray, gray, color.a), intensity);
}
```

## Compartir funciones

Coloca el `.gdshaderinclude` junto al sombreador y usa una ruta relativa. Para mods comprimidos, el cargador extrae el sombreador y sus inclusiones al mismo directorio de caché. Para este ejemplo copia `noise_simplex.gdshaderinclude` de `ui_base` a `shaders/` de tu mod.

```glsl
shader_type canvas_item;
#include "noise_simplex.gdshaderinclude"

void fragment() {
    float noise = snoise(vec3(UV * 10.0, 0.0)) * 0.5 + 0.5;
    COLOR = vec4(vec3(noise), 1.0);
}
```
