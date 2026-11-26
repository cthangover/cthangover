# Шейдеры

Помещайте файлы Godot `.gdshader` и `.gdshaderinclude` в папку `shaders/` мода. ID шейдера — путь относительно `shaders/` без расширения. Например, для `shaders/pixel_art.gdshader` это `pixel_art`.

## Примеры из `ui_base`

| Шейдер | Назначение |
| --- | --- |
| `pixel_art.gdshader` | Пиксельная выборка для материала. |
| `pixel_art_post_process.gdshader` | Пикселизация всего окна просмотра. |
| `scene_transition.gdshader` | Переход с шумом и искажением. |
| `timed_sprite.gdshader` | Освещение по времени суток и локальные источники света с необязательными картами глубины и альбедо. |
| `interactive_highlight.gdshader` | Подсветка интерактивных объектов. |
| `avatar.gdshader` | Контур и силуэт портрета. |
| `default.gdshader` | Базовый шейдер для 2D-элементов. |
| `effect_anim.gdshader` | Анимация визуальных эффектов. |
| `noise_simplex.gdshaderinclude` | Функция симплексного шума `snoise(vec3)`. |

## Загрузка шейдера из C#

Для `Shaders` подключите `Cthangover.Core.Mods.Resolvers`. `Collect()` перечисляет `.gdshader` по ID, `Resolve(name)` загружает шейдер или возвращает `null`, а `TryGetCached(name)` возвращает уже загруженный шейдер, пока объект действителен в Godot.

```csharp
if (node.Material is ShaderMaterial material && Shaders.Resolve("pixel_art") is Shader shader)
{
    material.Shader = shader;
}
```

## Переопределения и примеры

При совпадении ID результат определяет [порядок загрузки модов](../load-order/). `ShaderModReplacer.PatchScene` ищет исходное имя файла шейдера материала `CanvasItem` в коллекции модов. Также проверяются текстуры в `TextureRect` и `Sprite2D`. Для замены используйте то же имя файла.

`PixelArtPostProcess` использует `ColorRect` на всё окно просмотра с `pixel_art_post_process`. Экспортируемое свойство `PixelSize` задаёт параметр `pixel_size`. В `cthangover_game` шейдеры `2d_cubism_*.gdshader` отвечают за маски и режимы наложения. Их соглашения описаны в `mods/cthangover_game/shaders/SHADER_CONTRACT.md`.

## Собственный шейдер

Сохраните пример как `shaders/my_grayscale.gdshader`, затем назначьте его материалу Godot или загрузите `my_grayscale` из C#.

```glsl
shader_type canvas_item;

uniform float intensity : hint_range(0.0, 1.0) = 1.0;

void fragment() {
    vec4 color = texture(TEXTURE, UV);
    float gray = dot(color.rgb, vec3(0.299, 0.587, 0.114));
    COLOR = mix(color, vec4(gray, gray, gray, color.a), intensity);
}
```

## Общие функции

Храните `.gdshaderinclude` рядом с шейдером и используйте относительный путь. Для архивных модов загрузчик извлекает шейдер и подключаемые файлы в один каталог кеша. Для примера скопируйте `noise_simplex.gdshaderinclude` из `ui_base` в `shaders/` своего мода.

```glsl
shader_type canvas_item;
#include "noise_simplex.gdshaderinclude"

void fragment() {
    float noise = snoise(vec3(UV * 10.0, 0.0)) * 0.5 + 0.5;
    COLOR = vec4(vec3(noise), 1.0);
}
```
