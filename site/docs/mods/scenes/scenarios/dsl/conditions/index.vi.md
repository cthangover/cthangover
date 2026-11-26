# Điều kiện dùng chung cho kịch bản

Dùng `condition:` để quyết định kịch bản có thể chạy hay không. Cùng bộ phân tích phục vụ `when`, `option … if=`, trạng thái vật thể RPG và sự kiện bản đồ. Điều kiện rỗng cho kết quả đúng. Lỗi cú pháp được ghi nhật ký và cho kết quả sai.

## Kiểm tra nhiệm vụ

`quests_base` cung cấp điều kiện nhiệm vụ. Dùng đúng ID và tên thuộc tính. Thiếu nhiệm vụ thì điều kiện sai.

| Biểu thức | Ý nghĩa |
| --- | --- |
| `QuestId.hasTag("tag")` | Nhiệm vụ có thẻ. |
| `QuestId.notHasTag("tag")` | Nhiệm vụ tồn tại và không có thẻ. |
| `QuestId.IsActive` | Trạng thái là `Progress`. |
| `QuestId.Status <op> N` | So sánh trạng thái theo số. `NotStarted` = 0, `Progress` = 1, `End` = 2. |
| `QuestId.DataStatus <op> N` | So sánh bộ đếm tiến độ nhiệm vụ. |

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks
```

Kịch bản Murakami dưới đây đủ điều kiện sau trận sói và trước thẻ chiến thắng trùm. Nó vào hàng đợi cùng các sự kiện đủ điều kiện khác. `priority` quyết định thứ tự, còn `after:` đưa sự kiện phụ thuộc lên trước sự kiện tham chiếu. Xem [Kịch bản](../../).

## Cờ cốt truyện

Đặt bằng `flag door open` hoặc `ScenarioCondition.SetFlag`. Cờ được lưu và xóa khi bắt đầu ván mới. `set` và `cset` tạo biến hội thoại riêng. Xem [Biểu thức](../../expressions.md).

```scenario
condition: door_unlocked == "true"
condition: counter >= 3
condition: self.done == 1
```

Nếu cả hai vế phân tích được thành số nguyên thì dùng được mọi phép so sánh. Giá trị khác dùng `==` và `!=` chính xác. Cờ vắng mặt cho kết quả đúng với `!=` và sai với các phép khác.

`self.done` đọc cờ `done` của đối tượng hiện hành. Với sự kiện bản đồ, phạm vi là `<map>/<local_id>` và khóa lưu là `<scope>:done`. Kịch bản nền lấy phạm vi từ vai trò neo. `self.` ngoài phạm vi là lỗi. Xem [Sự kiện RPG](../../../../rpg/events.md) và [Kịch bản nền](../../background.md).

## Kết hợp điều kiện

Dùng `==`, `!=`, `>`, `>=`, `<`, `<=` để so sánh. `true` và `false` là biểu thức Boolean hợp lệ. Từ ưu tiên cao xuống thấp, `!` phủ định, `&&` yêu cầu cả hai và `||` yêu cầu ít nhất một. Dùng ngoặc để nhóm.

```scenario
condition: !AwakeningQuest.hasTag("tutorial_done") && (AwakeningQuest.hasTag("woke_up") || AwakeningQuest.hasTag("in_alley"))
condition: AwakeningQuest.Status >= 2
condition: MainQuest.DataStatus >= 10
condition: AwakeningQuest.hasTag("met_marao") && boss_battle == "done"
```

## Điều kiện của mod

| Biểu thức | Mod và công dụng |
| --- | --- |
| `item('money/coin') >= 5` | `items_base` đếm vật phẩm trong túi. |
| `stat(cha) >= 5`, `stat('hero', cha) >= 5` | `stats_base` đọc chỉ số của người chơi hoặc nhân vật được chỉ định. |
| `level() >= 2`, `level('hero') >= 2` | `stats_base` kiểm tra cấp. |
| `archetype(warrior)`, `archetype('hero', warrior)` | `stats_base` kiểm tra lớp nhân vật. |
| `equipped('classic/iron_sword')` | `equipment` kiểm tra trang bị đang mặc. Tham số đầu tùy chọn để chọn nhân vật. |
| `near("guard", "player", 4)`, `can_hear("guard", "source")` | `npc_barks_base` kiểm tra khoảng cách hoặc nghe bằng vai trò của kịch bản nền. |

Tập lệnh có `get_condition_name()` và `evaluate(flags, args)` có thể đăng ký tên như `gds.is_rain`. Nó được xét trước bộ phân tích nhiệm vụ chung. Tham số có chỉ số dạng chuỗi. Xem [Điều kiện GDScript](../../../../src/gdscript/conditions.md).
