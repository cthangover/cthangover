# Phông nền cảnh

Bộ nạp cảnh và lệnh `background` tìm ảnh nền cùng các ảnh tùy chọn có hậu tố `_depth` và `_albedo`. Shader ánh sáng 2D dùng cả hai ảnh khi bật chiếu sáng theo thời gian.

## Cấu trúc thư mục

```filestree
backgrounds/
└── {scene_name}/
    ├── {image_name}.png
    └── {image_name}_depth.png   # optional depth map
```

## Ví dụ trong game: gặp Murakami

Các tệp từ `mods/cthangover_murakami/backgrounds/town/meetingmurakami/`.

```filestree
meetingmurakami/
├── 00002-1920617752.png       # wolf tracks at the door
├── 00002-1920617752_depth.png
├── 00014-1724512349.png       # Murakami at her door
├── 00014-1724512349_depth.png
├── 00024-3950100873.png
├── 00024-3950100873_depth.png
├── 00031-3535505844.png       # werewolf reveal
├── 00031-3535505844_depth.png
├── 00055-1920617752.png
├── 00055-1920617752_depth.png
├── 00078-2783395178.png       # inside, different angle
├── 00078-2783395178_depth.png
├── 00079-2783395178.png       # inside the house
├── 00079-2783395178_depth.png
├── 00136-3647329618.png       # dark room
└── 00136-3647329618_depth.png
```

Mỗi phông trong ví dụ có một `_depth.png` thang xám. Shader ánh sáng 2D dùng các giá trị này để điều chỉnh mức tác động của đèn trên từng pixel. `light_set` đặt vị trí, bán kính, màu và mức ảnh hưởng của đèn.

## Dùng trong kịch bản

```scenario
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks

background "town/meetingmurakami/00014-1724512349"
text "- Dear lady!" key=meeting/after_wolf/greeting first=marao/think
```

Đường dẫn tương đối với `backgrounds/` và bỏ `.png`.

## Phông mặc định của cảnh

Định nghĩa cảnh có thể chọn phông được nạp khi vào cảnh.

```jsonc
{
  "name": "home_kitchen",                                  // Scene identifier
  "defaultBackground": "home/kitchen",                     // Background image loaded when entering the scene
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario" // Fallback when the scene has no candidates
}
```

`priority` xác định thứ tự chạy của các sự kiện cảnh đủ điều kiện. Để đổi phông, đặt `defaultBackground` hoặc gọi `background`. ID hình ảnh trùng tuân theo [thứ tự nạp mod](../load-order/).

## Thêm phông mới

1. Tạo `backgrounds/{scene}/{name}.png` trong mod.
2. Nếu cần, thêm bản đồ độ sâu thang xám `{name}_depth.png`.
3. Dùng `background "scene/name"` trong kịch bản.
4. Muốn dùng làm phông mặc định, đặt `defaultBackground` trong JSON của cảnh.

## Tạo phông bằng mô hình ảnh

Dự án dùng các công cụ như Stable Diffusion và Flux để tạo phông.

1. Viết mô tả cảnh.
2. Tạo PNG gốc.
3. Tạo bản đồ độ sâu bằng mô hình ước lượng độ sâu hoặc ControlNet.
4. Đặt cả hai tệp vào thư mục nền tương ứng.
