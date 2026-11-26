# Vòng đời mod

GDScript có `on_mod_loaded(modId)` hoặc `on_mod_resources_ready()` được đăng ký làm trình khởi tạo mod. Lõi gọi các hàm mà script định nghĩa.

```gdscript
extends RefCounted

func on_mod_loaded(mod_id):
    print("[MY_MOD] on_mod_loaded: " + mod_id)

func on_mod_resources_ready():
    print("[MY_MOD] All mod resources are ready")
```

| Hàm | Thời điểm gọi |
|---|---|
| `on_mod_loaded(modId)` | Khi đăng ký, hàm nhận các ID mà sổ đăng ký trình khởi tạo đã biết. Các lần đăng ký assembly C# sau đó cũng gọi hàm trên các trình khởi tạo đã đăng ký. |
| `on_mod_resources_ready()` | Được gọi sau khi nạp tài nguyên, kể cả sau khi tải lại. Tải lại có chọn lọc chỉ thông báo cho các trình khởi tạo bị ảnh hưởng. |

## Tự đăng ký nhận sự kiện (`on_mod_event_*`)

Lõi tìm các phương thức GDScript bắt đầu bằng `on_mod_event_` rồi đăng ký chúng với bus sự kiện. Phần tên sau tiền tố là khóa chuỗi của sự kiện.

```gdscript
# scripts/quest_watcher.gd
func on_mod_event_quest_status_changed(data: Dictionary) -> void:
    if data.quest_id == "main_quest" and str(data.get("new_status", "")).to_lower() == "end":
        print("Quest completed!")

func on_mod_event_battle_ended(data: Dictionary) -> void:
    if data.result == "victory":
        heal_party()
```

Phương thức nhận một `Dictionary` có khóa `snake_case` tương ứng với thuộc tính của sự kiện có kiểu trong C#. Xem danh sách tại [Sự kiện](../../events/).

## Phát sự kiện từ hành động kịch bản

Hành động kịch bản có thể phát sự kiện qua `ctx.PublishEvent()`.

```gdscript
func get_name() -> String:
    return "cooking.meal_cooked"

func run(ctx) -> void:
    ctx.PublishEvent("cooking_meal_ready", {
        "dish": ctx.GetParam("dish"),
        "quality": ctx.GetParam("quality")
    })
```

Mod C# hoặc GDScript khác có thể đăng ký theo khóa chuỗi. Xem API đầy đủ tại [Sự kiện](../../events/).
