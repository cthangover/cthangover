# Sổ đăng ký khám phá — `ModDiscoveryRegistry`

Sổ đăng ký dùng phản chiếu để tìm các triển khai cụ thể của `IModScanner` và `IModLoader`. Có thể gọi `Initialize()` nhiều lần để quét các assembly sẵn có. Các triển khai từ assembly được nạp sau sẽ đăng ký qua `RegisterAssembly(assembly)` và được gỡ qua `UnregisterAssembly(assembly)` khi dỡ assembly.

| API | Hành vi |
| --- | --- |
| `Scanners`, `Loaders` | Trả về ảnh chụp danh sách an toàn với luồng theo thứ tự đăng ký |
| `FindScanner(url)`, `FindLoader(url)` | Duyệt ảnh chụp tương ứng theo thứ tự đăng ký đảo ngược. Trả về cách xử lý đầu tiên có `IsCanProvide` chấp nhận URL, hoặc `null` |
| `RegisterAssembly(assembly)` | Tìm các bộ quét và bộ nạp trong assembly đã cho |
| `UnregisterAssembly(assembly)` | Gỡ các cách xử lý thuộc assembly đó |

## Tra cứu khi khởi động

`ModBootPipeline.PreparePaths` lấy các thư mục gốc từ mỗi bộ quét và lưu tham chiếu đến bộ quét đã cung cấp chúng. Khi khởi động, hệ thống dùng đúng bộ quét cho thư mục gốc của nó và gọi `FindLoader` cho mỗi mục. Cách xử lý đăng ký sau sẽ có hiệu lực với các lượt tra cứu tiếp theo. Danh sách thư mục gốc dùng khi khởi động được chốt ở bước chuẩn bị đường dẫn.

Thứ tự bộ nạp quyết định cách mở một mục. Độ ưu tiên của nguồn và phiên bản quyết định ứng viên nào giữ ID trùng. Xem quy tắc chọn trong [Tài nguyên](/docs/resources/).
