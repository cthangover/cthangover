# Thứ tự nạp mod

Game đã chọn hoặc launcher quyết định các mod ứng viên. Bước khám phá chọn một bản cài theo ID dựa trên ưu tiên thư mục gốc rồi theo phiên bản nếu cùng ưu tiên. Thứ tự nạp áp dụng cho bộ đang hoạt động. Xem [Đóng gói ZIP](../zip/) để biết quy tắc trùng bản cài.

## Phụ thuộc và phiên bản

Khai báo trong `manifest.json` theo mẫu `modId[operator][version][?]`.

```json
{
  "id": "my_mod",
  "version": "0.1.0",
  "depends": ["ui_base>=0.1.0", "stats_base^0.1?"]
}
```

| Giới hạn | Ý nghĩa |
| --- | --- |
| `ui_base` | Mọi phiên bản. |
| `ui_base>=1` | Ít nhất bằng phiên bản chỉ định. |
| `ui_base>1` | Lớn hơn phiên bản chỉ định. |
| `ui_base<=2` | Không lớn hơn phiên bản chỉ định. |
| `ui_base<2` | Nhỏ hơn phiên bản chỉ định. |
| `ui_base=1.0` | Khớp mọi phần sau khi thêm `0`. `1.0` khớp `1.0.0`. |
| `ui_base^1.0` | Chỉ khớp tiền tố được nêu. `1.0` khớp `1.0.5` nhưng không khớp `1.1.0`. |
| `ui_base>=1?` | Tùy chọn nếu vắng khỏi tập đã chọn. Nếu có thì phải đúng phiên bản. |

Phép so sánh khoảng dùng số nếu cả hai phần là số nguyên, còn lại so theo thứ tự ký tự. `=` và `^` so văn bản từng phần. Thiếu phụ thuộc bắt buộc, khai báo sai hay sai phiên bản sẽ loại mod phụ thuộc khỏi tập hoạt động. Kiểm tra lặp lại để áp dụng việc loại dây chuyền. Tránh phụ thuộc vòng.

`conflicts_with` xuất hiện trong chi tiết mod và danh mục. Engine vẫn cho phép các mod đó cùng nạp.

## Cách sắp thứ tự

Lõi tính độ sâu phụ thuộc. Mod không có phụ thuộc đang hoạt động có độ sâu 0. Mod có phụ thuộc đứng sau phụ thuộc sâu nhất một cấp. Phụ thuộc tùy chọn nếu có cũng được tính. Cùng cấp thì theo vị trí trong `user://mod_load_order.json`, rồi theo ID không phân biệt hoa thường với mod ngoài danh sách.

```json
["ui_base", "stats_base", "my_mod"]
```

Thứ tự hoạt động cuối được lưu thành mảng ID. Các mục thêm hoặc bỏ được đối chiếu khi đổi tập mod. ID đứng trước trong cùng cấp được nạp trước. Màn hình Mod và bộ sưu tập hiện thứ tự đã tính và không có nút sắp lại.

## Ghi đè tài nguyên

| Tài nguyên | Hành vi |
| --- | --- |
| `shaders/, backgrounds/, music/` | Mod nạp sau có thể cung cấp cùng khóa tệp. |
| `Kind + Id` | Định nghĩa có cùng kiểu và ID thay định nghĩa trước. |
| `locale/*.properties` | Chuỗi đến sau thay giá trị cùng khóa. |
| `scenarios/*.scenario` | Tên tệp khác nhau tạo sự kiện riêng. Định nghĩa cuối cùng tên gốc được dùng kể cả khi đổi cảnh đích. Sự kiện có thứ tự `priority` và `after:` riêng. |
| `scenes/*.json` | Định nghĩa cùng cảnh nối phông nền và hợp nhất trường như `defaultAmbient`, `defaultScenario`, `shell` không rỗng cùng `saveAllowed` được ghi rõ. |
| `patches/**/*.json` | Mảng vá thông thường thay giá trị cũ. Dùng `$add` hoặc `$remove` để chỉnh. Xem [Thao tác mảng](../patches/arrays-and-identity.md). |

Dùng ID và đường dẫn duy nhất cho nội dung mới. Để chủ động thay tài nguyên của mod khác, khai báo nó trong `depends` và dùng cùng khóa tài nguyên. Atlas báo bên cung cấp xung đột không có quan hệ phụ thuộc. Bộ phân giải có thể ghi việc thay thế vào nhật ký hoặc `ModConflictRegistry`.
