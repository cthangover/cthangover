# Phiên bản và khả năng tương thích

## Định dạng lưu cũ

Để tải game cần có mục `__core__` trong `ModData`. Tệp `SaveData` cũ thiếu ô này cần được chuyển đổi. Lõi cũng không tự chuyển các khối `Characters`/`BattleSet`, `Inventory`/`Recipes` hay `Quests` cũ ra khỏi `__core__`. Từng hệ thống hiện đọc ô mod riêng và dùng giá trị ban đầu nếu không có dữ liệu.

## Cách so sánh phiên bản

`VersionHelper.Compare` bỏ khoảng trắng ở hai đầu, tách chuỗi theo dấu chấm và thêm `0` cho chuỗi ngắn hơn. Nếu hai phần đều chuyển thành `int` được thì so sánh theo số. Trường hợp khác dùng `String.CompareOrdinal`. Cặp khác nhau đầu tiên quyết định kết quả. Hàm so sánh coi phiên bản rỗng là `0.0.0.0`.

| Ví dụ | Kết quả |
| --- | --- |
| `1.0` và `1.0.0` | Bằng nhau sau khi bổ sung số 0. |
| `2.9` < `2.10` | So sánh phần khác nhau theo số. |
| `1b.2.0` | So sánh theo thứ tự ký tự đối với phần khác nhau có chữ cái. |
| `v2` > `v10`, `Enigma1.5`, `alpha-1` | Tiền tố, tên mã và nhãn cũng so sánh theo thứ tự ký tự. |

## Quy tắc tải

Trình tải so sánh `ModMetadata.ModVersion` của ô với `IModInfo.Version` của mod đang nạp. Nếu mod không khai báo phiên bản, trình tải dùng `0.0.0`. Nếu ô không lưu phiên bản, bước so sánh phiên bản mod được bỏ qua.

| Điều kiện | Kết quả |
| --- | --- |
| Mod bị thiếu hoặc bị tắt. | Giữ tạm ngưng với lý do `NotLoaded`. |
| Tệp lưu dùng phiên bản mod mới hơn. | Giữ tạm ngưng với lý do `Downgrade`. |
| Ô yêu cầu lõi mới hơn qua `MinCoreVersion`. | Giữ tạm ngưng với lý do `CoreTooOld`. |
| Ô vượt qua các kiểm tra trên. | Chuyển đến `OnLoad`. |
| Mod từ chối dữ liệu hoặc trình xử lý tải phát sinh ngoại lệ. | Giữ tạm ngưng với lý do `LoadFailed`. |

Ô vượt qua các kiểm tra được chuyển cho mod, kể cả dữ liệu từ phiên bản cũ. Xử lý chuyển đổi trong `OnLoad`. Các ô tạm ngưng được chuyển sang lần lưu sau, có thể khôi phục khi mod tương thích trở lại hoặc xóa hẳn trong cài đặt lưu. Mod mới chưa có dữ liệu được khôi phục nhận `OnJoinedExistingGame()` sau khi chuẩn bị các giá trị mặc định. Xem [Hệ thống lưu game](index.md).

## Đổi tên mod

Giữ `id` ổn định. Khi đổi ID, đặt ID cũ trong `legacy_save_id` của `manifest.json`. Tên cũ chỉ có hiệu lực nếu ID cũ vắng mặt trong bộ mod được nạp và chỉ một mod khai báo. Ô có ID hiện tại được ưu tiên, kể cả ô đang tạm ngưng.

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "0.1.0",
  "legacy_save_id": "old_mod_id",
  "sources": ["src/**/*.cs"]
}
```

## Quy tắc cho tác giả mod

- Dùng phiên bản dạng số như `0.1.0` trong `manifest.json`. Giá trị đi qua `ModManifest.Version` → `IModInfo.Version` → `ModMetadata.ModVersion`.
- Triển khai một `IModSaveable` cho mỗi mod. Lõi điền `ModId`, `ModName` và `ModVersion`. Mod chỉ định `MinCoreVersion`, `CustomData` tùy chọn và `Data`.
- Triển khai `bool OnLoad(ModSlot, out string)` để báo lỗi tải một cách rõ ràng. Phương thức cũ `OnLoadVoid` báo lỗi bằng ngoại lệ.
- Đánh phiên bản riêng cho từng khối `DataBlob`, đặt giá trị mặc định khi thiếu khóa và đảm bảo trạng thái mod không phụ thuộc vào thứ tự gọi.
