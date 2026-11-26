# Khởi chạy, kiểm thử và chẩn đoán

Dùng Godot 4.6.3 .NET và .NET SDK 10.0.201 hoặc nhánh tính năng .NET 10 ổn định mới hơn. `dotnet build Cthangover.csproj` build lõi. Roslyn biên dịch `mods/` lúc chạy, nên hãy kiểm tra cả nhật ký biên dịch khi chạy.

## Chọn game hoặc cảnh

Truyền tham số người dùng của Godot sau `--`.

```text
godot --path . -- --game=novel_template --new
godot --path . -- --game=rpg_plus --load=slot_1
godot --path . -- --game=junior_reaper_paper_grief --new
godot --path . -- --game=rpg_plus --new --with-mods=rpg_object_editor --studio
```

| Tham số | Tác dụng |
| --- | --- |
| `--game=<collection_id>` | Nạp bộ sưu tập và vào game. |
| `--new`, `--load=<slot>` | Bắt đầu ván mới hoặc nạp ô lưu đã chọn. Ván mới là mặc định. |
| `--with-mods=a,b` | Thêm các mod đã chọn và phụ thuộc bắt buộc cho lần chạy này. |
| `--all-mods` | Nạp mọi mod thường đã cài, bỏ qua fixture và bộ kiểm thử chưa kích hoạt. |
| `--frontend` | Nạp cấu hình launcher nếu không có game cụ thể hoặc tùy chọn nạp mọi mod được ưu tiên. |
| `--scene=<logical_id>` | Sau khởi động, đi đến cảnh logic được đăng ký. ID lạ ghi lỗi và giữ hành vi launcher thông thường. |
| `--tile-renderer=topdown` / `isometric` | Ghi đè bộ kết xuất ô gạch của bộ sưu tập. |
| `--studio` | Mở Scenario Studio nếu có. |
| `--hot-reload`, `--no-hot-reload` | Ghi đè chính sách theo dõi tệp mặc định. |
| `--wait-for-debugger` | Hiện hộp thoại gắn trình gỡ lỗi trước khởi động. |

Thứ tự chọn là `--all-mods`, `--game=`, `--frontend`, rồi nạp mọi mod nếu có tham số phát triển như `--scene=`, `--itest=` hoặc `--run-tests`. Nếu không có các tùy chọn này, chỉ nạp launcher. Để mở một cảnh Godot gốc, truyền `.tscn` làm tham số vị trí.

## Trình chạy kiểm thử chung

```text
dotnet run --project tests/Cthangover.TestRunner -- --list
dotnet run --project tests/Cthangover.TestRunner -- --test unit --filter <VSTest-expression>
dotnet run --project tests/Cthangover.TestRunner -- --mod <id> --filter <pattern>
dotnet run --project tests/Cthangover.TestRunner -- --test resource_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test locale_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test coverage
```

Nếu không chọn, trình chạy dùng bộ mặc định trong `tests/tests.manifest.json`. Mục có `requiresExplicitSelection: true` cần ID kiểm thử chính xác. `--no-build` xác minh sản phẩm build sẵn. Xem báo cáo và nhật ký trong `tests/artifacts/runs/<run-id>/`. Mã thoát 0 là thành công.

Kiểm thử xUnit nằm trong `tests/Cthangover.Tests`. Kiểm thử mod trong `test_sources` biên dịch vào assembly riêng. Chạy trực tiếp bằng `--run-tests [--mod=<id>]`. Bộ GUI trong `test_suites` được gắn dưới tên `<host>__<suite>` khi khớp tiền tố kích hoạt hoặc có `--with-test-suites`. Với fixture trong `tests/fixtures/mods/`, dùng `--test-fixtures` và `--with-mods=<id>`. Kiểm thử có cửa sổ cần bộ kết xuất và màn hình thực.

Trong môi trường dùng chung `/workspace`, chạy cả bộ kiểm thử và tác vụ nặng trên máy chủ Windows qua `hostserver/client.py action`. Cung cấp `--description-ru`, đợi bằng `action-status <id> --wait` rồi xem mã thoát và nhật ký. Trong container chỉ chạy một kiểm thử hoặc thành phần cụ thể. Xem `/workspace/AGENTS.md` và `/workspace/hostserver/README.md`.

## Tự chơi và chụp ảnh

`--choices=0,1 --timeout=30` bật `dialog_base__autoplay` để đi tiếp hội thoại và chọn câu trả lời theo chỉ số. Dùng `--dialogs=N` để kết thúc sau N hội thoại ở game có khu trung tâm luôn hoạt động. Xem `[TEST_RESULT]`, lỗi và nhật ký biên dịch.

Dùng `--itest=doc_shots --doc-steps=<file> --shots=<directory>` cùng game để bật `dialog_base__doc_shots`. Nó chuyển cảnh, thao tác bảng, gửi đầu vào và lưu khung hình thực. `cthangover_game__site_shots` và `site/make-shots.ps1` chuẩn bị hình cho trang web. Giữ ảnh nguồn và dữ liệu phân tích bên ngoài kho mã mod.

## Trình kiểm tra và atlas

`validator` kiểm tra tham chiếu dữ liệu và kịch bản, lược đồ, điều kiện và tham số lạ. `resource_atlas` tìm tham chiếu thiếu phụ thuộc bắc cầu, bên cung cấp xung đột và bản vá thiếu phụ thuộc. Nó quét tập lệnh sự kiện bản đồ và liên kết dịch chuyển. Thiếu bên cung cấp sẽ tạo cảnh báo.

`locale_atlas` nối khai báo chuỗi với chỗ sử dụng. Khóa chưa khai báo, nội dung hay mã hóa không hợp lệ và khai báo mâu thuẫn là lỗi. Thiếu bản dịch sẽ cảnh báo và dùng văn bản dự phòng. Trình chỉnh sửa bản dịch đọc kết quả và ghi vào tệp của mod sở hữu.

Chạy trực tiếp `--resource-atlas` hoặc `--locale-atlas` để ghi báo cáo rồi thoát. Thêm `--with-test-suites` để kiểm tra cả tài nguyên kiểm thử chưa bật.

## Màu ảnh chụp

Giữ bộ kết xuất bình thường và `rendering/viewport/hdr_2d=true`. Dùng `Cthangover.Mods.Interface.View.ViewportCapture.SavePng(viewport, path)` hoặc `Take(viewport)` và giải phóng ảnh mà `Take` trả về. Với HDR 2D trên RenderingDevice, hàm chuyển RGB tuyến tính sang sRGB trước khi lượng tử hóa 8 bit. Nếu Compatibility đã trả màu mã hóa, hàm bỏ qua chuyển đổi. Chỉ gọi `Convert(Rgba8)` không đủ. Kiểm tra một khung hình trước khi chụp cả loạt.
