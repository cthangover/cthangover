# Bộ quét — `IModScanner`

Bộ quét xác định thư mục gốc của nguồn và liệt kê các mục có thể chứa mod. `IModScanner` mở rộng `IModDiscoveryProvider`, cung cấp `Name` để chẩn đoán và `IsCanProvide(url)` để kiểm tra khả năng truy cập.

```csharp
public interface IModScanner : IModDiscoveryProvider
{
    IEnumerable<ModSourceRoot> GetRoots();
    IEnumerable<DiscoveredModEntry> Discover(string rootUrl);
}
```

`ModSourceRoot` chứa `Url` và `Priority`. `DiscoveredModEntry` chứa `Url` chuyển cho bộ nạp và `EntryName` dùng khi chẩn đoán hoặc chọn ID dự phòng.

## Bộ quét tích hợp

| Bộ quét | Thư mục gốc khi chạy | Độ ưu tiên |
|---|---|---|
| `UserDataModScanner` | Đường dẫn tuyệt đối của `user://mods/` | 0 |
| `GameDirModScanner` | `mods/` và thư mục `mods_private/` nếu có trong dự án hoặc cạnh trò chơi đã xuất | 1 |

Khi chạy, `GameDirModScanner` cũng thêm thư mục `tests/fixtures/mods/` đã có với độ ưu tiên 1 nếu có ngữ cảnh thử nghiệm hoặc nếu khởi động bằng `--test-fixtures`.

Ngoài Godot, bộ quét thư mục trò chơi trả về đường dẫn tương đối với độ ưu tiên 0. Bộ quét thư mục người dùng trả nguyên chuỗi `user://mods/`. Việc kiểm tra truy cập yêu cầu thư mục thực sự tồn tại.

## Thời điểm chạy bộ quét

`ModBootPipeline.PreparePaths` thu thập thư mục gốc của các bộ quét đã đăng ký trên luồng Godot. Sau đó, `DiscoverAndCompile` kiểm tra `IsCanProvide` và gọi `Discover` trên bộ quét đã cung cấp từng thư mục gốc có thể truy cập. Bộ quét chỉ liệt kê các mục con trực tiếp. Các mục ẩn bị bỏ qua, những URL còn lại được chuyển cho [sổ đăng ký bộ nạp](../discovery-registry/). Để tra cứu thư mục gốc có thể truy cập mà không cần chạy quá trình khởi động, dùng `ModRoots.ResolveModsRoots()`.
