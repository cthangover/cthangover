# API lưu game cho mod

Triển khai một lớp công khai `IModSaveable` trong mã nguồn thông thường của mỗi mod. `ModAssemblyLoader.RegisterAssembly(assembly, modId)` gọi `ModSaveableConsumer`, nơi đăng ký trình xử lý vào `ModSaveableRegistry`.

## Quy ước cho trình xử lý

```csharp
namespace ExampleMod
{
    using Cthangover.Core.Mods;
    using Cthangover.Core.Settings;

    public class CounterSave : IModSaveable
    {
        public static int Visits { get; set; }

        public void OnSave(ModSlot slot)
        {
            // ModId, ModName and ModVersion are already populated.
            slot.Data["Visits"] = new DataBlob(1, Visits);
        }

        public bool OnLoad(ModSlot slot, out string errorMessage)
        {
            errorMessage = null;
            if (slot?.Data == null || !slot.Data.TryGetValue("Visits", out var blob))
                return true;
            if (blob.Version != 1)
            {
                errorMessage = "Unsupported Visits blob version";
                return false;
            }
            Visits = blob.ReadJson<int>();
            return true;
        }

        public void OnJoinedExistingGame()
        {
            // Optional: supply starter state when no slot was restored.
        }
    }
}
```

`CollectSaveData()` điền `ModId`, `ModName` và `ModVersion` trước khi gọi `OnSave`. Trình xử lý có thể đặt `MinCoreVersion`, `CustomData` tùy chọn và ghi dữ liệu vào `Data`. Khi lưu thường, ngoại lệ trong `OnSave` được ghi nhật ký và ô mới bị bỏ qua. Điểm lưu để nạp lại mod cần trạng thái đầy đủ sẽ thất bại trong trường hợp này.

`DispatchLoad(modData, failedModIds)` chuyển ô tương thích cho `OnLoad`. Nếu trả `false` hoặc phát sinh ngoại lệ, ô gốc được giữ với lý do `LoadFailed`. Các ô tương thích khác vẫn được nạp. `OnLoad` mặc định gọi phương thức cũ `OnLoadVoid`, nên triển khai ít nhất một phương thức. Xử lý chuyển đổi trong mod và tránh phụ thuộc thứ tự các trình xử lý.

Sau khi khôi phục, `NotifyJoined(restoredModIds)` gọi `OnJoinedExistingGame()` cho mod không có dữ liệu khôi phục, kể cả ô tạm ngưng hoặc bị từ chối. Triển khai quy trình đặt lại cho ván mới riêng. `OnJoinedExistingGame()` mặc định không làm gì.

## Khối dữ liệu và chuyển đổi

Dùng `TryGetValue` khi khóa có thể vắng mặt và kiểm tra `blob.Version` trước khi đọc. Đánh phiên bản cho mỗi khối riêng, chuyển DTO cũ khi nạp và chỉ ghi phiên bản hiện tại. Trả `false` kèm lý do nếu không thể chuyển. Chọn một cách truy cập mỗi khối. Ghi cả đối tượng JSON và ghi từng khóa có thể đè dữ liệu của nhau.

- JSON dùng `new DataBlob(2, data)` và `ReadJson<T>()`.
- Khóa-giá trị dùng `SetInt`/`GetInt`, `SetFloat`/`GetFloat`, `SetString`/`GetString`, `SetBool`/`GetBool`. Sau khi ghi theo khóa, gọi `GetBytes()` để cập nhật dữ liệu byte trước khi đặt khối vào ô.
- Nhị phân dùng `new DataBlob(bytes)` hoặc `SetBytes`/`GetBytes`.

## API danh sách lưu

| Thành viên SaveService | Công dụng |
| --- | --- |
| `SaveDirectory`, `Path` | Thư mục Godot và đường dẫn thật của game đang hoạt động. |
| `Save(fileName)`, `Load(fileName)` | Lưu hoặc tải một ô logic của game đang hoạt động. |
| `BuildPackage(saveId)`, `ApplyPackage(package, sourceName)` | Tạo hoặc áp dụng gói lưu trong bộ nhớ. |
| `GameDirectory(gameId)` | Lấy thư mục lưu của một game. |
| `ListSaves(gameId)` | Liệt kê mọi ô lưu của một game cùng phần xem trước. |
| `GetSaveSlots(slotCount)` | Điền lưới cũ, gồm cả ô trống. |
| `ListGamesWithSaves()` | Liệt kê game có tệp lưu. |
| `NextSlotName(gameId)` | Lấy tên ô logic trống tiếp theo. |
| `ReadPackage(gameId, fileName)` | Đọc gói mà chưa áp dụng. |
| `BackupSave(gameId, fileName)` | Tạo bản sao lưu. |
| `CopyGameSaves(fromGameId, toGameId)` | Chép tệp lưu sang game khác và cập nhật ID game trong gói. |
| `LastLoadDormancy` | Xem phân loại ô ở lần tải gần nhất. |
| `PurgeDormantData()` | Dọn ô tạm ngưng khỏi tệp và phiên hiện tại. |
| `DeleteSave(fileName)` | Xóa JSON và PNG của ô trong game đang hoạt động. |

Tệp lưu theo game dùng `user://saves/<game_id>/`. Chạy không có game dùng `user://saves/`. ID game và tên ô được chuẩn hóa cho hệ thống tệp.

## Xem trước và ảnh thu nhỏ

`RuntimeSerializer.ReadSlotPreview(metadata)` đọc `CurrentSceneName`, `GameTime` và `CharacterCount` từ `CustomData` của ô lõi. `SaveSlotInfo` còn cung cấp ID game và cấu hình mod khi lưu. Xem [Mô hình dữ liệu](data-model.md).

`SaveScreenshotService.CaptureAndSave(fileName)` thu nhỏ texture nền hiện tại thành PNG 320×180 cạnh JSON. Nếu thiếu nền, hệ thống dùng ảnh một màu. `LoadScreenshot(fileName)` đọc từ game đang hoạt động, còn `LoadScreenshotFromPath(path)` đọc PNG theo đường dẫn. Cả hai trả `null` nếu thiếu tệp hoặc không đọc được.
