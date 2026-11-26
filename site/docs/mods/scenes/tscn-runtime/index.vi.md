# Nạp cảnh TSCN lúc chạy

Cthangover có thể tạo cảnh văn bản Godot 4 từ thư mục mod và gói ZIP. Bộ nạp đọc qua `IModFileProvider` rồi dựng các nút và tài nguyên được hỗ trợ khi trò chơi chạy.

## Từ tệp đến cây nút

Dùng `TscnScenes.LoadAndBuild("scenes/my_scene.tscn")`. `TscnSceneResolver` tra đường dẫn theo thứ tự mod, đọc tệp được chọn, phân tích bằng `TscnLexer` và `TscnParser` rồi áp bản vá. `SceneBuilder` dựng tài nguyên và cây nút, xử lý tham chiếu đã xuất và nối tín hiệu. Mỗi lần gọi nhận một thể hiện mới từ kết quả lưu đệm.

Dùng đường dẫn tương đối từ mod cho tài nguyên. Bộ nạp chuẩn hóa `res://` và đường dẫn trên đĩa như `res://mods/<mod>/scenes/...`. Khi không có cảnh từ mod, nó có thể dùng `PackedScene` gốc. Cảnh văn bản gốc có bản vá đi qua bộ dựng lúc chạy. Tệp nhị phân `.scn` và `.escn` dùng bộ nạp gốc nếu có.

## Cú pháp cảnh

Ví dụ gồm nút gốc, nút bấm có kiểu và script. Đặt tên lớp script trùng tên tệp.

```ini
[gd_scene format=3]

[ext_resource type="Script" path="src/MyPanel.cs" id="1_script"]

[node name="MyPanel" type="Control"]
script = ExtResource("1_script")

[node name="StartButton" type="Button" parent="."]
text = "Start"
theme_override_font_sizes/font_size = 18

[connection signal="pressed" from="StartButton" to="." method="OnStart"]
```

| Phần hoặc trường | Ý nghĩa lúc chạy |
|---|---|
| `[gd_scene]` | Đầu cảnh văn bản Godot 4. `uid` và `load_steps` là metadata của trình chỉnh sửa. |
| `[ext_resource]` | Loại tài nguyên, đường dẫn và ID trong cảnh. Cảnh con tạo đệ quy. Thuộc tính xuất `PackedScene` nhận cảnh đã đóng gói. |
| `[node]` | Kiểu Godot có tên hoặc `instance=ExtResource(...)`. Đường dẫn cha tính từ gốc. `groups` thêm nhóm và `node_paths` khai báo tham chiếu nút đã xuất. |
| `[sub_resource]` | Tài nguyên nội tuyến. Có bộ dựng `StyleBoxFlat`, `StyleBoxEmpty`, `ShaderMaterial`, `ImageTexture`, `Gradient`, `GradientTexture1D`, `Curve` và `FontFile`. |
| `[connection]` | Dùng `from` tương đối từ gốc, tên tín hiệu và phương thức, với đích `to="."`. `flags` là tùy chọn. Bộ phân tích giữ đích là nút gốc. Đối số bind và unbind nằm ngoài định dạng này. |

Giá trị thuộc tính gồm giá trị đơn, đường dẫn nút, tên chuỗi, vectơ, hình chữ nhật, màu, phép biến đổi, mảng đóng gói, `ExtResource(...)` và `SubResource(...)`. Bộ phân tích giữ mô tả và bộ dựng chuyển sang giá trị Godot. Kiểm tra tài nguyên và thuộc tính đặc biệt trong game. Runtime hỗ trợ một phần định dạng cảnh Godot đầy đủ.

## Script và điểm vào

```csharp
using Godot;

public partial class MyPanel : Control
{
    public void OnStart()
    {
        GetNode<Button>("StartButton").Disabled = true;
    }
}
```

Tham chiếu `script = ExtResource(...)` tới C# đã biên dịch giúp `ScriptTypeRegistry` tìm kiểu `Godot.Node`. Để có callback sau khi dựng cây, đặt `__entry_point` trên nút gốc thành lớp triển khai `ITscnSceneEntryPoint`. `OnSceneBuilt` chạy sau khi nối đường dẫn và tín hiệu. Bộ nạp có thể nhân bản cây lưu đệm, vì vậy thao tác cần chạy ở mọi thể hiện nên dùng vòng đời nút.

## Mở rộng bộ dựng

Triển khai `ISectionParser`, `IPropertyResolver`, `ISubResourceBuilder` hoặc `IExtResourceBuilder` trong mod để bổ sung xử lý. Bộ xử lý assembly đăng ký và gỡ triển khai cùng mod. Xem log `TSCN` và `TSCN_BUILD` để kiểm tra đường dẫn và lỗi dựng.

- [Bản vá cảnh](../../patches/scenes.md)
- [Mã nguồn C# trong mod](../../src/)
- [Lớp bọc giao diện](../../wrappers/)
