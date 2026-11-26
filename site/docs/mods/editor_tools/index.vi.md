# Công cụ phát triển

Bản mod có thể đăng ký cửa sổ chỉnh sửa và mở từ trình đơn công cụ trong trò chơi. `dev_tools` nhóm các công cụ biên soạn, còn `editor_tools` là gói tương thích của bảy công cụ ban đầu. `tools_base` cung cấp biểu mẫu và dịch vụ tệp chung, `scenario_tools_base` cung cấp tệp, cú pháp và mô hình đồ thị kịch bản.

## Đăng ký công cụ

Triển khai `IToolProvider` với `Id` duy nhất, `LocaleKey` và `CreateWindow()` trả `Window` của Godot. Triển khai `IToolBoxButton` với `ToolId` trùng ID của nhà cung cấp, `LocaleKey` cho nhãn và `IsVisible()` để xét hiển thị. Giao diện cũng khai báo `IconPath`. Trình đơn hiện dùng mục văn bản và một biểu tượng chung.

Bộ xử lý assembly tìm công cụ và nút khi nạp mod rồi gỡ khi dỡ mod. `ToolFactory.Instance.Get(id)` tra nhà cung cấp, `GetAll()` liệt kê tất cả. `ToolBoxButtonFactory.GetVisible()` cung cấp mục và `ToolBox` sắp theo tên đã dịch. Chọn mục sẽ mở `ToolWindow.ShowWindow(...)`. Các bảng trong manifest, như Scenario Studio, có nút riêng.

## Cửa sổ và bản nháp

`ToolWindow` thêm thanh tiêu đề có thể kéo, đổi kích thước, phóng to và đóng cho `Window`. Dùng `CreateFillContainer()`, `CreateToolbar()`, `CreateSidebar(...)` để bố trí. `SetDirty()` và `MarkClean()` cập nhật dấu chưa lưu. Khi đóng, cửa sổ hỏi về thay đổi chưa lưu. Ghi đè `Cleanup()` để giải phóng tài nguyên khi rời cây cảnh.

Công cụ xử lý tài liệu có thể dùng `IToolDraftState` để chụp bản nháp JSON và khôi phục lúc thay cửa sổ. Dùng thư mục bộ nhớ đệm được cấp cho tệp đính kèm và lưu dữ liệu không giữ tham chiếu đến trình sửa đang chạy. Debug Host mô tả quy trình thay cửa sổ.

## Chọn công cụ

| Bản mod | Công dụng |
|---|---|
| `scenario_editor` | Viết .scenario và đồ thị, sửa phần đầu và thử kịch bản. Dừng sẽ về tuyến trước, trừ khi kịch bản thử tự đổi cảnh. |
| `scene_editor` | Chỉnh cảnh logic, ảnh nền, âm thanh môi trường và liên kết kịch bản. |
| `scenario_studio` | Tạm dừng, chạy từng bước, đặt điểm dừng, quay lui và sửa hội thoại đang chạy. Thẻ Background quản lý các lượt NPC song song. |
| `scene_builder` | Kiểm tra và sửa nút cảnh Godot với xem trước trực tiếp. |
| `light_editor`, `interactive_editor`, `map_editor` | Chỉnh đèn nền, vùng bấm và vùng di chuyển. |
| `items_editor`, `characters_editor` | Chỉnh vật phẩm và nhân vật, gồm bản dịch, hình ảnh và dữ liệu trò chơi. |
| `rpg_editor`, `rpg_object_editor` | Vẽ lưới RPG, va chạm và hiệu ứng, đặt vật thể, tạo sự kiện và thử từ một ô. Trình sửa vật thể chỉnh các phần, trạng thái và biến thể. |
| `map2d_editor`, `fog2d_editor`, `map_battle_editor` | Soạn bản đồ địa hình chuẩn bị sẵn, hồ sơ sương mù và giao tranh theo lượt trên bản đồ. |
| `schema_tools` | Sửa thực thể theo lược đồ và ghép các dòng đã kiểm tra qua bảng lệnh. |
| `locale_editor`, `effects_editor` | Bổ sung bản dịch còn thiếu và xem trước hiệu ứng môi trường. |
| `catalog_export` | Tạo metadata danh mục và gói cài đặt. |

## Chỉnh sửa và lưu dữ liệu

Chọn mod cho phép ghi rồi lưu thực thể hoặc cảnh đã chỉnh. Trình sửa vật phẩm và nhân vật lưu thay đổi với mod phụ thuộc thành bản vá nhỏ trong mod đã chọn. Đặt lại trường sẽ lấy giá trị của mod sở hữu. Trình sửa giữ các trường ngoài biểu mẫu và có thể ghi tên vào tệp bản địa hóa. Trình sửa nhân vật có thể thêm lệnh gia nhập sau tương tác dùng chung, còn trình sửa vật phẩm có thể giao việc đặt vật phẩm nhặt được cho RPG Map Editor nếu có.

- [Tạo công cụ riêng](tutorial.md)
- [Bản đồ RPG](../rpg/)
- [Sự kiện bản đồ](../rpg/events.md)
- [Lược đồ](../schemas/)
- [Kịch bản nền](../scenes/scenarios/background.md)
- [Debug Host](../../core/debug-host.md)
