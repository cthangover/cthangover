# Đối số khởi động

Đặt đối số ứng dụng sau dấu phân cách `--` của Godot. Công tắc có dạng `--key`, còn tham số có giá trị dùng `--key=value`. Đặt giá trị chứa dấu cách trong ngoặc kép để shell truyền mỗi lần xuất hiện thành một đối số.

```shell
godot --path . -- --game=my_game --new --log-file="logs/dev run.log"
```

| Đối số | Mục đích |
|---|---|
| `--game=<id>`, `--new`, `--load=<slot>` | Chọn bộ sưu tập rồi bắt đầu trò chơi mới hoặc nạp ô lưu |
| `--with-mods=<id,id>`, `--all-mods` | Thêm ID vào lựa chọn hoặc nạp tất cả mod thông thường đã cài |
| `--scene=<name>`, `--frontend` | Yêu cầu một cảnh logic hoặc giữ giao diện trình khởi chạy |
| `--hot-reload`, `--no-hot-reload` | Bật hoặc tắt theo dõi tệp. Tùy chọn tắt rõ ràng được ưu tiên |
| `--development-control`, `--no-development-control`, `--allow-debug-scripts` | Điều khiển tính năng [DebugHost](debug-host.md) ngay khi khởi động |
| `--run-tests`, `--mod=<id>`, `--test-filter=<pattern>`, `--itest=<id,id>` | Chọn ca thử tự động hoặc bộ thử tích hợp. Có thể lặp lại `--itest` |
| `--with-test-suites`, `--choices=<id,id>`, `--timeout=<seconds>` | Gắn bộ thử, xác định thứ tự lựa chọn tự động hoặc đặt thời gian chờ cho bộ điều khiển |
| `--test-fixtures` | Đưa `tests/fixtures/mods/` vào nguồn khi chạy thủ công. Chọn mod thử bằng `--with-mods=<id>` |
| `--resource-atlas`, `--locale-atlas`, `--atlas-out=<path>` | Ghi báo cáo tài nguyên hoặc bản địa hóa |
| `--log-file=<path>`, `--wait-for-debugger` | Đổi đường dẫn nhật ký hoặc mời gắn trình gỡ lỗi trước khi khởi động |

## Đọc đối số trong C#

`GameLaunchArgs.Startup` là ảnh chụp ban đầu của đối số động cơ và người dùng. `GameLaunchArgs.Current` là ảnh chụp đang có hiệu lực. `Get<T>()` trả tham số có kiểu hoặc mặc định, `Contains<T>()` kiểm tra lần xuất hiện hợp lệ và `GetAll<T>()` đọc các đối số người dùng lặp lại theo thứ tự. Với `--log-file`, đối số người dùng được ưu tiên hơn đối số gốc của động cơ.

```csharp
using Cthangover.Core.Games;
using Cthangover.Core.Games.LaunchParameters;

var launch = GameLaunchArgs.Current;
var extraMods = launch.Get<WithModsParameter>().Value;
var startFresh = launch.Contains<NewGameParameter>();
```

Mỗi định nghĩa trong `Core/Games/LaunchParameters` có `Key`, `Documentation` và `Format`. Hàm tạo công khai không tham số cung cấp giá trị mặc định. Hàm tạo công khai nhận `string` phân tích giá trị sau `=` hoặc nhận `null` nếu là công tắc không kèm giá trị. Kiểu quyết định cấu trúc và tính hợp lệ. Cờ như `--all-mods` cũng là một tham số có kiểu.

## Đọc và đổi ảnh chụp đang có hiệu lực

`args.read` trả về các đối số động cơ và người dùng lúc khởi động cùng đối số người dùng đang có hiệu lực. `args.catalog` liệt kê khóa, định dạng, chủ sở hữu và giá trị lúc khởi động và hiện tại. Truyền `key` để lấy một định nghĩa. `args.set` nhận `arguments`, mảng đầy đủ các đối số người dùng mới, và kiểm tra giá trị đã biết trước khi thay ảnh chụp hiện tại. Hãy đưa vào mảng mọi đối số cần giữ. Ảnh chụp lúc khởi động và đối số động cơ giữ nguyên như đã ghi. Mã đọc `Current` sẽ thấy giá trị mới ở lần đọc tiếp theo. Những thay đổi chỉ được kiểm tra khi khởi động, chẳng hạn cho phép chạy script, vẫn cần tiến trình mới.
