# Bản đồ thế giới và vùng di chuyển

`map_base` thêm bản đồ toàn màn hình với các điểm đến dẫn tới cảnh. Bản mod định nghĩa vùng và trạng thái ban đầu. Kịch bản có thể mở, khóa, hiện hoặc ẩn vùng theo cốt truyện.

## Tệp định nghĩa vùng

Đặt mảng `Items` trong một tệp JSON dưới `map/` của bản mod. Bộ nạp đọc `map/*.json` theo thứ tự nạp mod. Định nghĩa cùng `ID` được nạp sau sẽ thay định nghĩa trước. Ví dụ rút gọn hai mục từ `mods/cthangover_game/map/map.json`.

```json
{
  "Items": [
    {
      "ID": "home",
      "points": [[0.59, 0.26], [0.62, 0.24], [0.61, 0.19], [0.56, 0.20]],
      "scene": "home_outside",
      "description": "mapzone/home/info",
      "locked": false,
      "hidden": false
    },
    {
      "ID": "home_label",
      "title": "mapzone/home",
      "label_pos": [0.60, 0.15]
    }
  ]
}
```

### Các trường

| Trường | Ý nghĩa |
|---|---|
| `ID` | ID vùng dùng cho hành động và dữ liệu lưu. Viết `ID` bằng chữ hoa. |
| `points` | Các đỉnh đa giác trên bản đồ. Cần ít nhất ba điểm để vẽ và cho phép nhấp vào vùng. |
| `title`, `description` | Khóa bản địa hóa của tên và mô tả tùy chọn trong thẻ. |
| `scene` | ID cảnh đích. ID rỗng hoặc chưa biết sẽ khóa điểm đến. Cảnh hiện tại được đánh dấu là vị trí của người chơi. |
| `image`, `image_pos` | Tài nguyên dấu chỉ tùy chọn và vị trí trên bản đồ. |
| `label_pos` | Vị trí tùy chọn của nhãn. Vùng có nhãn mà không có dấu chỉ chỉ hiện chữ, không có thẻ di chuyển và không nằm trong bộ đếm. |
| `locked`, `hidden` | Trạng thái khóa và hiển thị ban đầu. Vùng ẩn không xuất hiện trên bản đồ hay bộ đếm. |

Tọa độ là cặp `[x, y]` từ 0 đến 1 theo ảnh nền. Một điểm đến có thể chỉ dùng đa giác. `MapWidget` nạp tài nguyên nền `map`.

## Mở bản đồ

Manifest của `map_base` đăng ký bảng `map` ở `ModBeforeUIPanel` và thêm nút vào thanh công cụ. `UiHost` tạo `scenes/ui/map_widget.tscn`. Nút dùng để bật hoặc tắt bản đồ. Escape, nút đóng và thao tác di chuyển thành công cũng đóng bản đồ.

## Hành động trong kịch bản

Mỗi hành động nhận `zone_id`. Engine ghi cảnh báo khi không biết vùng đó.

| DSL | Kết quả |
|---|---|
| `action map.open_zone` | Cho phép đi tới vùng nếu cảnh hợp lệ. |
| `action map.close_zone` | Khóa đường tới vùng. |
| `action map.show_zone` | Hiện vùng. |
| `action map.hide_zone` | Ẩn vùng. |

```scenario
action map.open_zone zone_id=home
action map.show_zone zone_id=home_label
```

## Lưu và chỉnh sửa

`MapZoneService` áp dụng các giá trị `open`, `visible` đã đổi trên mặc định của tệp. Khi trạng thái thực tế đổi, dịch vụ phát `MapZoneChangedEvent` để cập nhật bản đồ đang mở. `RuntimeSerializer` lưu thay đổi vào `MapZones` trong `__core__`. Ván mới xóa chúng, còn vùng chưa thay đổi dùng mặc định mới nhất trong JSON.

Dùng `map_editor` để chỉnh tọa độ đa giác, dấu chỉ và nhãn, chọn cảnh đích rồi xem trước trong widget thật của trò chơi. Khi lưu, trình chỉnh sửa ghi `map/*.json` của mod đã chọn và làm mới bản đồ đang chạy. Trình chỉnh sửa và trò chơi dùng chung `MapZoneRules` và `MapZoneStyle`.

[Tạo công cụ tùy chỉnh](../editor_tools/tutorial.md)
