# Bản đồ RPG, vật thể và sự kiện

`rpg` thêm thế giới dạng lưới vào `shell2d_base`. Dùng WASD hoặc phím mũi tên để đi, Shift để chạy và E/F để tương tác với vật thể hoặc sự kiện trước mặt. Cả đội đi theo trưởng nhóm và tập hợp sau khi dịch chuyển. Hình đi bộ lấy từ `Charset` của trưởng nhóm. Giao diện đi giữa các cảnh nằm trong [hướng dẫn bản đồ thế giới](../map/).

## Tạo bản đồ

Lưu ví dụ vào `maps/meadow.json`. Thêm `rpg>=0.1.0`, một trình kết xuất ô và `village_pack>=0.1.0` vào phần phụ thuộc hoặc bộ mod. Định nghĩa cảnh logic `my_meadow`, vào bằng `switch_scene my_meadow` hoặc chọn làm cảnh khởi đầu. ID bản đồ trùng tên cảnh và không có `/`.

```json
{
  "Kind": "rpg_map",
  "Items": [{
    "Id": "my_meadow", "Name": "my_game/meadow/name",
    "Width": 4, "Height": 3,
    "Legend": {"g": "village_pack/ground/grass"},
    "Ground": ["gggg", "gggg", "gggg"],
    "Collision": ["....", "....", "...."],
    "Spawn": {"X": 1, "Y": 1, "Dir": "Down"}
  }]
}
```

| Trường | Ý nghĩa |
|---|---|
| `Width`, `Height`, `TileSize`, `PatchSize`, `Zoom` | Kích thước theo ô, số pixel ảnh mỗi ô (32), cỡ mảng vật liệu (128) và độ phóng (2). |
| `Legend` | Một ký tự cho mỗi ID vật thể. Dấu chấm là ô trống. |
| `Ground`, `Structure` | Các hàng ô bề mặt và đoạn nối. |
| `Collision` | `.` theo va chạm vật thể, `#` chặn, `o` bắt buộc cho đi qua. |
| `Strokes` | Chỉnh sửa ô theo thứ tự trên hàng cơ sở. Bản vá gộp nét theo `Id`. |
| `Spawn`, `Variant` | `X`, `Y`, `Dir` ban đầu và biến thể vật thể mặc định. |
| `Ambient`, `LightMode`, `Lights` | Màu ánh sáng, chế độ `cycle`/`day`/`night`, đèn với bán kính tính theo ô. |
| `Atmosphere`, `Effects` | Bầu không khí bản đồ và cấu hình hoặc mặt nạ vẽ thêm. |
| `Events` | Hình chữ nhật sự kiện vô hình. Xem phần sự kiện bản đồ. |
| `Encounters` | Thiết lập tùy chọn cho giao chiến ngẫu nhiên, được `rpg__battles` đọc. |

## Vật thể và vị trí đặt

Đặt thực thể tái sử dụng `rpg_object` trong `objects/` và `rpg_placement` trong `placements/`. ID vị trí là `<map>/<local_id>`. `surface` dùng `Surface`, `segment` dùng `Segment` cho tường hay hàng rào nối nhau, `sprite` dùng `Parts` và `Footprint`, còn `actor` chiếm một ô với `Charset`, `Facing`, `Column` và `Route` tùy chọn.

```json
{
  "Kind": "rpg_placement",
  "Items": [{
    "Id": "my_meadow/chest",
    "Object": "village_pack/chest", "X": 2, "Y": 1,
    "Interact": {"Trigger": "Use", "Commands": [
      "text \"There is a note inside.\"", "flag self.opened 1", "end"
    ]}
  }]
}
```

Bề mặt mặc định đi qua được, các dạng còn lại chặn đường. `Solid` có thể thay mặc định. `Footprint.Size` đặt chiều rộng và cao, `Footprint.Solid` đánh dấu ô chặn bằng `#`. Va chạm đặt rõ trên bản đồ có ưu tiên. `Hidden` tắt hình vẽ, va chạm và tương tác.

Dùng từng ảnh PNG trong `rpg_images/`. Mỗi phần có thể đặt `Id`, `Image` không có đuôi, `Crop` theo pixel, `At` và `Size` theo ô, `Geometry`, bộ lọc phép chiếu `Only`, `DrawOrder` và `SortOffset`. `Anchor` đặt điểm đứng và sắp xếp theo ô.

Vật thể có thể kế thừa qua `Extends` và khai báo `Variants` có tên. Vị trí đặt chồng dữ liệu lên vật thể và biến thể được chọn. Mục `States` khớp cuối cùng thay các thành phần mà nó chỉ định. Trong ví dụ, `self.opened` chỉ cờ `my_meadow/chest:opened`.

`Interact` có thể chạy `Scenario` rồi đến `Commands` nội tuyến. Các lệnh nối thêm vẫn chạy khi kịch bản dùng chung kết thúc bằng `end`. Để di chuyển trực tiếp, dùng `Teleport` gồm `Map`, `X`, `Y`, `Dir`.

## Chiến đấu và dịch chuyển

Khi chọn cả `rpg` và `turn_battle_base`, engine nạp `rpg__battles`. `rpg.battle` bắt đầu trận và quay lại ô bản đồ đã lưu. Chiến thắng đặt `win_flag` thành `1`. Trong tương tác, `win_flag=self.won` chỉ đánh dấu vị trí đang dùng. Kết thúc kịch bản sau khi bắt đầu trận.

```scenario
action rpg.battle enemies=rpg_wolf,rpg_slime win_flag=my_wolf_dead
end
```

Có thể đặt `"Encounters": {"Steps": 48, "Groups": ["rpg_slime", "rpg_slime,rpg_slime"]}` trên bản đồ để gặp địch ngẫu nhiên. Số bước 0 tắt gặp địch. Lệnh dịch chuyển có sẵn trong `rpg`.

```scenario
action rpg.teleport map=rpg_village x=1 y=8 dir=right
end
```

## Kết xuất, trình chỉnh sửa và dữ liệu lưu

Chọn `tile.renderer: topdown` để nhìn từ trên xuống bằng ô vuông hoặc `tile.renderer: isometric` để dùng hình thoi 2:1. Thêm `tile_topdown_base` hoặc `tile_isometric_base` tương ứng. `--tile-renderer=isometric` ghi đè cho một lần chạy. Hai cách hiển thị dùng chung tọa độ và ID sự kiện.

RPG Map Editor sửa lưới, va chạm, mặt nạ hiệu ứng, vị trí đặt và sự kiện, đồng thời thử chơi từ một ô đã chọn. RPG Object Editor sửa vật thể, các phần, trạng thái, biến thể và nhập PNG. Hai trình dùng trình kết xuất của trò chơi và ghi thay đổi tới mod phụ thuộc dưới dạng bản vá trong mod được chọn có quyền ghi.

Ô lưu `rpg` giữ `Position`. Cờ cốt truyện, gồm `self.`, nằm trong `Flags` của lõi. Giữ nguyên ID vị trí đặt và sự kiện khi cập nhật.

- [Định nghĩa cảnh](../scenes/)
- [Hiệu ứng](../effects/)
- [Sự kiện bản đồ](events.md)
- [Dữ liệu lưu](../save/data-model.md)
- [Công cụ phát triển](../editor_tools/)
