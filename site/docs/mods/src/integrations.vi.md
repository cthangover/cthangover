# Tích hợp, xử lý assembly và tải lại

## Tích hợp có điều kiện

Tích hợp chỉ tham gia bộ mod khi có cả mod chủ và mọi mod đối tác được khai báo. Bộ sưu tập của trò chơi chọn các đối tác. Đây là ví dụ khai báo trong mod chủ.

```json
{"integrations": [{"id": "battles", "with": ["turn_battle_base"]}]}
```

`integrations/battles/manifest.json` cùng mã và dữ liệu tạo thành mod ảo `<host>__battles`. Có thể đổi thư mục bằng `path`. Mod ảo mặc nhiên phụ thuộc mod chủ và các đối tác. Bản kê có thể bổ sung phụ thuộc. Người chơi không cần bật riêng mod ảo. Tích hợp được tính lại khi khởi động và khi đổi trò chơi trong cùng tiến trình.

`rpg__battles` thêm chiến đấu theo lượt và đụng độ ngẫu nhiên vào thế giới RPG. `turn_battle_base__quests` chuyển kết quả chiến đấu cho nhiệm vụ. Có thể dùng thế giới RPG độc lập với chiến đấu và dùng chiến đấu độc lập với nhiệm vụ. `test_suites` dành cho ca thử tùy chọn.

Tích hợp có thể cung cấp mã hoặc dữ liệu có điều kiện để sử dụng khi mod chủ và các mod đối tác được tải. Dữ liệu lưu thuộc về mod quản lý dữ liệu đó.

## Khám phá phần mở rộng

`ModAssemblyLoader.RegisterAssembly(assembly, modId)` chuyển assembly đã nạp cho `AssemblyConsumerRegistry`. Các bộ xử lý của lõi đăng ký hành động, trình khởi tạo, lưu, cài đặt, khám phá, công cụ, sự kiện cảnh, tạo TSCN và giải quyết tài nguyên. Mod có thể khai báo lớp con công khai của `ModTypeConsumer<T>` với hàm tạo không đối số, `Id` duy nhất cùng `Add` và `Remove`.

Bộ xử lý nhận các triển khai từ assembly đã đăng ký, kể cả của chính nó, và các assembly đăng ký sau. Khi dỡ, `Remove` áp dụng cho đúng các triển khai của assembly đó. Sổ đăng ký phải giải phóng thực thể và tham chiếu. Tham chiếu trong danh sách tĩnh sẽ cản giải phóng assembly. Cách này được dùng cho chiến lược biểu thức, factory kết xuất avatar và bộ phát môi trường.

Không gian tên là `Cthangover.Core.Mods.Consumers`, mã nằm trong `Core/Mods/Consumers/`. Sổ đăng ký mới khai báo bộ xử lý thông qua API công khai. Xem [Mã nguồn C#](index.md) về các giao ước biên dịch.

## Tải lại khi đang chạy

Khi chạy từ trình biên tập Godot, việc theo dõi tệp được bật mặc định trừ khi chạy thử hay tạo sơ đồ. Bản xuất có thể bật `--hot-reload` sau `--`. `--no-hot-reload` được ưu tiên.

Trình theo dõi kiểm tra mã, bản kê, dữ liệu, cảnh, bản dịch và tài nguyên. Nó bỏ qua thư mục biên dịch, dữ liệu nội bộ của trình sửa và tệp tạm. Khi tệp đổi, nút tải lại xuất hiện. Nhấn nút hoặc `Ctrl+Shift+R` để bắt đầu. Động cơ chuẩn bị và biên dịch bộ mới trước. Nếu lỗi, bản cũ tiếp tục chạy. Nếu thành công, hệ thống dỡ và đăng ký lại các phần đổi, cập nhật bộ phân giải và phát sự kiện tải lại.

Khi dỡ, hãy bỏ đăng ký sự kiện, giải phóng giao diện và tài nguyên native, bỏ hàm gọi lại và thực thể cũ. Nút Godot, bộ điều hợp avatar và bộ phát thuộc về chủ của chúng. Việc đổi trò chơi dùng vòng đời này. Hãy kiểm tra cả lần khởi động đầu lẫn việc đổi nhiều lần.

Xem `Core/Mods/HotReload/`, `Core/Mods/Pipeline/ModSetReloader.cs` và `Core/Mods/ModIntegrations.cs`. `hot_reload` và `resettables` kiểm tra lỗi biên dịch và đổi nhiều lần.
