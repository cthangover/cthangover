# Bàn chế tạo

`crafting` thêm bàn dùng nguyên liệu để chế tạo sản phẩm. Mod dùng kiểu `recipe` từ `items_base` và thêm `craft_station`. Các công thức trên bàn có sẵn ngay từ đầu. Nấu ăn có giao diện và quy tắc mở công thức riêng.

```json
{
  "Kind": "craft_station",
  "Items": [{
    "Id": "my_game/workbench", "Name": "my_game/workbench/name",
    "Recipes": ["my_game/salve"]
  }]
}
```

Đặt bàn trong `stations/` và định nghĩa công thức trong `recipes/`.

```json
{
  "Kind": "recipe",
  "Items": [{
    "Id": "my_game/salve", "Name": "my_game/salve/name",
    "Description": "my_game/salve/description", "Time": 5,
    "Input": [{"Id": "rpg_plus/mushroom", "Count": 2}],
    "Output": [{"Id": "rpg_plus/salve", "Count": 1}]
  }]
}
```

Ví dụ phụ thuộc vào `crafting` và nội dung `rpg_plus_game` định nghĩa nguyên liệu, sản phẩm. Tên và mô tả là khóa bản địa hóa. `Time` tiến đồng hồ trong game theo số phút đã định.

```scenario
action craft.open station=my_game/workbench
end
```

Cửa sổ hiển thị công thức, lượng nguyên liệu đang có và cần dùng, cùng sản phẩm. Có thể chế tạo khi toàn bộ công thức hợp lệ và đủ nguyên liệu. Hệ thống xác minh vật phẩm và số lượng dương trước khi trừ nguyên liệu. Nguyên liệu chỉ bị tiêu hao khi nhấn Chế tạo. Không thể di chuyển khi cửa sổ mở và có thể đóng bằng Esc.

Sản phẩm là vật phẩm thông thường được `items_base` lưu. Bàn không có túi đồ hay ô lưu riêng. Trình sửa dữ liệu chỉnh bàn và công thức theo lược đồ của `crafting`.

Phần triển khai nằm trong `mods/crafting/src/`, lược đồ trong `mods/crafting/schemas/crafting.json`. Bộ thử `woodland` kiểm tra quy trình từ thu thập nguyên liệu đến chế tạo.
