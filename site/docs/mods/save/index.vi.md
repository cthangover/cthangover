# Hệ thống lưu game

`SavePackage` chứa ô dành riêng `__core__`, các ô của mod trong `ModData`, cấu hình trò chơi lúc lưu trong `Game` và các ô tạm ngưng được giữ trong `Dormant`. Lõi chuyển dữ liệu cho chủ sở hữu để họ tự giải mã.

## Vị trí tệp lưu

Tệp lưu và ảnh thu nhỏ PNG nằm trong `user://saves/<game_id>/`. Danh sách lưu không có giới hạn số ô cố định. `slot_1`, `slot_2` và các tên tương tự là tên logic. Khi chạy để phát triển mà không chỉ định game, hệ thống dùng thư mục lưu chung. `Game` ghi lại ID, tên, phiên bản bộ sưu tập và phiên bản từng mod tại thời điểm lưu. Khi tải lại, hệ thống không yêu cầu cài lại bộ mod cũ.

## Lưu và tải

```mermaid
flowchart TD
    S[Lưu] --> C[Chuẩn bị ô của lõi]
    S --> M[Thu thập ô của các mod]
    C --> P[Ghi gói kèm Game và Dormant]
    M --> P
    P --> L[Đọc và kiểm tra ô của lõi]
    L --> D[Phân loại các ô của mod]
    D --> R[Khôi phục ô tương thích]
    D --> K[Giữ ô không tương thích trong Dormant]
    R --> J[Thông báo cho mod tham gia ván đã bắt đầu]
```

Để tải game cần có ô hợp lệ của lõi. Hệ thống đối chiếu từng ô với các mod **đang được nạp** và phiên bản của chúng, khôi phục trạng thái lõi rồi chuyển dữ liệu tương thích. Một ô được giữ ở trạng thái tạm ngưng nếu thiếu mod, phiên bản mod thấp hơn, mod cần lõi mới hơn hoặc từ chối dữ liệu. Các lỗi cục bộ này không làm gián đoạn toàn bộ quá trình tải. Lý do gồm `NotLoaded`, `Downgrade`, `CoreTooOld`, `LoadFailed`.

Dữ liệu tạm ngưng được chuyển nguyên vẹn sang lần lưu sau và có thể khôi phục khi mod tương thích quay lại. Cơ chế mới chưa có dữ liệu bắt đầu với mặc định của ván mới và nhận lệnh gọi `IModSaveable.OnJoinedExistingGame()`. Có thể chủ động dọn dữ liệu tạm ngưng trong cài đặt lưu bằng `SaveService.PurgeDormantData()`. Mod sở hữu cũng giữ lại các bản ghi vật phẩm và nhiệm vụ chưa nhận diện được.

## Quyền sở hữu trạng thái

Lõi lưu thời gian, đèn, kỹ năng và quỹ hành động, kịch bản đã hoàn thành, thay đổi bản đồ thế giới và các cờ cốt truyện. Nhân vật, túi đồ, công thức, nhiệm vụ, vị trí trong RPG, chỉ số, trang bị, thành viên tuyển mộ và lịch sử NPC nền nằm trong các ô riêng của từng mod. `map_battle` lưu trạng thái cuộc chạm trán giữa các lệnh. `turn_battle_base` không lưu trận đang diễn ra. Vị trí chạy của các hội thoại song song chỉ tồn tại trong phiên.

Khi bỏ một cơ chế khỏi bộ sưu tập, ô lưu của nó vẫn được giữ. Các tệp lưu từ trước khi hệ thống con chuyển ra khỏi `__core__` không tự chuyển đổi. Xem [Quản lý phiên bản](versioning.md).

Mod đã đổi tên có thể khai báo `legacy_save_id` trong `manifest.json` để nhận lại một ID ô cũ. ID cũ phải vắng mặt trong tập mod hiện tại và chỉ một mod đang hoạt động được khai báo ID đó.

## Quy ước cho mod

Triển khai `IModSaveable`. Khi được phát hiện, mỗi mod nhận một ô. Lõi điền `ModId`, `ModName`, `ModVersion`. Mod đặt `MinCoreVersion`, `CustomData` tùy chọn và `Data`. DTO siêu dữ liệu hiện không có `IsRequired`. Hãy đánh phiên bản dữ liệu, xử lý khóa bị thiếu và chỉ lưu trạng thái của chính mod.

`__core__` là ô dành riêng. Sau khi tải, hệ thống chọn cảnh theo `CurrentSceneName` trong phần xem trước của lõi. Trạng thái mod được khôi phục trước khi chơi tiếp.

- [Mô hình dữ liệu](data-model.md) — gói, chủ sở hữu ô, dữ liệu và trường xem trước.
- [API cho mod](api.md) — trình xử lý lưu, di chuyển dữ liệu và các phương thức của danh sách lưu.
- [Phiên bản và tương thích](versioning.md) — so sánh phiên bản và xử lý ô tạm ngưng.
