# Lệnh DSL kịch bản

Kịch bản chạy lệnh theo thứ tự. Các mod đã nạp quyết định lệnh có sẵn. `dialog_base` cung cấp các lệnh dưới đây, còn mod khác có thể bổ sung như `check` của `stat_checks`.

## Lựa chọn, nhãn và nhánh

Đặt `option` ngay sau `select`. Dòng trống hoặc chú thích kết thúc khối chọn. `key=` cho khóa bản địa hóa, văn bản trong dấu ngoặc kép là dự phòng. `select` cũng nhận ảnh `first=` và `second=`. `if=` sai sẽ ẩn lựa chọn. Nếu có dấu cách, đặt cả `if=...` trong dấu ngoặc kép. Nếu mọi mục bị ẩn, chạy dòng tiếp theo.

```scenario
select "What now?" key=choice/prompt
option "Go home" key=choice/home -> :home
option "Explore" key=choice/explore -> :explore
:home
switch_scene home_vestibule
end
:explore
goto target=next
:next
end
```

Dùng `:label` cục bộ. Mục chọn ưu tiên `-> :label`, `goto=label`, rồi `:label` theo vị trí. `goto` dùng mũi tên hoặc `target=label`. `when` chạy theo mũi tên nếu đúng và `else=` nếu sai. Với `wait=true timeout=8`, lệnh chờ điều kiện và dùng `else=` khi hết giờ. `end` kết thúc chạy. `empty` không làm gì.

## Hội thoại và giá trị tạm

`text` và `ptext` hỗ trợ `key=`, `first=character/expression`, `second=character/expression`, `hide_color=true` và `wait=false`. `ptext` thay `${var}` lúc chạy. `title` hiện tiêu đề lớn từ văn bản hoặc `key=`. `show_dialog` và `hide_dialog` bật tắt hộp. Lời thoại nền có thêm `who=`, `duration=` và `cue=`.

`set name value` giữ giá trị nguyên văn cho hội thoại hiện tại. `set name=expression`, `cset name expression` và `cset name=expression` tính số bằng `expressions_base`. `flag name value` ghi trạng thái game. Trong tương tác hoặc sự kiện bản đồ, `flag self.done 1` ghi vào phạm vi của thực thể đó. Cờ được lưu và có thể đánh thức kịch bản đang chờ chúng.

## Cảnh, âm thanh và hiệu ứng

| Lệnh | Công dụng |
|---|---|
| `background` | Chọn ảnh từ `backgrounds/` theo đường dẫn không có đuôi. |
| `background_color` | Đặt nền một màu bằng mã hex hoặc tên màu được hỗ trợ. |
| `background_show_hide` | Làm hiện hoặc mờ nền bằng `show` hay `hide`, `duration=` theo giây (mặc định 1), có thể thêm `wait=true`. |
| `switch_scene` | Vào cảnh logic hoặc tuyến đã đăng ký như `Battle`. `speed=` mặc định 4, `hidden=true` chỉ hiện nền. |
| `foreground` | Đặt ảnh phía trước nội dung. Chuỗi rỗng sẽ xóa ảnh. |
| `effect` | Phát hiệu ứng cảnh theo ID trong `effects/`. `EffectFactory` nạp các cảnh này từ mod dạng thư mục. |
| `music`, `music_pause`, `music_play` | Chọn danh sách như `playlists/tavern`, tạm dừng hoặc tiếp tục nhạc. |
| `sound` | Phát một lần âm thanh theo ID tài nguyên không có đuôi. |
| `light_set` | Đặt tối đa mười đèn tĩnh bằng mảng JSON một dòng. Các mục có `x`, `y` theo khung nhìn, `radius` theo pixel, `influence` và `color`. Không có đối số thì xóa đèn. |
| `light_use_time` | Dùng `true` hoặc `false` để bật tắt ảnh hưởng của thời gian trong ngày. |
| `delay` | Chờ theo giây (mặc định 1). Dùng `hidden` hoặc `hidden=true` để ẩn, hoặc truyền chú thích ở đối số thứ hai với `key=` tùy chọn. |
| `animation` | Phát khung từ ảnh gốc theo `start=` (mặc định 0) và `count=` (mặc định 1), hoặc `sprites=` với ID cách bằng dấu phẩy. `speed=` mặc định 1, `loop=` mặc định `true`. |

```scenario
background "prolog/villa"
background_show_hide show duration=0.5 wait=true
light_set [{"x":0.43,"y":0.58,"radius":500,"influence":1,"color":"#ffff00"}]
delay 1.5 hidden=true
```

## Vật thể tương tác và thông báo

`interactive_add id` thêm vật thể, `interactive_remove id` xóa một và `interactive_clear` xóa hết. `interactive_set id enabled=false` tắt nhấp, `interactive_set id visible=false` ẩn. Hai tùy chọn cũng nhận `true`.

`notify "Văn bản"` xếp thông báo vào hàng. `key=` có thể cung cấp bản dịch. Tối đa bốn thông báo cùng hiển thị, mỗi chiếc hiển thị mười giây.

## Chèn tệp

Dòng bắt đầu bằng `#` là chú thích. Dòng riêng `---` ngăn phần đầu và lệnh. Với kịch bản mới, dùng `include_syntax: explicit-v1` ở đầu tệp gốc và `$include{path}` để chèn đoạn trước khi phân tích. Đường dẫn tính từ tệp hiện tại. Nếu cần, bộ nạp thử đuôi `.json` và báo lỗi tệp thiếu hoặc vòng lặp. Kịch bản cũ dùng `${path}` để chèn. Cú pháp tường minh dành `${var}` cho thay thế lúc chạy.

```scenario
scene: home_kitchen
include_syntax: explicit-v1
---
$include{common/ambience.txt}
set player_name Marao
ptext "Welcome, ${player_name}!"
end
```

- [Điều kiện](conditions/)
- [Biểu thức](../expressions.md)
- [Hành động kịch bản](../actions/)
- [Kịch bản nền NPC](../background.md)
- [Vật thể tương tác](../../../interactives/)
- [Âm thanh](../../../sounds/)
