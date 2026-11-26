# Bảng, lớp phủ và mẫu giao diện

Khai báo giao diện trong mảng `ui` của `manifest.json`. `UiHost` dựng `.tscn` có nút gốc `Control`. `panel` có nút thanh công cụ. `overlay` có thể hiện khi vào cảnh hoặc do mã hay thao tác điều khiển.

## Ví dụ bảng và lớp phủ

Bảng dưới đây trích từ `mods/map_base/manifest.json`. Nút dùng biểu tượng giao diện và chú giải đã dịch. Xem [Bản đồ và vùng di chuyển](../map/).

```json
{
  "ui": [
    {
      "id": "map",
      "kind": "panel",
      "slot": "ModBeforeUIPanel",
      "scene_path": "scenes/ui/map_widget.tscn",
      "button": {
        "icon": "map",
        "locale": "ui/map/title",
        "index": 10
      },
      "priority": 10
    }
  ]
}
```

Các lớp phủ này đến từ `mods/cooking/manifest.json`. Bàn nấu được giữ sau lần dùng đầu và ban đầu ẩn. Bảng khẩu phần hiện khi vào bếp và bị hủy khi rời.

```json
{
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

## Trường của mục

| Trường | Ý nghĩa |
| --- | --- |
| `id` | Dùng ID duy nhất trong bộ sưu tập hiện tại. Host dùng ID để tra và lưu đệm. |
| `kind` | `panel` có nút thanh công cụ. `overlay` không có nút. |
| `scene` | ID cảnh logic tùy chọn. Mục gắn cảnh chỉ có ở cảnh đó và được ẩn hoặc hủy khi rời. |
| `slot` | Tên điểm neo, bắt buộc trong manifest. Lớp phủ tạm thời được gắn vào nút này. Bảng và lớp phủ `once` dùng lớp host lâu dài. |
| `scene_path` | Đường dẫn `.tscn` tương đối với mod, nút gốc phải là `Control`. Xem [TSCN lúc chạy](../scenes/tscn-runtime/). |
| `once` | Giữ lớp phủ trong host hiện tại. `false` giải phóng lớp phủ gắn cảnh khi rời. Bảng luôn hoạt động như `once`. |
| `show_on_start` | Hiện lớp phủ khi vào cảnh. Nếu không gắn cảnh, hiện khi giao diện bao ngoài sẵn sàng. |
| `priority` | Thứ tự mục trong mod. Mặc định 10, nếu bằng nhau thì theo ID. |
| `button` | Bắt buộc cho bảng, cấm với lớp phủ. Dùng `icon`, `locale` và `index` tùy chọn. Nút xếp theo chỉ số, thứ tự mod rồi ID. |

`UiRegistry` ghi lỗi và bỏ qua khai báo sai. Muốn bật tắt `cooking_workbench` từ kịch bản, trước hết đặt biến hội thoại `name`. Xem [Thao tác kịch bản](../scenes/scenarios/actions/).

```scenario
set name cooking_workbench
action ui.toggle_panel
```

## Sự kiện cảnh

Thêm `.scenario` hoặc lớp C# có `[SceneEvent]` vào hàng đợi của cảnh. Dùng [bus sự kiện](../events/) để nhận thông báo vòng đời cảnh. Xem [Cảnh](../scenes/) và [Siêu dữ liệu sự kiện](../metadata/).

## Tệp `.wrappertmpl` cũ

`WrapperTemplateResolver` đọc đệ quy `wrappers/` của mod đã nạp. `WrapperTemplates.Collect()` trả bản ghi gồm `ModId`, `Name` không có đuôi tệp và `Content` gốc. Mod có thể dùng tường minh. Trường `subscriptions` cũ không còn gắn mẫu với cảnh.

## Dựng widget bằng C#

Kế thừa `Cthangover.Mods.Interface.Base.Lists.ModWidget` trong `ui_base` rồi ghi đè `Construct()`. `UiHost` gọi `EnsureConstructed()` trên `IUiLazyConstruct`. Nếu tự tạo nút, gọi trước khi hiển thị. Việc dựng lặp được chặn và `Destruct()` chạy khi nút đã dựng rời cây.

```csharp
using Cthangover.Mods.Interface.Base.Lists;
using Godot;

public partial class MyPanel : ModWidget
{
    protected override void Construct()
    {
        AddChild(new Label { Text = "Hello from mod!" });
    }
}
```
