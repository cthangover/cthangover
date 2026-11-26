# GDScript trong mod

Mod có thể dùng GDScript riêng hoặc cùng C#. Godot biên dịch trực tiếp các tệp `.gd`. Bộ nạp nhận diện thao tác kịch bản, điều kiện, thao tác vật phẩm, khởi tạo mod và trình xử lý sự kiện toàn cục. `turn_battle_base` bổ sung bộ thực thi thao tác chiến đấu và hàm gọi lại khi thắng.

## Chọn tập lệnh

Thêm `gd_sources` vào `manifest.json`. Trong `depends`, khai báo các mod cung cấp chức năng mà tập lệnh cần. Ví dụ, mod này dùng lệnh kịch bản do `dialog_base` cung cấp.

```json
{
  "id": "my_mod",
  "name": "My GDScript Mod",
  "version": "0.1.0",
  "gd_sources": ["scripts/*.gd"],
  "depends": ["dialog_base"]
}
```

Với `scripts/*.gd`, bộ nạp tìm trong `scripts/` và mọi thư mục con. Có thể chỉ định thư mục như `scripts` hoặc dùng hậu tố `/*` để chọn mọi tệp `.gd` trong đó. Dùng thư mục riêng cho các nhóm tập lệnh khác nhau. Mẫu chỉ khớp thư mục và phần mở rộng, nên `scripts/greet.gd` không chọn được một tệp riêng lẻ.

## Cách đăng ký

Các assembly C# được đăng ký trước khi biên dịch GDScript. Bộ nạp đọc từng tập lệnh đã chọn, biên dịch bằng `GDScript.Reload()`, tạo đối tượng và nhận diện phương thức. Một đối tượng có thể đăng ký cho nhiều chức năng. Nếu chức năng yêu cầu ID, hãy trả về một giá trị không rỗng.

| Phương thức | Đăng ký làm |
| --- | --- |
| `get_name()` + `run(ctx)` | Thao tác kịch bản |
| `get_condition_name()` + `evaluate(flags, args)` | Điều kiện tùy chỉnh. Được xét trước bộ phân tích nhiệm vụ chung. |
| `get_item_action_id()` + `use(item)` | Thao tác vật phẩm |
| `on_mod_loaded(mod_id)` / `on_mod_resources_ready()` | Khởi tạo mod. Chỉ cần một trong hai phương thức. |
| `on_mod_event_*` | Bên nhận sự kiện toàn cục. Phần sau `on_mod_event_` là khóa sự kiện. |
| `get_action_id()` + `execute(action, user, target)` | Bộ thực thi thao tác chiến đấu. Cần `turn_battle_base`. |
| `get_winground_listener_id()` + `on_winground_before_exp(ctx)` / `on_winground_after_loot(ctx)` / `on_winground_before_show(ctx)` | Trình xử lý chiến thắng. Cần `turn_battle_base`, một ID không rỗng và ít nhất một hàm `on_winground_*`. |

## Hướng dẫn API

- [Thao tác kịch bản và ngữ cảnh](actions.md)
- [Điều kiện tùy chỉnh](conditions.md)
- [Thao tác chiến đấu và xử lý chiến thắng](battle.md)
- [Thao tác vật phẩm](items.md)
- [Khởi tạo và sự kiện](lifecycle.md)
