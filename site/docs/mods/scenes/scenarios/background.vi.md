# Kịch bản chạy nền của NPC

`npc_barks_base` chạy đồng thời nhiều chương trình `.scenario` trên bản đồ RPG. NPC nói qua bong bóng trong khi người chơi vẫn có thể đi lại. Mỗi lần chạy có `DialogRuntime`, biến, thời gian chờ và trình gỡ lỗi riêng, dùng bộ phân tích của `dialog_base`.

![Hai cuộc trò chuyện của NPC tại cổng thành trong Junior Reaper & Paper Grief](/img/docs/npc-concurrent.png)

## Tạo cuộc trò chuyện

Thêm `npc_barks_base` vào bộ mod, đặt các nhân vật được nêu và lưu tệp tại `scenarios/ambient/greeting.scenario`. ID của kịch bản là `ambient/greeting`. Dùng `key=` và tệp bản địa hóa để dịch lời thoại.

```scenario
scene: my_meadow
channel: ambient
actor.guard: my_meadow/guard
anchor: guard
condition: near("guard", "player", 4)
cooldown: 30
once: false
priority: 0
---
:greet
action npc.look who=guard target=player
text "Good evening." who=guard duration=3 cue=guard_greeting
end
```

| Phần đầu | Ý nghĩa |
|---|---|
| `channel: ambient` | Chọn chế độ chạy nền. Nếu bỏ qua thì dùng hội thoại chặn thông thường. |
| `scene` | ID cảnh logic. |
| `actor.<role>` | Người tham gia bắt buộc. ID vị trí đầy đủ bắt đầu bằng `<scene>/`. |
| `anchor` | Người nói mặc định và phạm vi `self.`. Nếu bỏ qua thì dùng vai được khai báo đầu tiên. |
| `condition` | Điều kiện kiểm tra trước khi chạy. |
| `cooldown` | Số giây chờ sau khi kết thúc, hữu hạn và không âm. Mặc định là 30. |
| `once` | Nếu là `true`, sau khi hoàn thành sẽ không chạy lại. Mặc định là `false`. |
| `priority` | Xét giá trị nhỏ trước. Nếu bằng nhau thì sắp theo ID. |
| `variation` | Nhóm tùy chọn gồm các biến thể hội thoại trong cùng cảnh. |
| `on`, `cue`, `source_actor` | Giai đoạn lời thoại, tín hiệu bắt buộc và bộ lọc tùy chọn theo ID vị trí chính xác của người nói. |

Nhân vật phải hiển thị, đứng yên và sẵn sàng tham gia. Hệ thống giữ chỗ cho tất cả người tham gia cùng lúc và tạm dừng tuyến đường của họ. Tối đa 32 cuộc trò chuyện có thể chạy với các nhân vật khác nhau. Nhấn E/F với một người tham gia sẽ ngắt lời thoại nền để người chơi tương tác.

Gán cùng `variation` cho nhiều tệp. Bộ điều phối xáo thứ tự ID và loại một mục khỏi vòng hiện tại khi mục đó thực sự chạy. Nhóm dùng chung thời gian chờ, gồm một khoảng ngắn sau khi bị ngắt. Xem nhóm `market_prices` trong `junior_reaper_paper_grief`.

## Lệnh và điều kiện

Các lệnh được phép gồm `text`, `ptext`, `when`, `goto`, `delay`, `flag`, `set`, `cset`, `end` và `action npc.look`. Lời thoại chờ hết thời gian đọc và từ chối `wait=false`. `who=` chọn vai đã được giữ chỗ. `duration=` là số giây dương, nếu bỏ qua sẽ ước tính từ 2 đến 8 giây. `npc.look` giữ nhân vật quay về phía mục tiêu.

Trên bản đồ RPG, `near("guard", "player", 4)` kiểm tra khoảng cách trong bốn ô. Bán kính là số nguyên từ 0 đến 1000. `visible("guard")` kiểm tra trạng thái hiển thị logic, `moving("player")` kiểm tra di chuyển, còn `can_hear("guard", "source")` kiểm tra phạm vi nghe tám ô. `player` và `source` là vai dành riêng. `source` là người nói gây ra phản ứng. Hệ thống không gian khác có thể dùng `BarkSpatialWorld` để đặt hình học và quy tắc nghe riêng.

`when` hỗ trợ `wait=true` với `timeout` dương và hữu hạn. Khi điều kiện đúng, lệnh nhảy theo mũi tên. Khi hết thời gian, lệnh dùng `else=`. Nếu thiếu đích tương ứng, lệnh chạy tiếp dòng sau. Hội thoại chặn cũng dùng được dạng này.

```scenario
when "!near(\"guard\", \"player\", 5)" wait=true timeout=8 else=still_here -> :left
:still_here
text "Still here?" who=guard
end
:left
text "There they go." who=guard
end
```

## Phản ứng với lời thoại

`cue=` trong lời thoại phát sự kiện. Một kịch bản khác có thể nghe `speech.started` hoặc `speech.finished` và lọc người nói bằng `source_actor`.

```scenario
scene: my_meadow
channel: ambient
actor.vendor: my_meadow/vendor
on: speech.finished
cue: guard_greeting
source_actor: my_meadow/guard
condition: can_hear("vendor", "source")
cooldown: 30
---
:reply
action npc.look who=vendor target=source
text "Evening!" who=vendor duration=2
end
```

Phản ứng được xử lý trong một lượt cập nhật thế giới sau đó. Bộ điều phối bỏ sự kiện trùng, khác phiên, cũ hơn hai giây mô phỏng và chuỗi phản ứng sâu hơn tám cấp. `speech.interrupted` là giai đoạn riêng. Hai giai đoạn nêu trên dùng làm tín hiệu phản ứng.

## Vá khối có nhãn

Đặt bản vá trong `patches/scenarios/` và khai báo phụ thuộc vào mod chứa kịch bản gốc. `replace` giữ nhãn và thay nội dung tới nhãn kế tiếp. `remove: greet` xóa khối. `append_blocks: true` thêm khối có nhãn sau nội dung kết thúc bằng `end`. Bộ biên dịch từ chối nhãn trùng và lệnh nhảy tới nhãn không tồn tại.

```scenario
patch_of: ambient/greeting
replace: greet
---
text "The market closes soon." who=guard duration=3
end
```

## Chỉnh sửa và dữ liệu lưu

Scenario Editor kiểm tra và xem trước các lượt chạy nền. Thay đổi đã lưu có hiệu lực với lượt chạy sau. Thẻ Background trong Scenario Studio hiển thị định nghĩa và lượt chạy. Chọn một lượt để tạm dừng, chạy từng bước, tiếp tục, đẩy thời gian, dừng hoặc khởi động lại. Điểm dừng dùng ID nguồn, còn việc chọn lượt chạy dùng ID thực thi.

![Scenario Studio hiển thị một kịch bản nền đang chạy](/img/docs/npc-studio.png)

Trình đơn chặn sẽ dừng mô phỏng và đồng hồ đọc. Công cụ biên tập có thể quan sát khi thế giới vẫn chạy, và Studio có chế độ tạm dừng toàn bộ. Rời cảnh hay nạp lại thế giới hoặc mod sẽ giải phóng nhân vật. `History` trong ô lưu `npc_barks_base` giữ ID hoàn thành, thời gian chờ và trạng thái biến thể. Lượt chạy hiện tại và sự kiện lời thoại là dữ liệu tạm thời. Lượt bị ngắt không được đánh dấu hoàn thành. Cờ cốt truyện vẫn được lưu bình thường.
