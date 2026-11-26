# Mặc định cài đặt — game_config.json

`GameConfig` đọc `res://config/game_config.json` để cấp giá trị âm thanh, ngôn ngữ và màn hình ban đầu cho `SettingsData`. Menu ghi thay đổi của người dùng vào `user://settings.json`. Bộ ghi nhật ký đọc trực tiếp cấu hình cài đặt.

## Ví dụ cấu hình

```json
{
  "audio": {
    "sounds_enabled": true,
    "musics_enabled": true,
    "ambient_enabled": true,
    "sounds_volume": 100,
    "musics_volume": 15,
    "ambient_volume": 100
  },
  "language": "en-en",
  "display": {
    "window_mode": 3,
    "resolution_width": 2560,
    "resolution_height": 1440,
    "current_screen": 0,
    "vsync_enabled": false,
    "max_fps": 0
  },
  "logging": {
    "enabled": true,
    "console_enabled": true,
    "minimum_level": "Debug",
    "max_file_size_mb": 10,
    "max_files": 3
  }
}
```

## Âm thanh

| Trường | Ý nghĩa |
| --- | --- |
| `sounds_enabled`, `musics_enabled`, `ambient_enabled` | Công tắc hiệu ứng, nhạc và âm thanh nền lặp. |
| `sounds_volume`, `musics_volume`, `ambient_volume` | Âm lượng số nguyên từ 0 đến 100 cho từng kênh. Tệp đi kèm dùng 100, 15 và 100. Mã đặt mặc định 100, 5 và 5. |

## Ngôn ngữ

`language` là mã ngôn ngữ. Tệp đi kèm dùng `en-en`. Game lấy thẻ con chính nên `en-en` và `en` cùng chọn tiếng Anh. `settings.language` của bộ sưu tập hiện tại ưu tiên hơn giá trị đã lưu. Mã không hỗ trợ dùng `ru`.

## Màn hình

| Trường | Ý nghĩa |
| --- | --- |
| `window_mode` | Chế độ cửa sổ Godot. `0` cửa sổ, `1` thu nhỏ, `2` phóng to, `3` toàn màn hình, `4` toàn màn hình độc quyền. |
| `resolution_width`, `resolution_height` | Kích thước cửa sổ theo pixel. Tệp đi kèm dùng 2560×1440, còn mã mặc định dùng 1920×1080. Toàn màn hình dùng độ phân giải màn hình. |
| `current_screen` | Chỉ số màn hình bắt đầu từ 0. |
| `vsync_enabled` | Đồng bộ dọc. |
| `max_fps` | Giới hạn tốc độ khung hình. `0` là không giới hạn. |

Khung nhìn gốc là 1920×1024 với chế độ co giãn `canvas_items`. Có thể ghi đè `RenderScale3D` trong hồ sơ người dùng. Xem [Cài đặt màn hình](/docs/core/display-settings).

## Nhật ký

| Trường | Ý nghĩa |
| --- | --- |
| `enabled` | Bật nhật ký. Kiểm thử có ngữ cảnh thực thi riêng giữ các đích ghi riêng. |
| `console_enabled` | Thêm đầu ra console. |
| `minimum_level` | Mức tối thiểu là `Debug`, `Message`, `Warning` hoặc `Error`. Giá trị sai dùng `Debug`. |
| `enabled_categories` | Bộ ghi đọc danh sách này. Hiện chưa bật lọc theo nhóm. Tệp đi kèm có tên cũ với tiền tố `LOG_`. |
| `max_file_size_mb`, `max_files` | Dung lượng tối đa mỗi tệp tính bằng MiB và tổng số tệp giữ lại cho mỗi đích, gồm tệp đang ghi. Mặc định là 10 và 3. Cả hai tối thiểu là 1. |

## Tệp và nhóm nhật ký

Nhật ký chính nằm ở `user://logs/cthangover.log`. Lỗi cũng được chép sang `user://logs/cthangover_errors.log`. Một lần chạy bình thường có thể dùng `--log-file=<path>` để đổi đường dẫn chính. Trình kiểm thử cấp đường dẫn riêng cho các lần chạy cách ly.

Nhóm là chuỗi truyền cho `GameLogger.Log`. Ví dụ `CONFIG` là cấu hình, `MODS_COMPILE` là biên dịch, `MODS_REGISTRY` là đăng ký mod, `LANG` là bản địa hóa, `SCENE` là chuyển cảnh, `BATTLE` là trận chiến và `SAVE` là lưu và tải.
