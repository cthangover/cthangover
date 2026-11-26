# Bộ nạp — `IModLoader`

Bộ nạp mở một mục mà bộ quét đã tìm thấy. `IsCanProvide(url)` kiểm tra xem bộ nạp có nhận mục đó không. `CreateProvider` mở vùng lưu trữ và trả về [`IModFileProvider`](../providers/). Quy trình khám phá sở hữu bộ cung cấp và giải phóng nó nếu ứng viên bị bỏ qua hoặc thay thế.

```csharp
public interface IModLoader : IModDiscoveryProvider
{
    IModFileProvider CreateProvider(string url, string modName);
    string GetFallbackModId(string url, string entryName);
}
```

| Bộ nạp tích hợp | Mục nhận dạng được | ID dự phòng |
| --- | --- | --- |
| `FolderModLoader` | Thư mục đang tồn tại | Tên thư mục |
| `ZipModLoader` | Phần mở rộng `.zip` không phân biệt chữ hoa thường, trừ thư mục đang tồn tại | Tên tệp không gồm phần mở rộng |
| `SevenZipModLoader` | Phần mở rộng `.7z` không phân biệt chữ hoa thường, trừ thư mục đang tồn tại | Tên tệp không gồm phần mở rộng |

ID dự phòng chỉ dùng khi đọc được `manifest.json` nhưng tệp này thiếu `id`. Một thư mục tên `example.zip` vẫn được mở bằng bộ nạp thư mục. Bộ nạp ZIP và 7z có thể dùng mật khẩu đã lưu trong `user://archive_passwords.json`. Môi trường chạy hỗ trợ tệp nén sẵn nên không cần cài riêng 7-Zip.

Xem [sổ đăng ký khám phá](../discovery-registry/) để biết cách chọn khi có nhiều bộ nạp phù hợp.
