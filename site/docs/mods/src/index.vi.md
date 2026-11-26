# Mã nguồn C# trong bản mod

Cthangover dùng Roslyn để biên dịch mã C# của bản mod lúc chạy. Bộ mod có thể bổ sung cơ chế, giao diện, lõi chiến đấu và lệnh kịch bản. Bản mod cũng có thể chỉ gồm dữ liệu và tài nguyên.

## Bản mod C# tối thiểu

Tạo `src/ExampleMod.cs` trong bản mod và dùng `manifest.json` sau. Mẫu `src/**/*.cs` trong `sources` bao gồm tệp dưới `src`. Dùng `depends` cho API của mod khác và `references` cho DLL được quản lý đi kèm mod.

```json
{
  "id": "example_mod",
  "name": "Example Mod",
  "version": "0.1.0",
  "sources": ["src/ExampleMod.cs"]
}
```

```csharp
using Cthangover.Core.Mods;
using Cthangover.Core.Utils;

public sealed class ExampleMod : IModInitializer
{
    public void OnModLoaded(string modId) { }

    public void OnModResourcesReady()
    {
        GameLogger.Log("EXAMPLE_MOD", "Resources ready", LogLevel.Message);
    }
}
```

`OnModLoaded(modId)` báo khi có mod được nạp, kể cả các mod khác trong bộ. Dùng `OnModResourcesReady()` khi tác vụ cần toàn bộ tài nguyên. Nếu bản mod giữ tài nguyên hoặc đăng ký sự kiện, hãy triển khai phương thức dỡ mod từ hướng dẫn tích hợp.

## Biên dịch và đăng ký

Bộ nạp gom mã nguồn, xử lý tham chiếu, chạy Roslyn rồi nạp assembly đã tạo. `ModAssemblyLoader.RegisterAssembly` chuyển tiếp qua `AssemblyConsumerRegistry`. Lõi và các mod đã cài đều có thể cung cấp bộ xử lý đăng ký. Dưới đây là một số hợp đồng thường dùng.

| Hợp đồng | Nội dung bổ sung |
|---|---|
| `IScenarioAction`, `IScenarioCommandStrategy` | Hành động `action` hoặc lệnh DSL riêng. |
| `[SceneEvent]` | Đăng ký sự kiện cảnh triển khai `IExecutableEvent`. |
| `IModInitializer`, `IModSaveable`, `IModSettings` | Hàm gọi lúc nạp, dữ liệu lưu và thiết lập mod. |
| `IToolProvider`, `IToolBoxButton` | Cửa sổ công cụ hoặc nút trong thanh công cụ trò chơi. |
| `IModAssetResolver`, `ISectionParser`, `IPropertyResolver` | Bộ xử lý tài nguyên mod hoặc thành phần bộ nạp TSCN. |
| `IItemAction`, `IBattleCore` | Xử lý dùng vật phẩm hoặc lõi đánh theo lượt khi có bản mod engine tương ứng. |

Ví dụ, `mods/card_battle/src/CardBattleCore.cs` cung cấp `IBattleCore.Id` là `card_battle`, được `BattleCoreConsumer` của `turn_battle_base` đăng ký. Bộ đăng ký của mod có thể dùng `ModTypeConsumer<T>` để nhận assembly đã nạp và thông báo dỡ mod.

## Script trong cảnh Godot

`ScriptTypeRegistry` ánh xạ đường dẫn script trong `.tscn` tới lớp con `Godot.Node` cụ thể trong assembly đã đăng ký. Tên tệp cần trùng tên lớp. Bộ tra cứu dùng đường dẫn đã chuẩn hóa, bỏ qua hoa thường, theo thứ tự mod, và có thể tìm theo tên lớp. Lúc khởi động hoặc nạp lại, engine đăng ký từ assembly và mã nguồn của nó.

Khi có `Godot.SourceGenerators.dll`, bộ biên dịch lúc chạy gọi trình sinh mã Godot cho các lớp `partial`. Điều này tạo liên kết cho `_Ready`, `_Process` và các callback khác. Nếu thiếu trình sinh mã, bộ biên dịch ghi cảnh báo. Bản mod dùng `ui_base` có thể dùng `ModNode`, `InputHandlerNode`, `ModWidget` làm lớp cơ sở chuyển tiếp sự kiện.

Thêm nút vào cha trước khi gán `GlobalPosition` để dùng phép biến đổi của nút cha. Control dựng lúc chạy có thể đăng ký sự kiện `GuiInput` để xử lý đầu vào.

## Chẩn đoán

Dùng `GameLogger` để ghi vào nhật ký trò chơi. Kiểm tra `MODS_COMPILE` để xem lỗi Roslyn và cảnh báo trình sinh mã. Khi biên dịch lỗi, kiểu C# của mod đó không dùng được. Tệp dữ liệu vẫn có thể nạp, nhưng tính năng cần kiểu bị thiếu có thể lỗi.

- [Manifest và mẫu nguồn](../configs/)
- [Tích hợp và nạp lại](integrations.md)
- [Nạp TSCN lúc chạy](../scenes/tscn-runtime/)
- [Lớp bọc giao diện](../wrappers/)
- [Thiết lập bản mod](../settings/)
