# Manifest của mod — manifest.json

Mỗi mod cần `manifest.json` ở thư mục gốc. Tệp định nghĩa ID, phụ thuộc, mã nguồn, kiểm thử, tích hợp và điểm vào. Có thể chọn mod trong bộ sưu tập hoặc thêm cho một lần chạy bằng `--with-mods=my_first_mod`. Game vẫn phát hiện tài nguyên ở các thư mục quy ước của mod không có mã.

## Mod tối giản

Lưu ví dụ vào `mods/my_first_mod/manifest.json`.

```json
{
  "id": "my_first_mod",
  "name": "My First Mod",
  "version": "0.1.0"
}
```

## Tham chiếu các trường

| Trường | Ý nghĩa |
| --- | --- |
| `id` | ID ổn định cho phụ thuộc và danh mục. Thiếu trường này thì dùng tên thư mục hoặc tệp nén. |
| `name`, `author`, `description` | Tên hiển thị, tác giả và mô tả. Xem [Bản địa hóa](../locale/) để biết khóa danh mục. |
| `version` | Phiên bản phát hành để so sánh, xét tương thích tệp lưu và chọn mod trùng ID. |
| `legacy_save_id` | ID chủ sở hữu tệp lưu trước khi đổi tên. Xem [Tương thích tệp lưu](../save/versioning.md). |
| `categories` | Mảng chuỗi nhóm, nhóm chính đứng đầu. Cắt khoảng trắng và loại mục trùng không phân biệt hoa thường, giữ cách viết đầu tiên. Rỗng nghĩa là `other`. Khóa dịch là `mod_category/<name>`. Xem [Danh mục](../catalog/). |
| `sources` | Mẫu mã nguồn C# để Roslyn biên dịch. |
| `gd_sources` | Mẫu mã nguồn GDScript cho Godot. Xem [GDScript trong mod](../src/gdscript/). |
| `references` | Tham chiếu DLL được quản lý, ví dụ `lib/*.dll`. Biên dịch lúc chạy và dự án IDE tạo tự động đều dùng. Thư mục `dll/` cũ vẫn được thêm tự động. |
| `depends_native` | Mẫu thư viện hệ thống (`.dll`, `.so`, `.dylib`) cho `ModNativeLoader`. |
| `depends` | ID phụ thuộc có thể kèm so sánh phiên bản và hậu tố `?`. Xem [Thứ tự nạp](../load-order/). |
| `conflicts_with` | ID không tương thích hiển thị trong chi tiết và danh mục. Engine không dùng danh sách để chặn nạp. |
| `ui` | Bảng và lớp phủ trong vị trí giao diện. Xem [Lớp bao UI](../wrappers/). |
| `main_menu` | Nút menu mở cảnh của mod, do `MenuRegistry` thu thập. |
| `integrations` | Tích hợp theo điều kiện gồm `id`, `with` và `path` tùy chọn. Xem [Tích hợp](../src/integrations.md). |
| `test_sources` | Mã kiểm thử C# biên dịch riêng trong chế độ kiểm thử mod. |
| `test_suites` | Mod kiểm thử ảo bật khi yêu cầu. Mỗi mục có `id`, `path` tùy chọn và tiền tố `activate`. |
| `fixture` | Fixture phải được bật rõ ràng, chẳng hạn `--with-mods=<id>`. Xem [Kiểm thử](../testing/). |

## Chọn mã nguồn C# và GDScript

Bộ biên dịch C# duyệt thư mục đệ quy. `src/*.cs` và `src/**/*.cs` đều lấy `.cs` lồng nhau. Nếu mẫu không khớp tệp nào, bộ thu tìm `.cs` trong toàn bộ tệp mod nhìn thấy được. Đặt kiểm thử ngoài thư mục mã nguồn chạy thật và kiểm tra mẫu chính có khớp. Bỏ `sources` thì không biên dịch. `scripts/*.gd` cũng quét đệ quy.

## Phụ thuộc và sự kiện cảnh

Lõi sắp bộ mod đã chọn theo phụ thuộc. `ui_base>=0.1.0` cần phiên bản đó hoặc mới hơn. `stats_base?` là tùy chọn. C# tham chiếu phụ thuộc trực tiếp đã khai báo và các phụ thuộc của chúng. Không hỗ trợ vòng lặp. `cthangover_game` là mod nội dung được nạp khi chọn hoặc khi có mod cần nó.

Khai báo sự kiện cảnh bằng đầu mục `.scenario` hoặc lớp C# có `[SceneEvent]`. Đăng ký sự kiện vào và rời cảnh toàn cục qua [bus sự kiện](../events/). Để gắn giao diện đặt `scene` và `slot` trong `ui`. Xem [Cảnh](../scenes/), [Kịch bản](../scenes/scenarios/) và [Siêu dữ liệu sự kiện cảnh](../metadata/).

## Ví dụ Cooking

Đoạn trích từ `mods/cooking/manifest.json` định nghĩa hai lớp phủ cho `home_kitchen`. Bàn nấu được tạo một lần và ẩn lúc đầu. Bảng khẩu phần được tạo khi vào cảnh và hiện ngay.

```json
{
  "id": "cooking",
  "depends": [
    "cthangover_game>=0.1.0",
    "ui_base>=0.1.0",
    "items_base>=0.1.0",
    "time_base>=0.1.0",
    "crafting>=0.1.0"
  ],
  "ui": [
    {
      "id": "cooking_workbench",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "ModLastPanel",
      "scene_path": "scenes/cooking_panel.tscn",
      "once": true,
      "show_on_start": false,
      "priority": 10
    },
    {
      "id": "ration_stats",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "Lastground",
      "scene_path": "scenes/ration_statistics_panel.tscn",
      "once": false,
      "show_on_start": true,
      "priority": 20
    }
  ]
}
```

## Bộ kiểm thử

Đặt `manifest.json` chuẩn trong `test_suites/<id>/` hoặc `path` đã chọn. Khớp tiền tố kích hoạt hoặc bật `--with-test-suites` sẽ gắn bộ dưới tên `<host>__<id>`. Bộ mặc nhiên phụ thuộc mod chủ và có thể khai báo thêm phụ thuộc. Dữ liệu và trình điều khiển kiểm thử không có trong lần chạy thường hay `--all-mods`.

Ví dụ, `interactive_base` bật bộ `interactives` bằng `--itest=interactives`.

```json
{
  "test_suites": [
    {
      "id": "interactives",
      "activate": [
        "--itest=interactives"
      ]
    }
  ]
}
```
