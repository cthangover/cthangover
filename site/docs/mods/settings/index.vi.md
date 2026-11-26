# Thiết lập bản mod

Bản mod có thể thêm mục điều khiển vào thẻ thiết lập mod trong trò chơi. Cột trái liệt kê các mod có thiết lập. Chọn một mod để xem các mục của nó bên phải.

## Triển khai thiết lập

Tạo một lớp triển khai `IModSettings` trong bản mod và đưa tệp C# đó vào `sources` của manifest. Engine phát hiện lớp khi nạp assembly.

- `GetDefinitions()` trả về các hàng theo thứ tự hiển thị.
- `WriteValues(DataBlob blob)` ghi giá trị hiện tại để trình đơn điền vào các mục điều khiển.
- `ReadValues(DataBlob blob)` áp dụng giá trị từ tệp hoặc từ mục vừa sửa. Khởi tạo trường của mod bằng giá trị mặc định cho lần chạy đầu.

Ví dụ thêm một thanh trượt và một công tắc.

```csharp
using System.Collections.Generic;
using Cthangover.Core.Mods;
using Cthangover.Core.Settings;

public class MyModSettings : IModSettings
{
    private float _explosionRadius = 1.5f;
    private bool _debugMode;

    public IReadOnlyList<ModSettingDefinition> GetDefinitions()
    {
        return new List<ModSettingDefinition>
        {
            new()
            {
                Key = "explosion_radius",
                Name = "mymod/explosion_radius",
                Type = SettingType.Slider,
                DefaultValue = "1.5",
                Min = 0.5f,
                Max = 10f,
                Step = 0.5f
            },
            new()
            {
                Key = "debug_mode",
                Name = "mymod/debug_mode",
                Type = SettingType.Bool,
                DefaultValue = "false"
            }
        };
    }

    public void WriteValues(DataBlob blob)
    {
        blob.SetFloat("explosion_radius", _explosionRadius);
        blob.SetBool("debug_mode", _debugMode);
    }

    public void ReadValues(DataBlob blob)
    {
        _explosionRadius = blob.GetFloat("explosion_radius", 1.5f);
        _debugMode = blob.GetBool("debug_mode", false);
    }
}
```

![Ví dụ thanh trượt và công tắc](/docs/mods/settings/mod_example.png)

## Mục điều khiển và bản dịch

| Kiểu | Control của Godot | Tùy chọn |
|---|---|---|
| `Bool` | `CheckButton` | Công tắc. |
| `Integer` | `SpinBox` | Số nguyên. |
| `Float` | `SpinBox` | Số thập phân. |
| `String` | `LineEdit` | Văn bản. |
| `Enum` | `OptionButton` | `Options` nối giá trị lưu với khóa bản địa hóa. |
| `Slider` | `HSlider` | `Min`, `Max` và `Step` đặt phạm vi và bước thay đổi. |
| `Action` | `Button` | `ActionText` ghi nhãn nút. `ConfirmText` thêm thông báo xác nhận nếu cần. |

Mỗi thiết lập có `Key` cố định và khóa bản địa hóa `Name`. `DefaultValue` là giá trị dự phòng của giao diện. Dịch `Name`, nhãn danh sách và văn bản nút trong các tệp `locale/` của mod. Danh sách dưới đây dùng giá trị nội bộ `normal` làm mặc định.

```csharp
new ModSettingDefinition
{
    Key = "difficulty",
    Name = "mymod/difficulty",
    Type = SettingType.Enum,
    DefaultValue = "normal",
    Options = new Dictionary<string, string>
    {
        { "easy",   "mymod/diff_easy" },
        { "normal", "mymod/diff_normal" },
        { "hard",   "mymod/diff_hard" }
    }
}
```

![Ví dụ danh sách thả xuống](/docs/mods/settings/mod_example_enum.png)

Với hàng `Action`, triển khai thêm `IModSettingsActions.RunAction(string key)` và trả thông báo kết quả. Nút chạy lệnh mà không lưu giá trị.

## Lưu và đặt lại

- Khi khởi động hoặc đổi bộ mod, bộ đăng ký đọc thiết lập đã lưu. Khi sửa một mục, trình đơn lưu giá trị và gọi ngay `ReadValues`.
- Giá trị được lưu dưới dạng JSON ở `user://mod_settings/{modId}.json`. Tệp chứa các cặp khóa và giá trị. `DataBlob` khi nạp bắt đầu với `Version = 1`. Giữ các khóa cũ và cung cấp giá trị dự phòng khi đọc khóa mới.
- Đặt lại sẽ xóa tệp thiết lập và dựng lại bảng bằng giá trị hiện tại của mod. Phiên bản đang chạy giữ các giá trị đến khi người chơi đổi chúng hoặc mod nạp lại với các giá trị ban đầu.

- [Manifest và tệp mã nguồn của mod](../configs/)
- [Bản địa hóa](../locale/)
