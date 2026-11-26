# Cấu hình mod — mod_config.json

`ModConfig` đọc `res://config/mod_config.json` lúc chạy. Tệp đặt cách dùng lại assembly, chẩn đoán, nguồn danh mục và tìm tài nguyên.

## Ví dụ cấu hình

```json
{
  "use_assembly_cache": true,
  "development_control": false,
  "development_discovery": null,
  "catalog_ignore_patterns": [".*", "bin", "obj"],
  "catalog_urls": [],
  "catalog_token_files": {},
  "run_mod_tests": false,
  "mod_test_exclude": [],
  "texture_extensions": [".png", ".jpg", ".jpeg"],
  "shader_extensions": [".gdshader", ".gdshaderinclude"],
  "texture_groups": ["ui", "backgrounds", "avatars", "icons", "items", "cards", "effects", "skills"],
  "cache": {
    "root": "user://mod_cache/",
    "max_sizes": {
      "avatars": 64, "backgrounds": 64, "items": 64, "ui/icons": 64,
      "ui": 64, "music": 64, "sounds": 64, "effects": 64,
      "actions": 128, "characters": 128, "recipes": 128
    }
  }
}
```

## Biên dịch, chẩn đoán và kiểm thử

| Trường | Ý nghĩa |
| --- | --- |
| `use_assembly_cache` | Dùng lại assembly đã biên dịch phù hợp qua các lần chạy. Mặc định `true`. Khi `false`, tiến trình hiện tại vẫn dùng lại được sản phẩm nó đã nạp. |
| `development_control` | Bật DebugHost cục bộ cho cùng người dùng. Xem [Tham số khởi chạy](/docs/core/launch-arguments) để ghi đè qua dòng lệnh. |
| `development_discovery` | Đường dẫn tài liệu dò tìm. Dùng `user://` hoặc `res://`. Nếu thiếu hoặc rỗng thì bỏ qua công bố. Đường dẫn không rỗng nhưng sai dùng `res://dev_host.json`. Bản cài đang chạy phải ghi được vào vị trí đó. Xem [DebugHost](/docs/core/debug-host). |
| `run_mod_tests` | Bật kiểm thử đơn vị của mod từ cấu hình. Mặc định `false`. `--run-tests` bật cho một lần chạy. |
| `mod_test_exclude` | ID mod bị loại khỏi lượt kiểm thử đơn vị. |

## Nguồn danh mục

| Trường | Ý nghĩa |
| --- | --- |
| `catalog_ignore_patterns` | Mẫu áp dụng theo thành phần đường dẫn khi tính `install_sha256`. Mã mặc định loại các tên bắt đầu bằng dấu chấm (`.*`). Tệp đi kèm loại thêm `bin` và `obj`. |
| `catalog_urls` | URL danh mục JSON. Nhiều danh mục hợp nhất theo ID mod, giữ siêu dữ liệu của phiên bản cao nhất và gộp các mục tải xuống. |
| `catalog_token_files` | Ánh xạ URL danh mục chính xác sang đường dẫn tệp token. Xem [Nguồn danh mục riêng](../catalog/). |

Lần đầu lưu danh sách nguồn, trình quản lý mod tạo `user://catalog_servers.json`. Sau đó hồ sơ này cung cấp URL đang bật và đường dẫn token, kể cả khi chủ động lưu danh sách rỗng.

## Tài nguyên và bộ nhớ đệm

| Trường | Ý nghĩa |
| --- | --- |
| `texture_extensions` | Đuôi tệp được coi là texture. |
| `texture_groups` | Thư mục cấp cao nhất mà `TextureResolver` quét. Danh sách đi kèm có `cards`, còn mặc định trong mã dùng `characters` ở vị trí đó. |
| `shader_extensions` | Đuôi tệp shader và tệp include. |
| `audio_extensions` | Thuộc tính có trong JSON, còn `ModConfig.Load` hiện giữ thứ tự `.ogg`, `.wav` trong mã. |
| `cache.root` | Thư mục bộ nhớ đệm trên đĩa cho shader đã giải nén và biểu tượng danh mục. Assembly có đường dẫn bộ nhớ đệm riêng. |
| `cache.max_sizes` | Số mục tối đa của bộ nhớ đệm LRU theo factory. Thiếu giá trị hoặc số âm dùng mặc định của factory. Ánh xạ trong mã mặc định rỗng, ví dụ ghi các giá trị đi kèm. |

`TextureResolver` dùng tệp qua trình cung cấp mod, gồm cả thư mục và gói nén. Các factory nạp tệp bằng bộ nhớ đệm riêng. Xem [Trình cung cấp tài nguyên](/docs/resources/providers/).
