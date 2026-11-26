# Điều kiện tùy chỉnh

GDScript có cả `get_condition_name()` và `evaluate(flags, args)` được đăng ký làm bộ phân tích nút lá điều kiện. Có thể dùng điều kiện trong trường siêu dữ liệu `condition:` của tệp `.scenario`.

## Điều kiện tối giản

`scripts/weather_check.gd`

```gdscript
extends RefCounted

func get_condition_name():
    return "gds.is_rain"

func evaluate(flags, args):
    return flags.get("weather", "") == "rain"
```

Ví dụ sử dụng

```scenario
scene: town_entry
priority: 5
condition: gds.is_rain
---
text "It's pouring outside."
end
```

## Điều kiện có đối số

Đối số trong ngoặc được lưu trong `args` theo chỉ số chuỗi như `"0"` và `"1"`.

```gdscript
extends RefCounted

func get_condition_name():
    return "gds.flag_equals"

func evaluate(flags, args):
    var expected = args.get("0", "")
    if expected == "":
        return false
    return flags.get("custom_flag", "") == expected
```

```scenario
condition: gds.flag_equals("victory")
```

## Tham số điều kiện

| Tham số | Kiểu | Mô tả |
| --- | --- | --- |
| `flags` | `Dictionary` | Từ điển cờ của cảnh (chuỗi → chuỗi). Lệnh DSL `set` và mã hành động cập nhật các cờ. |
| `args` | `Dictionary` | Đối số theo vị trí (chỉ số chuỗi → giá trị chuỗi). Từ điển rỗng nếu không có ngoặc. |
