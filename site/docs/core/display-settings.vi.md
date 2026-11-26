# Cài đặt hiển thị

`GameConfig` đọc thiết lập mặc định của bản cài đặt từ `config/game_config.json`. `SettingsData` nạp hồ sơ thiết bị từ `user://settings.json`. Nếu hồ sơ bị thiếu hoặc sai định dạng, ứng dụng dùng các giá trị mặc định. Khi lưu, ứng dụng ghi xong tệp tạm rồi mới thay hồ sơ.

| Thiết lập | Tác dụng |
|---|---|
| `WindowMode`, `CurrentScreen`, `ResolutionWidth`, `ResolutionHeight` | Chọn chế độ cửa sổ và màn hình. Chiều rộng và chiều cao áp dụng cho chế độ cửa sổ |
| `VsyncEnabled`, `MaxFps` | Bật tắt đồng bộ dọc và đặt giới hạn khung hình. `MaxFps = 0` là không giới hạn |
| `RenderScale3D` | Ghi đè `Viewport.Scaling3DScale`. Nếu không chỉ định hoặc giá trị là `null`, dùng `rendering/scaling_3d/scale` của dự án |

`DisplaySettingsService.Apply` áp dụng toàn bộ hồ sơ, gồm cả tỷ lệ 3D. Tỷ lệ này thay đổi độ phân giải kết xuất 3D nội bộ và có thể giảm tải GPU trên thiết bị chậm. Godot áp dụng nó cho phần kết xuất 3D của viewport. Kích thước cửa sổ và bố cục giao diện 2D có thiết lập riêng.

## Xem và đổi thiết lập khi đang chạy

`settings.read` trả giá trị thực tế của tiến trình trong `effective` và giá trị hồ sơ người dùng trong `profile`. `settings.apply` nhận `preset: "low_power"`, `values` hoặc cả hai. Các trường trong `values` ghi đè trường tương ứng trong thiết lập sẵn.

| Trường trong `values` | Giá trị hợp lệ |
|---|---|
| `max_fps` | Số nguyên từ 0 đến 1000 |
| `vsync_enabled` | Boolean |
| `render_scale_3d` | Số từ 0.25 đến 1.0 |

Thiết lập `low_power` giới hạn tốc độ ở 30 FPS và tỷ lệ 3D ở 0.75. Nếu giới hạn hiện tại đã thấp hơn thì giữ nguyên. Mặc định, lệnh chỉ đổi giá trị đang chạy. Gửi `persist: true` để lưu cả vào hồ sơ. Phản hồi chứa `restore_id`. Hãy truyền giá trị này cho `settings.restore` để hoàn tác thay đổi. Đồng bộ dọc không khả dụng ở chế độ headless.

```json
{"command":"settings.apply","values":{"max_fps":30,"render_scale_3d":0.75}}
```
