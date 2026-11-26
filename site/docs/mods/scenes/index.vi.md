# Cảnh

Cảnh logic liên kết ID địa điểm với tài nguyên mặc định và sự kiện. Lệnh `switch_scene` chuyển đến ID được chỉ định. Cảnh Godot và tuyến cảnh đã đăng ký cũng dùng lệnh này và do `GodotSceneService` nạp.

## Định nghĩa cảnh

Ví dụ từ `mods/cthangover_game/scenes/home_kitchen.json`.

```json
{
  "name": "home_kitchen",
  "defaultBackground": "home/kitchen",
  "defaultAmbient": "",
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario"
}
```

| Trường | Ý nghĩa |
| --- | --- |
| `name` | ID duy nhất của cảnh, dùng với `switch_scene`. |
| `defaultBackground` | Một ID hoặc mảng ID tính từ `backgrounds/`, bỏ phần mở rộng. Nếu có nhiều lựa chọn, hệ thống chọn ngẫu nhiên khi vào cảnh. |
| `defaultAmbient` | ID âm thanh lặp, tính từ `sounds/`. Giá trị trống hoặc null dừng âm nền. Nhạc được chọn riêng. Xem [Danh sách nhạc](../musics/playlists/). |
| `defaultScenario` | Đường dẫn `.scenario` tính từ thư mục gốc của mod. Chỉ dùng khi cảnh không có ứng viên sự kiện. Bộ nạp tìm đường dẫn qua các trình cung cấp tệp mod. |
| `shell` | Loại giao diện bao ngoài tùy chọn do mod đăng ký. Mặc định là `2d`. |
| `saveAllowed` | Đặt `true` để cho phép lưu ở địa điểm dù không có kịch bản nào cấp quyền lưu. |

## Di chuyển

Gọi `switch_scene` trực tiếp hoặc ở nhánh của một `option`.

```scenario
switch_scene home_vestibule
end
```

```scenario
select "[Where to?]" key=home_outside/prompt
option "Enter the house" key=home_outside/opt_enter -> :enter
option "To the town" key=home_outside/opt_town -> :town

:enter
switch_scene home_vestibule
end

:town
switch_scene town_entry
end
```

## Khi vào cảnh

Với cảnh logic, engine phát `scene_exited` cho cảnh trước, xóa hàng đợi cũ và thu thập ứng viên mới. Sau đó phát `scene_entered` vào [bus sự kiện](../events/). Các bên đăng ký áp dụng phông nền (ưu tiên 0), âm nền (5) và nhạc nếu `audio_base` đang được nạp (10).

Engine kết hợp tệp `.scenario` thuộc kênh `dialog` với các lớp C# có `[SceneEvent]`. Thứ tự theo `priority` tăng dần, rồi theo ID. Sự kiện được chỉ định trong `after:` đứng trước sự kiện tham chiếu đến nó.

Kịch bản chạy một lần đã hoàn tất và ứng viên không thỏa `condition:` bị bỏ qua. Các sự kiện hợp lệ vào hàng đợi theo thứ tự. Nếu sự kiện đầu tiên chuyển cảnh, lượt chuyển sẽ xóa hàng đợi. `defaultScenario` được dùng nếu không có ứng viên ngay từ trước khi lọc. Để có sự kiện dự phòng khi điều kiện thất bại, hãy thêm sự kiện đứng sau với điều kiện phù hợp.

Ví dụ, `cooking` thêm menu nhà bếp ưu tiên 5, đứng trước kịch bản nhà bếp `cthangover_game` có ưu tiên 10. Chọn rời đi sẽ chuyển sang `home_vestibule` và xóa các sự kiện nhà bếp còn lại khỏi hàng đợi.

## Thêm địa điểm

1. Tạo `scenes/{name}.json` và thêm các tài nguyên phông nền, âm thanh được tham chiếu.
2. Thêm `.scenario` có `scene: {name}` hoặc dùng `defaultScenario` cho địa điểm không có sự kiện đã đăng ký. Địa điểm chỉ có vật thể tương tác có thể bỏ cả hai.
3. Thêm `switch_scene {name}` vào kịch bản hiện có để người chơi đi tới địa điểm mới.
4. Sự kiện viết bằng mã dùng lớp C# có `[SceneEvent]`. Xem [Siêu dữ liệu sự kiện cảnh](../metadata/).
5. Để giới hạn một bảng hoặc lớp phủ trong địa điểm này, đặt `"scene": "{name}"` trong mục `ui` của `manifest.json`.
