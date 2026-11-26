# 셰이더

Godot의 `.gdshader`와 `.gdshaderinclude` 파일을 모드의 `shaders/`에 넣습니다. ID는 `shaders/` 기준 상대 경로에서 확장자를 뺀 값입니다. 예를 들어 `shaders/pixel_art.gdshader`의 ID는 `pixel_art`입니다.

## `ui_base` 예제

| 셰이더 | 용도 |
| --- | --- |
| `pixel_art.gdshader` | 머티리얼에 쓰는 픽셀 아트 샘플링. |
| `pixel_art_post_process.gdshader` | 뷰포트 전체를 픽셀화. |
| `scene_transition.gdshader` | 노이즈와 왜곡을 사용하는 장면 전환. |
| `timed_sprite.gdshader` | 시간대 조명과 국소 광원에 사용하며 깊이 맵과 알베도 맵을 추가할 수 있습니다. |
| `interactive_highlight.gdshader` | 상호작용 오브젝트 강조. |
| `avatar.gdshader` | 초상화 윤곽과 실루엣 모드. |
| `default.gdshader` | 2D 요소용 기본 셰이더. |
| `effect_anim.gdshader` | 시각 효과 애니메이션. |
| `noise_simplex.gdshaderinclude` | 심플렉스 노이즈 함수 `snoise(vec3)`. |

## C#에서 로드

`Shaders`를 쓰려면 `Cthangover.Core.Mods.Resolvers`를 가져오세요. `Collect()`는 `.gdshader`를 ID별로 나열하고 `Resolve(name)`은 셰이더 또는 `null`을 반환합니다. `TryGetCached(name)`은 Godot에서 여전히 유효한 로드된 셰이더를 반환합니다.

```csharp
if (node.Material is ShaderMaterial material && Shaders.Resolve("pixel_art") is Shader shader)
{
    material.Shader = shader;
}
```

## 덮어쓰기와 예제

같은 ID를 여러 모드가 제공하면 [모드 로드 순서](../load-order/)에 따릅니다. `ShaderModReplacer.PatchScene`은 `CanvasItem` 머티리얼이 사용하던 셰이더의 파일 이름으로 모드 리소스를 찾습니다. `TextureRect`와 `Sprite2D`의 텍스처도 확인합니다. 기존 셰이더를 바꾸려면 같은 파일 이름을 사용하세요.

`PixelArtPostProcess`는 뷰포트 전체 `ColorRect`에 `pixel_art_post_process`를 적용합니다. 내보낸 프로퍼티 `PixelSize`가 `pixel_size`를 설정합니다. `cthangover_game`의 `2d_cubism_*.gdshader`는 마스크와 혼합에 쓰이며 규약은 `mods/cthangover_game/shaders/SHADER_CONTRACT.md`에 있습니다.

## 셰이더 만들기

예제를 `shaders/my_grayscale.gdshader`로 저장하고 Godot 머티리얼에 할당하거나 C#에서 `my_grayscale`을 로드합니다.

```glsl
shader_type canvas_item;

uniform float intensity : hint_range(0.0, 1.0) = 1.0;

void fragment() {
    vec4 color = texture(TEXTURE, UV);
    float gray = dot(color.rgb, vec3(0.299, 0.587, 0.114));
    COLOR = mix(color, vec4(gray, gray, gray, color.a), intensity);
}
```

## 셰이더 함수 공유

`.gdshaderinclude` 파일을 셰이더 옆에 두고 상대 경로로 포함하세요. 아카이브 모드에서는 로더가 셰이더와 포함 파일을 같은 캐시 디렉터리에 풉니다. 이 예제에서는 `ui_base`의 `noise_simplex.gdshaderinclude`를 내 모드의 `shaders/`에 복사합니다.

```glsl
shader_type canvas_item;
#include "noise_simplex.gdshaderinclude"

void fragment() {
    float noise = snoise(vec3(UV * 10.0, 0.0)) * 0.5 + 0.5;
    COLOR = vec4(vec3(noise), 1.0);
}
```
