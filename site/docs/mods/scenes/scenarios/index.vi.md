# Kịch bản và DSL

Tệp `.scenario` gồm lệnh hội thoại, lựa chọn và thao tác trong game. Để tự chạy khi vào cảnh, thêm đầu mục siêu dữ liệu rồi đến `---`. Tập lệnh được vật thể tương tác hoặc sự kiện RPG gọi trực tiếp có thể bỏ đầu mục.

## Cấu trúc tệp

```scenario
scene: target_scene_name
priority: 10
condition: QuestId.hasTag("tag_name")
save_allowed: true
is_one_run: false
light_use_time: true
---
# Script body starts after ---
background "path/to/bg"
text "- Hello, traveller." key=locale_key first=marao/smile
select "[What do you do?]" key=choice_key
option "Ask about the town" key=opt_1 -> :town
option "Leave" key=opt_2 -> :exit

:town
text "- The town is just down the road." key=town/directions
end

:exit
switch_scene home_outside
end
```

## Siêu dữ liệu trước `---`

| Trường | Kiểu | Mặc định | Ý nghĩa |
| --- | --- | --- | --- |
| `scene` | `string` | — | ID cảnh đích. Bắt buộc để đăng ký tệp làm sự kiện cảnh. |
| `channel` | `string` | `dialog` | `dialog` chạy trong hàng đợi chính. `ambient` do `npc_barks_base` chạy. Xem [Kịch bản NPC nền](background.md). |
| `priority` | `int` | `0` | Giá trị thấp chạy trước. Mọi kịch bản đủ điều kiện đều có thể vào hàng đợi. |
| `after` | `string` | — | ID sự kiện phải chạy trước sự kiện này. |
| `condition` | `expression` | — | Chạy khi biểu thức đúng. Xem [Điều kiện](dsl/conditions/). |
| `save_allowed` | `bool` | `false` | Dùng `save_allowed: true` để cho phép lưu ở cảnh này. Bộ phân giải hiện bật quyền khi thấy bất kỳ giá trị Boolean hợp lệ nào, nên bỏ trường này nếu kịch bản không nên cấp quyền. |
| `is_one_run` | `bool` | `false` | Ghi ID khi kịch bản chạy một lần hoàn tất. Các lượt vào sau bỏ qua ID đó. |
| `light_use_time` | `bool` | — | Bật hoặc tắt ánh sáng theo giờ trong game. Bỏ trường để giữ thiết lập hiện tại. |

## Ví dụ trong game

### Nhà bếp mặc định

```scenario
scene: home_kitchen
priority: 10
---
light_set [{"x":0.6731463,"y":0.4611617,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.13467516,"y":0.3151215,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### Nhà bếp với mod Cooking

```scenario
scene: home_kitchen
priority: 5
---
light_set [{"x":0.43052286,"y":0.5760054,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.103702,"y":0.26946074,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit
option "Cook" key=rooms/kitchen/opt_cook -> :cook

:exit
switch_scene home_vestibule
end

:cook
action toggle_cooking_workbench
end
```

Kịch bản nấu ăn ưu tiên 5 vào hàng đợi trước bản gốc ưu tiên 10. Chọn rời đi sẽ chuyển đến tiền sảnh và xóa các sự kiện nhà bếp còn lại. Nếu tập lệnh kết thúc mà không chuyển cảnh, sự kiện trong hàng tiếp theo có thể chạy.

### Phòng ngủ cho phép lưu

```scenario
scene: home_bedroom
save_allowed: true
priority: 10
---
select "Your bedroom. You can rest here." key=rooms/bedroom/prompt
option "Leave" key=rooms/bedroom/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### Sự kiện tương tác chạy một lần

Ví dụ này lấy từ bộ kiểm thử `interactives` của `interactive_base`.

```scenario
scene: interactives_test
priority: 10
is_one_run: true
---
interactive_add kitchen_lamp
end
```

Sau khi hoàn tất, tập lệnh đèn được bỏ qua ở các lần ghé tiếp theo.

## Thêm hoặc thay kịch bản

ID kịch bản là tên tệp bỏ `.scenario`, bất kể thư mục con. Lịch sử hoàn tất, `after:` và Scenario Studio dùng ID đó.

Để thêm sự kiện, chọn tên duy nhất như `my_novel_town_shop` và đặt ID đích trong `scene:`. Có thể dùng cảnh của mod khác.

Để thay thế, giữ cùng tên tệp và khai báo mod gốc trong `depends`. Phụ thuộc được nạp trước. Định nghĩa cuối có cùng ID được dùng, kể cả khi đổi cảnh đích. Atlas tài nguyên báo xung đột giữa các bên cung cấp không có phụ thuộc.

## Cách tạo hàng đợi

Với kênh `dialog`, engine thu thập kịch bản cảnh và lớp `[SceneEvent]`, sắp theo `priority` rồi đặt phụ thuộc `after:` trước sự kiện tham chiếu. Engine bỏ các sự kiện chạy một lần đã hoàn tất và ứng viên không đạt điều kiện. Các sự kiện còn lại vào hàng đợi theo thứ tự. Xem [Cảnh](../).
