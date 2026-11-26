# Shader

Đặt tệp `.gdshader` và `.gdshaderinclude` của Godot trong `shaders/` của mod. ID là đường dẫn tính từ `shaders/` bỏ phần mở rộng. Ví dụ ID của `shaders/pixel_art.gdshader` là `pixel_art`.

## Ví dụ từ `ui_base`

| Shader | Công dụng |
| --- | --- |
| `pixel_art.gdshader` | Lấy mẫu pixel art cho vật liệu. |
| `pixel_art_post_process.gdshader` | Tạo hiệu ứng điểm ảnh cho toàn khung nhìn. |
| `scene_transition.gdshader` | Chuyển cảnh bằng nhiễu và biến dạng. |
| `timed_sprite.gdshader` | Ánh sáng theo thời gian trong ngày và đèn cục bộ, có thể dùng bản đồ độ sâu và albedo. |
| `interactive_highlight.gdshader` | Làm nổi bật vật thể tương tác. |
| `avatar.gdshader` | Đường viền và bóng chân dung. |
| `default.gdshader` | Shader mặc định cho thành phần 2D. |
| `effect_anim.gdshader` | Hoạt ảnh hiệu ứng hình ảnh. |
| `noise_simplex.gdshaderinclude` | Hàm nhiễu simplex `snoise(vec3)`. |

## Nạp từ C#

Nhập `Cthangover.Core.Mods.Resolvers` để dùng `Shaders`. `Collect()` liệt kê `.gdshader` theo ID, `Resolve(name)` nạp shader hoặc trả `null`, còn `TryGetCached(name)` trả shader đã nạp nếu đối tượng vẫn hợp lệ trong Godot.

```csharp
if (node.Material is ShaderMaterial material && Shaders.Resolve("pixel_art") is Shader shader)
{
    material.Shader = shader;
}
```

## Thay thế và ví dụ

Nếu nhiều mod cung cấp cùng ID, [thứ tự nạp mod](../load-order/) quyết định kết quả. `ShaderModReplacer.PatchScene` tìm trong tài nguyên mod theo tên tệp shader cũ của vật liệu `CanvasItem`. Nó cũng kiểm tra texture của `TextureRect` và `Sprite2D`. Dùng cùng tên tệp để thay shader có sẵn.

`PixelArtPostProcess` dùng `pixel_art_post_process` trên `ColorRect` phủ khung nhìn. Thuộc tính xuất `PixelSize` đặt uniform `pixel_size`. `cthangover_game` có `2d_cubism_*.gdshader` cho mặt nạ và chế độ trộn. Xem quy ước trong `mods/cthangover_game/shaders/SHADER_CONTRACT.md`.

## Viết shader

Lưu ví dụ thành `shaders/my_grayscale.gdshader`, sau đó gán cho vật liệu Godot hoặc nạp `my_grayscale` từ C#.

```glsl
shader_type canvas_item;

uniform float intensity : hint_range(0.0, 1.0) = 1.0;

void fragment() {
    vec4 color = texture(TEXTURE, UV);
    float gray = dot(color.rgb, vec3(0.299, 0.587, 0.114));
    COLOR = mix(color, vec4(gray, gray, gray, color.a), intensity);
}
```

## Dùng chung hàm shader

Đặt `.gdshaderinclude` cạnh shader và dùng đường dẫn tương đối. Với mod dạng gói, bộ nạp giải nén shader và tệp đi kèm vào cùng thư mục bộ nhớ đệm. Để chạy ví dụ, chép `noise_simplex.gdshaderinclude` từ `ui_base` vào `shaders/` của mod.

```glsl
shader_type canvas_item;
#include "noise_simplex.gdshaderinclude"

void fragment() {
    float noise = snoise(vec3(UV * 10.0, 0.0)) * 0.5 + 0.5;
    COLOR = vec4(vec3(noise), 1.0);
}
```
