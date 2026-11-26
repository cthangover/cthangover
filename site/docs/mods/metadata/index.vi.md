# Metadata sự kiện cảnh và bản mod

Dùng `[SceneEvent]` để đưa mã vào chuỗi sự kiện của cảnh logic. Manifest định nghĩa định danh, phần phụ thuộc, thư viện và mục giao diện của mod.

## Lớp sự kiện cảnh

Gắn `[SceneEvent]` vào lớp triển khai `IExecutableEvent`. Lớp cơ sở `ExecutableEvent` của `dialog_base` đã triển khai giao diện này. Đối số bắt buộc là tên cảnh. Sự kiện đăng ký theo tên kiểu đầy đủ, dùng được trong `After` của sự kiện khác.

```csharp
using Cthangover.Core.Scenes;
using Cthangover.Mods.Dialog;
using Cthangover.Mods.Dialog.Executable;

namespace ExampleMod
{
    [SceneEvent("home_kitchen", Priority = 5)]
    public partial class KitchenWelcome : ExecutableEvent
    {
        protected override void CreateDialog(DialogQueue dialog)
        {
            dialog.PText("Welcome to the kitchen.");
        }
    }
}
```

`Priority` nhỏ chạy trước và mặc định là 0. `After` chỉ ID sự kiện cần chạy trước. `Condition` dùng cú pháp điều kiện kịch bản. `SceneManager` gộp sự kiện C# và `.scenario` vào một chuỗi, rồi phát `scene_entered` trước khi đưa vào hàng đợi. Để xử lý lúc rời cảnh, đăng ký `scene_exited`.

Mục `ui` gắn cảnh bảng hoặc lớp phủ vào vị trí có tên. Ưu tiên sắp xếp trong vị trí. Bộ lọc `scene` giới hạn mục vào cảnh logic.

## Trường manifest và ID mod

Dùng `id` cố định viết thường theo `snake_case`. Ví dụ `dialog_base` cho engine, `cooking` cho cơ chế, `cthangover_game` cho nội dung, `cthangover_murakami` cho chương truyện, `town_pack` cho tài nguyên và `map_editor` cho công cụ. Trò chơi được khởi chạy dưới dạng bộ sưu tập các gói này.

```json
{
  "id": "example_mod",
  "name": "Example Mod",
  "version": "0.1.0",
  "depends": ["dialog_base>=0.1.0", "cthangover_game>=0.1.0"],
  "sources": ["src/**/*.cs"],
  "categories": ["gameplay", "RPG"]
}
```

| Trường | Vai trò |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `legacy_save_id` | Định danh, tên hiển thị, phiên bản, tác giả và mô tả. `legacy_save_id` ánh xạ ID ô lưu cũ. |
| `sources`, `gd_sources`, `references` | Mẫu tệp C# và GDScript và tham chiếu assembly được quản lý đi kèm. |
| `depends`, `depends_native`, `conflicts_with` | Mod phụ thuộc, mẫu thư viện gốc và thông tin xung đột trong danh mục. |
| `test_sources`, `test_suites`, `fixture` | Tệp C# dành cho kiểm thử, bộ kiểm thử và fixture. |
| `integrations` | Mod ảo được gắn khi có đủ mod đối tác. |
| `ui`, `main_menu` | Bảng, lớp phủ trong trò chơi và mục trình đơn chính. |
| `categories` | Phân nhóm và bộ lọc danh mục. |

## Phần phụ thuộc và thư viện

Chỉ ghi ID thì chấp nhận mọi phiên bản. `>=`, `<=`, `>` và `<` so sánh các đoạn theo dấu chấm, điền 0 ở phần thiếu. `=` so sánh toàn phiên bản, `^` so phần đầu được yêu cầu. `?` cuối chuỗi cho phép thiếu mod phụ thuộc. Nếu đã chọn mod đó, phiên bản vẫn được kiểm tra. Mod phụ thuộc nạp trước. `conflicts_with` cung cấp thông tin cho danh mục, còn bộ nạp xử lý tập mod đã chọn.

`depends_native` chỉ tệp gốc `.dll`, `.so` hoặc `.dylib`. Bộ nạp giải nén tệp của nền tảng vào `user://mod_cache/native/` và cài bộ phân giải P/Invoke. Có thể đóng gói assembly .NET biên dịch sẵn trong `dll/`. Khi khởi động, chúng nạp trước khi biên dịch `sources` và qua cơ chế đăng ký thường. Dùng `references` cho thư viện được quản lý mà mã nguồn cần.

## Danh mục phân loại

`categories` là mảng chuỗi. Client cắt khoảng trắng, bỏ mục rỗng, gộp mục trùng không phân biệt hoa thường và giữ cách viết cùng thứ tự đầu tiên. Mục đầu là nhóm chính. Mảng rỗng hiển thị `other`. Bộ lọc gồm phân loại của mod đã cài và các danh mục.

Trình chỉnh sửa cho nhập tên tự do và chọn nhóm chính. Lưu phân loại chỉnh manifest trong thư mục phát triển. Gói đã cài và tệp nén chỉ đọc. Dịch bằng `mod_category/<tên>` trong `locale/`. Hệ thống thử cả khóa viết thường. Nếu thiếu bản dịch, tên hiển thị giữ cách viết tác giả.

Trường phân loại sai kiểu làm manifest bị từ chối hoặc mục danh mục bị bỏ qua. Keyserver nhận tối đa 32 chuỗi, mỗi chuỗi 64 ký tự Unicode và không chứa ký tự điều khiển.

- [Cấu hình và manifest](../configs/)
- [Thứ tự nạp](../load-order/)
- [Lớp bọc giao diện](../wrappers/)
- [Bus sự kiện](../events/)
