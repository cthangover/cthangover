# Bộ thực thi hành động chiến đấu

GDScript có `get_action_id()` và `execute(action, user, target)` được đăng ký làm bộ thực thi. ID phải khớp `ActionCharacter.ID` trong dữ liệu nhân vật.

`ModGDScriptLoader` chuyển đối tượng qua `GDScriptHookRegistry`. `TurnBattleGDScriptHook` kiểm tra hai phương thức và ID không rỗng, rồi đăng ký `GDBattleActionExecutor` trong `ActionExecutorHub`. Bộ điều hợp kiểm tra kết quả khi chạy.

## Giao ước thực thi

Cả ba đối số đều là từ điển Godot mang ảnh chụp của hành động và hai nhân vật.

```gdscript
extends RefCounted

func get_action_id():
    return "my.custom_attack"

func execute(action, user, target):
    var damage = user["attack_value"] * 2 - target["defence_value"]
    if damage < 1:
        damage = 1

    return {
        "target_damage": damage,
        "target_defence": target["defence_value"],
        "result": true,
    }
```

## Tham số

| Tham số | Kiểu | Mô tả |
| --- | --- | --- |
| `action` | `Dictionary` | Dữ liệu `ActionCharacter` gồm `id`, `name`, `description`, `type`, `properties` |
| `user` | `Dictionary` | Nhân vật thực hiện |
| `target` | `Dictionary` | Nhân vật mục tiêu |

## Trường hành động

| Trường | Kiểu |
| --- | --- |
| `id` | `String` |
| `name` | `String` |
| `description` | `String` |
| `type` | `int` |
| `properties` | `Dictionary` / Thuộc tính chuỗi từ `PropertyData` |

## Trường nhân vật

| Trường | Kiểu | Mô tả |
| --- | --- | --- |
| `id` | `String` | ID nhân vật |
| `name` | `String` | Tên hiển thị |
| `level` | `int` | Cấp hiện tại |
| `exp` | `int` | Kinh nghiệm |
| `recruitment_chance` | `int` | Xác suất chiêu mộ (0–100) |
| `health_value` / `health_max` | `int` | Máu hiện tại và cơ sở |
| `defence_value` / `defence_max` | `int` | Phòng thủ hiện tại và cơ sở |
| `attack_value` / `attack_max` | `int` | Tấn công hiện tại và cơ sở |
| `point_value` / `point_max` | `int` | Điểm hành động hiện tại và cơ sở |
| `properties` | `Dictionary` | Thuộc tính chuỗi như `Speed` và `StunImmune` |

## Giá trị trả về

`execute` trả `Dictionary`. Các số bị thiếu mặc định là 0, còn `result` mặc định là `true`. Có thể chỉ trả các giá trị thay đổi.

| Khóa | Kiểu | Mô tả |
| --- | --- | --- |
| `source_damage` | `int` | Giá trị sát thương cho bên thực hiện |
| `source_defence` | `int` | Thay đổi phòng thủ của bên thực hiện |
| `target_damage` | `int` | Sát thương lên mục tiêu |
| `target_defence` | `int` | Thay đổi phòng thủ của mục tiêu |
| `result` | `bool` | Hành động thành công hay không. Mặc định `true` |

Nếu trả kiểu khác, bộ điều hợp trả `Result = false`.
