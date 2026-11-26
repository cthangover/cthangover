# Lõi

Lõi C# trong `Core/` quản lý khởi động, biên dịch khi chạy, tìm tài nguyên, hạ tầng cảnh và sự kiện, lưu trữ, cài đặt và chẩn đoán. Bộ sưu tập chỉ định trò chơi được chọn và cảnh bắt đầu. Lõi cung cấp API để các assembly của trò chơi đăng ký hệ thống riêng.

| Hướng dẫn | Nội dung |
|---|---|
| [Đối số khởi động](launch-arguments.md) | Tham số có kiểu, ảnh chụp lúc khởi động và giá trị ghi đè khi chạy |
| [DebugHost](debug-host.md) | Truyền lệnh cục bộ, chẩn đoán và kết quả lệnh |
| [Bộ nhớ và bộ đệm](memory.md) | Bộ sưu tập có thể theo dõi, giới hạn bộ đệm và truy vấn bộ nhớ |
| [Cài đặt hiển thị](display-settings.md) | Giá trị mặc định, đã lưu và đang dùng, gồm tỷ lệ kết xuất 3D |
| [Khám phá tài nguyên](/docs/resources/) | Bộ quét, bộ nạp, bộ cung cấp tệp và độ ưu tiên của nguồn |
| [Mặc định của bản cài đặt](/docs/mods/configs/game_config) và [cấu hình lõi](/docs/mods/configs/mod_config) | Hai tệp JSON áp dụng cho toàn bộ bản cài đặt |

## Biên dịch và chạy

Từ thư mục gốc của kho, dùng **Godot 4.6.3 .NET** và **.NET SDK 10.0.201** hoặc bản .NET 10 ổn định thuộc dải tính năng mới hơn. Lõi nhắm đến `net10.0`. Để xuất bản desktop cần thêm bộ mẫu xuất Godot .NET tương ứng.

```shell
dotnet build Cthangover.csproj
godot --path .
```

`Cthangover.csproj` biên dịch `Core/**/*.cs`. Khi khởi chạy, Roslyn biên dịch các assembly trò chơi đã chọn và chạy trình sinh mã nguồn của Godot nếu có. Bản phát hành gồm CLR 10.0.15, gói tham chiếu .NET, assembly tham chiếu của lõi kèm chứng từ xác minh và trình sinh mã nguồn của Godot. Gói tham chiếu đi kèm cho phép biên dịch khi chạy trên máy chưa cài SDK.

## Khởi động và tải lại

1. `ModBootPipeline.PreparePaths` xác định các thư mục gốc và đường dẫn khi chạy trên luồng Godot.
2. `DiscoverAndCompile` quét các thư mục gốc, chọn ứng viên, giải quyết phụ thuộc và chuẩn bị assembly. Trình khởi chạy thực hiện bước này trên luồng làm việc.
3. `FinalizeGodotInit` đăng ký assembly, nạp tài nguyên và gọi các hàm khởi tạo trên luồng Godot. Khi đạt `Ready`, quá trình khởi động kiểm tra có cần bật trình theo dõi tệp để tải lại hay không rồi cài đặt DebugHost.

Các assembly dùng ngữ cảnh nạp có thể thu hồi. Khi tải lại làm thay đổi bộ mod đã chọn, lõi gỡ đăng ký các assembly bị ảnh hưởng và phần đăng ký của chúng trước khi giải phóng các ngữ cảnh. Xem `MODS_COMPILE` cho chẩn đoán biên dịch và `MODS_REGISTRY` cho lỗi khám phá hoặc bản kê.

## Bộ đệm biên dịch

`use_assembly_cache` trong `config/mod_config.json` cho phép tái sử dụng assembly qua các lần khởi chạy. Môi trường chạy xác minh assembly tham chiếu của lõi dựa trên lõi đã nạp và chứng từ biên dịch. Nếu chỉ đổi phần triển khai lõi, có thể dùng lại các sản phẩm biên dịch tương thích. Thay đổi assembly tham chiếu khiến các sản phẩm tương ứng mất hiệu lực. Nếu thiếu siêu dữ liệu hoặc dữ liệu đã cũ, hệ thống dùng ID phiên bản mô-đun của lõi đã nạp nên bộ đệm mất hiệu lực khi tệp lõi thay đổi. Mã nguồn, phụ thuộc và đầu vào trình biên dịch cũng ảnh hưởng đến việc tái sử dụng.
