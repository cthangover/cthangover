# Bản vá cảnh

Bản mod có thể sửa cảnh `.tscn` ở một đường dẫn bằng bản vá dạng cảnh kế thừa. Bản vá liệt kê thay đổi, còn runtime giữ phần dữ liệu khác từ tệp cơ sở được chọn. Bản vá thực thể có định dạng riêng. [Bản vá thực thể](index.md)

## Tạo bản vá

Trong Godot chọn Tệp → Cảnh kế thừa mới, chọn cảnh cơ sở và lưu dưới `patches/scenes/` của mod. Nút gốc tạo thể hiện `PackedScene` có đường dẫn trỏ đến cảnh đích. `scenes/menu/main_menu.tscn`, `res://scenes/menu/main_menu.tscn` và `res://mods/<mod>/scenes/menu/main_menu.tscn` cùng chỉ một cảnh.

```ini
[gd_scene format=3]

[ext_resource type="PackedScene" path="res://mods/my_mod/scenes/menu/main_menu.tscn" id="1_target"]

[node name="MainMenuScene" instance=ExtResource("1_target")]
```

## Áp dụng các lớp

Runtime chọn cảnh cơ sở theo thứ tự ghi đè thông thường, rồi áp dụng bản vá theo thứ tự nạp mod. Trong cùng mod, các tệp được sắp theo đường dẫn. Dùng tiền tố `00-`, `10-` để đặt thứ tự. Mỗi lớp được áp trên kết quả của các lớp trước.

Ví dụ `shell2d_base` cung cấp `scenes/ui/base_scene.tscn`. Bản vá `dialog_base` gắn script hội thoại và chèn `DialogCanvas` ở vị trí 2 trong `Scene`. `rpg` phụ thuộc `dialog_base` và chèn `RpgWorldHost` vào cùng vị trí, đặt thế giới ô bên dưới hội thoại.

```ini
[gd_scene load_steps=4 format=3]

[ext_resource type="PackedScene" path="res://mods/shell2d_base/scenes/ui/base_scene.tscn" id="1_target"]
[ext_resource type="Script" path="res://mods/dialog_base/src/UI/Executable/ExecutableMainEventChain.cs" id="2_chain"]
[ext_resource type="PackedScene" path="res://scenes/ui/dialog_canvas.tscn" id="3_dialog"]

[node name="BaseScene" instance=ExtResource("1_target")]
script = ExtResource("2_chain")

[node name="DialogCanvas" parent="Scene" index="2" instance=ExtResource("3_dialog")]
```

## Thao tác

Đầu mục nút có `type=` hoặc `instance=` sẽ thêm nút. Bỏ cả hai thì sửa một đường dẫn có sẵn. Nếu thiếu đường dẫn, runtime ghi log rồi bỏ qua. Viết thao tác thông thường trong Godot và thêm metadata dành riêng vào `.tscn` cho các thao tác còn lại.

| Thao tác | Cách viết |
|---|---|
| Ghi đè nút gốc hoặc thuộc tính. | `key = value` |
| Thêm nút hay thể hiện cảnh. | `type=` / `instance=ExtResource(...)` |
| Đổi script, thứ tự nút cùng cấp hoặc nhóm. | `script`, `index`, `groups` |
| Thêm hoặc bỏ từng tên nhóm. | `metadata/_patch_add_groups` / `metadata/_patch_remove_groups` |
| Đổi tham chiếu nút đã xuất. | `node_paths` / `NodePath(...)` |
| Xóa nút hoặc tài nguyên con. | `metadata/_patch_delete = true` |
| Xóa nút con khớp mẫu đường dẫn. | `metadata/_patch_delete_nodes` |
| Xóa thuộc tính theo khóa hoặc mẫu. | `metadata/_patch_remove` |
| Xóa kết nối theo điều kiện chọn. | `metadata/_patch_remove_connections` |
| Xóa tài nguyên ngoài không dùng theo ID. | `metadata/_patch_remove_ext_resources` |
| Thu gom tài nguyên không được tham chiếu sau mọi lớp. | `metadata/_patch_gc = true` |
| Đổi điểm vào của runtime. | `__entry_point` |

```ini
[node name="TelegramLink" parent="."]
metadata/_patch_delete = true

[node name="LoadBtn" parent="MenuContainer"]
metadata/_patch_remove = PackedStringArray("theme_override_*")
```

Xóa nút cũng xóa nút con, kết nối có liên quan và liên kết `NodePath` trỏ vào cây con. Nút gốc được giữ lại. Đường dẫn bắt đầu ở nút con của gốc. `*` khớp chuỗi bất kỳ, kể cả `/`, và `?` khớp một ký tự. Thuộc tính bị xóa dùng giá trị mặc định của Godot. Mảng được thay toàn bộ.

## Kết nối và tài nguyên

Thêm kết nối bằng phần `[connection ...]`. Dùng đường dẫn từ gốc như `Panel/Button` trong `from`, và `to="."` cho đích. Bộ phân tích lúc chạy giữ kết nối tới nút gốc. Bộ dựng kiểm tra tín hiệu nguồn và phương thức đích. Để xóa kết nối, đặt `_patch_remove_connections` ở gốc bản vá. Mỗi điều kiện cần `signal` và ít nhất một trong `from` hay `to`, có thể thêm `method` và `flags`. Trường bỏ qua khớp mọi giá trị.

```ini
[connection signal="pressed" from="MenuContainer/LoadBtn" to="." method="_on_load_pressed"]
```

```ini
[node name="MainMenuScene" instance=ExtResource("1_target")]
metadata/_patch_remove_connections = PackedStringArray(
    "from=MenuContainer/LoadBtn;signal=pressed",
    "to=.;signal=quit"
)
```

Runtime dùng lại tài nguyên ngoài cùng loại và đường dẫn. Nếu ID trùng với tài nguyên khác, nó thêm hậu tố `_pN` rồi sửa tham chiếu. `_patch_gc` thu gom tài nguyên ngoài và tài nguyên con chưa dùng một lần sau khi áp dụng mọi lớp.

## Kiểm tra cảnh sau khi vá

Trình sửa Godot hiển thị riêng từng cảnh kế thừa. Để xem kết quả của nhiều mod, dùng `ScenePatchDebug.DumpEffective(scene, label)` và nhóm log `TSCN`. Giữ ổn định đường dẫn nút mà mod khác dùng. Bản vá áp dụng cho cảnh văn bản `.tscn`. Cảnh gốc khi được vá cũng đi qua bộ dựng cảnh của runtime.
