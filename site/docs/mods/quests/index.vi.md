# Nhiệm vụ

`quests_base` thêm nhật ký và theo dõi trạng thái, giai đoạn dạng số và thẻ của từng nhiệm vụ. Kịch bản có thể thay đổi hoặc dùng các giá trị này trong điều kiện.

## Định nghĩa và nhật ký

Tệp `Kind: quest` chứa các định nghĩa trong `Items`. Dùng `Id` ổn định, khóa bản địa hóa `Name` và đối tượng tùy chọn `StatusToDescription` nối số giai đoạn với khóa mô tả. Ví dụ lấy từ `mods/cthangover_game/quests/quests.json`.

```json
{
  "Kind": "quest",
  "Items": [
    {
      "Id": "AwakeningQuest",
      "Name": "quest/awakening",
      "StatusToDescription": {
        "0": "quest/awakening/0",
        "1": "quest/awakening/1",
        "2": "quest/awakening/2",
        "3": "quest/awakening/3",
        "4": "quest/awakening/4",
        "5": "quest/awakening/5"
      }
    },
    {
      "Id": "OldHouseQuest",
      "Name": "quest/old_house"
    }
  ]
}
```

Đặt bản dịch trong các tệp `locale/` của bản mod. Nhật ký ẩn nhiệm vụ `NotStarted`, hiển thị giai đoạn hiện tại và gạch các mục trước. Nhiệm vụ chưa có mô tả như `OldHouseQuest` vẫn có thể xuất hiện.

## Trạng thái và giai đoạn

`QuestBase.Status` dùng `NotStarted` (`0`) cho chưa bắt đầu, `Progress` (`1`) cho đang làm và `End` (`2`) cho hoàn thành. `quest.set_status` đọc tên không phân biệt hoa thường. Giai đoạn là số nguyên riêng trong `QuestData.Status`, đổi bằng `quest.set_data_status level=N`. Mỗi lệnh đổi đúng trường của nó.

```scenario
action quest.set_status quest_id=AwakeningQuest status=Progress
action quest.set_data_status quest_id=AwakeningQuest level=3
action quest.set_status quest_id=AwakeningQuest status=End
action quest.set_status quest_id=OldHouseQuest status=Progress
action quest.send_notification quest_id=OldHouseQuest
```

Các lệnh sau trích từ phần mở đầu của Cthangover. Lệnh thông báo hiện biểu ngữ cập nhật nhật ký đã dịch và giữ nguyên trạng thái nhiệm vụ.

## Thẻ, điều kiện và chiến đấu

Dùng `quest.add_tag` và `quest.remove_tag` với `quest_id` và `tag`. Khóa dịch thẻ trong nhật ký có dạng `{Name}/tag/{tag}`, ví dụ `quest/meeting/murakami/tag/wolf_battle`.

Điều kiện sau có trong `mods/cthangover_murakami/scenarios/murakami/meeting/murakami_meeting_after_battle.scenario`. Nó kiểm tra có thẻ trận sói và chưa có thẻ trận trùm.

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

Tích hợp nhiệm vụ của `turn_battle_base` áp dụng `new_tag` khi thắng nếu `battle.init` có `quest_id`. Ví dụ cũng chuyển sang `Battle` để bắt đầu trận.

## Sự kiện và dữ liệu lưu

| Sự kiện | Dữ liệu |
|---|---|
| `quest_status_changed` | `quest_id`, `old_status`, `new_status` |
| `quest_tag_changed` | `quest_id`, `tag`, `added` |

Sự kiện trạng thái được phát khi trạng thái thay đổi. `new_status` là văn bản truyền vào dịch vụ, nên có thể so sánh không phân biệt hoa thường. Sự kiện thẻ cũng chỉ phát khi có thay đổi. Lệnh sửa ID chưa biết sẽ ghi log và bỏ qua.

`quests_base` lưu trạng thái, giai đoạn và thẻ trong khối `Quests`. Factory khôi phục theo ID. Bản ghi của nhiệm vụ đang thiếu được giữ trong `Unresolved` và ghi lại vào lần lưu sau để có thể phục hồi khi bản mod trở lại. Ván mới đặt lại nhiệm vụ. Trong C#, dùng `IQuestService.Exists(id)` để kiểm tra trước khi gọi `Get(id)` nếu nhiệm vụ có thể không tồn tại.

- [Điều kiện kịch bản](../scenes/scenarios/dsl/conditions/)
- [Bus sự kiện](../events/)
