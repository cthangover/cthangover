# Bộ cung cấp tệp — `IModFileProvider`

Bộ cung cấp mở quyền truy cập vào một gốc lưu trữ qua đường dẫn tương đối với mod. Trình đọc bản kê, trình biên dịch và bộ nạp tài nguyên dùng chung giao diện này. Lõi hỗ trợ thư mục, ZIP và 7z. `SubdirModFileProvider` giới hạn truy cập vào cây thư mục con của bộ cung cấp hiện có.

| Thành phần | Giao ước |
| --- | --- |
| `Mod`, `RootPath` | Định danh vùng lưu trữ và đường dẫn vật lý nếu có |
| `FileExists(path)` | Kiểm tra tệp ở một đường dẫn tương đối |
| `ListFiles(directory)` | Liệt kê các mục con trực tiếp. Tên thư mục kết thúc bằng `/` và các mục ẩn được bỏ qua |
| `ReadFileText(path)`, `ReadFileBinary(path)` | Đọc toàn bộ tệp dưới dạng UTF-8 hoặc byte. Nếu thiếu tệp thì trả về `null` |
| `OpenStream(path)` | Mở luồng do bên gọi đóng. Luồng từ gói nén có thể chỉ đọc xuôi |
| `GetFileSystemPath(path)` | Trả về đường dẫn vật lý nếu có. Bộ cung cấp gói nén trả về `null` |
| `ResolveIncludePath(includePath, currentPath)` | Xác định đường dẫn tệp được đưa vào tương đối với tệp nguồn |
| `Dispose()` | Giải phóng bộ cung cấp và bất kỳ gói nén đang mở nào |

Đóng luồng trước khi giải phóng bộ cung cấp. Với tệp lớn, dùng `OpenStream` nếu bên đọc hỗ trợ đọc theo luồng. Bộ cung cấp gói nén cũng triển khai `IModFileSequence.VisitFiles` để đọc nhiều tệp theo trình tự. Nếu bên đọc yêu cầu đường dẫn vật lý, cần xử lý riêng các mục trong gói nén.
