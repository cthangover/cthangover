# Tạo công cụ riêng

Khai báo phụ thuộc vào `tools_base>=0.1.0` và `ui_base>=0.1.0`, rồi đưa các tệp `.cs` vào `sources`. Đặt ba lớp trong ba tệp. Cửa sổ công cụ mở từ thanh công cụ trong game.

## 1. Bộ cung cấp — `IToolProvider`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public class MyToolProvider : IToolProvider
    {
        public string Id => "my_tool";
        public string LocaleKey => "tools/my_tool/title";
        public Window CreateWindow() => new MyToolWindow();

    }
}
```

## 2. Lớp cơ sở của cửa sổ `ToolWindow`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public partial class MyToolWindow : ToolWindow
    {
        public MyToolWindow() : base("tools/my_tool/title")
        {
            var root = CreateFillContainer();
            AddChild(root);

            var toolbar = CreateToolbar();
            root.AddChild(toolbar);

            var closeBtn = new Button { Text = TranslationServer.Translate("tools/my_tool/close") };
            closeBtn.Pressed += () => QueueFree();
            toolbar.AddChild(closeBtn);
        }
    }
}
```

## 3. Nút thanh công cụ — `IToolBoxButton`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public class MyToolBoxButton : IToolBoxButton
    {
        public string ToolId => "my_tool";
        public string IconPath => "";
        public string LocaleKey => "tools/my_tool/title";
        public bool IsVisible() => true;
    }
}
```

## 4. Thêm khóa ngôn ngữ

Thêm các dòng này vào `locale/ui_en.properties` của mod.

```properties
tools/my_tool/title = My Custom Tool
tools/my_tool/close = Close
```

## Kiểm tra đăng ký

| Bước | Thao tác |
| --- | --- |
| 1 | Tạo `IToolProvider` với `Id` duy nhất. |
| 2 | Kế thừa `ToolWindow` và tạo UI bằng `CreateFillContainer`, `CreateToolbar`. |
| 3 | Thêm `IToolBoxButton` cho thanh công cụ. |
| 4 | Khai báo khóa trong `locale/ui_en.properties`. |
| 5 | Kiểm tra `sources` trong `manifest.json` bao gồm các `.cs` mới. |

Động cơ dùng phản chiếu để tìm bộ cung cấp và nút khi nạp assembly.

## Khóa ngôn ngữ dùng chung

| Khóa | Nơi dùng |
| --- | --- |
| `tools/unsaved_title` | Tiêu đề hộp thoại có thay đổi chưa lưu |
| `tools/unsaved_text` | Nội dung hộp thoại có thay đổi chưa lưu |

Lưu khóa `tools/<tool_id>/...` trong tệp ngôn ngữ của mod công cụ.

## Xem thêm

- [C# trong mod](../src/) — biên dịch và khởi chạy.
- [Cảnh](../scenes/) — vòng đời cảnh và cách gắn công cụ.
- [Đối tượng tương tác](../interactives/) — định nghĩa do `interactive_editor` tạo.
- [Bản địa hóa](../locale/) — tệp `.properties` của giao diện.
