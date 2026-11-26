# Tài nguyên và hạ tầng mod có thể mở rộng

Lõi tách việc tìm mod khỏi việc truy cập tệp. Bộ quét tìm mục trong một nguồn, bộ nạp mở mục đó và bộ cung cấp tệp cho các phần còn lại của lõi truy cập.

```text
ModBootPipeline → IModScanner → IModLoader → IModFileProvider → ModRegistry
```

| Lớp | Giao diện | Tích hợp trong lõi |
|---|---|---|
| [Bộ quét](scanners/) | `IModScanner` | Thư mục người dùng và thư mục trò chơi |
| [Bộ nạp](loaders/) | `IModLoader` | Thư mục, ZIP và 7z |
| [Bộ cung cấp tệp](providers/) | `IModFileProvider` | Truy cập thư mục và gói nén, kể cả thư mục con |
| [Sổ đăng ký khám phá](discovery-registry/) | `ModDiscoveryRegistry` | Đăng ký và tra cứu cách xử lý |

## Quy tắc ưu tiên

`ModDiscoveryRegistry.FindLoader` thử bộ nạp phù hợp được đăng ký sau cùng trước để chọn cách mở mục. Nếu hai mục có cùng ID, quá trình khám phá dùng độ ưu tiên của nguồn. Số nhỏ hơn được ưu tiên. Nếu độ ưu tiên giống nhau, phiên bản mới hơn thắng. Nếu phiên bản cũng giống nhau thì giữ mục tìm thấy trước.

Quá trình khám phá kiểm tra tệp `manifest.json` của mỗi mục. Nếu bản kê hợp lệ thiếu `id`, hệ thống có thể lấy ID từ tên mục. Xem `MODS_REGISTRY` để biết bản kê nào không hợp lệ và ứng viên nào bị bỏ qua hoặc thay thế.
