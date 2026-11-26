# Hành động vật phẩm

GDScript có cả `get_item_action_id()` và `use(item)` được đăng ký làm hành động vật phẩm. ID phải khớp trường `ItemAction` trong JSON của vật phẩm.

`use(item)` nhận ảnh chụp `GDItem`. Trả `true` khi hành động thành công. Trả `false` để giữ lại vật phẩm.

```gdscript
extends RefCounted

func get_item_action_id():
    return "my.heal_potion"

func use(item):
    print("[ITEM] Using: " + item.Name + " (id=" + item.Id + ")")
    # Perform healing logic here
    return true
```

## Các trường GDItem

| Trường | Kiểu | Mô tả |
| --- | --- | --- |
| `Id` | `string` | ID vật phẩm |
| `Name` | `string` | Tên hiển thị |
| `Description` | `string` | Văn bản chú thích |
| `Cost` | `int` | Giá mua |
| `ItemType` | `int` | Cờ phân loại vật phẩm |
