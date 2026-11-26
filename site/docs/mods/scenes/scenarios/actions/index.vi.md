# Thao tác trong kịch bản

`action` gọi cơ chế game từ kịch bản. Lõi và các mod trong bộ sưu tập hiện tại cung cấp thao tác. C# triển khai `IScenarioAction`. GDScript triển khai `get_name()` và `run(ctx)`.

## Gọi thao tác

```scenario
action namespace.action_name param1=value1 param2=value2
```

Viết `key=value` không có khoảng trắng quanh `=`. Lệnh ghi tham số có tên vào biến hội thoại để thao tác đọc bằng `GetParam`. DSL dành riêng `name` và `key`, nên hãy đặt biến riêng nếu thao tác cần chúng. Thao tác không tồn tại hay ngoại lệ được ghi nhật ký và kịch bản tiếp tục.

## Chuẩn bị trận chiến

```scenario
background "town/meetingmurakami/00031-3535505844"
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

Các thao tác này đến từ `turn_battle_base`. Đặt nền trước. `battle.set_core` chọn lõi đã nạp theo ID đúng chữ hoa thường, như `card_battle` hoặc `ff_battle`. `battle.init` chuẩn bị trận, còn `switch_scene Battle` đi vào trận. `scene` là nơi quay lại, `enemies` là danh sách ID địch phân cách bằng dấu phẩy.

`quest_id` và `new_tag` là tùy chọn. Nếu đã nạp tích hợp nhiệm vụ, thẻ được thêm khi thắng.

## Thao tác thường dùng

| Thao tác | Biến hội thoại | Công dụng |
| --- | --- | --- |
| `party.add` | `id` | Thêm nhân vật từ mẫu vào đội. |
| `character.send_notification` | `type` | Hiện thông báo thành viên mới. |
| `character.add_skill` | `skill_id` | Cấp kỹ năng và thêm thẻ `GrantsAction` vào quỹ hành động nếu có. |
| `quest.set_status` | `quest_id`, `status` | Đặt trạng thái nhiệm vụ. Dùng `NotStarted`, `Progress` hoặc `End`, không phân biệt hoa thường. |
| `quest.set_data_status` | `quest_id`, `level` | Đặt tiến độ nhiệm vụ dạng số. |
| `quest.add_tag` | `quest_id`, `tag` | Thêm thẻ nhiệm vụ. |
| `quest.remove_tag` | `quest_id`, `tag` | Gỡ thẻ nhiệm vụ. |
| `quest.send_notification` | `quest_id` | Hiện thông báo cập nhật nhiệm vụ. |
| `scene.instantiate` | `path`, `name` | Tạo nút có tên từ `PackedScene` của Godot. |
| `scene.remove_object` | `name` | Gỡ nút theo tên. |
| `ui.toggle_panel` | `name` | Bật tắt `Control` theo tên hoặc mục `ui` của manifest theo ID. Xem ví dụ Cooking bên dưới. |
| `lighting.clear_map` | — | Xóa bản đồ chiều sâu và albedo của ánh sáng. |
| `map.open_zone` / `map.close_zone` | `zone_id` | Cho phép hoặc chặn đi đến vùng trên bản đồ thế giới. |
| `map.show_zone` / `map.hide_zone` | `zone_id` | Hiện hoặc ẩn vùng bản đồ. Thay đổi vùng được lưu. |

```scenario
set name cooking_workbench
action ui.toggle_panel
```

Cooking còn cung cấp `action toggle_cooking_workbench`. Xem mọi lược đồ trong [danh mục tham số](catalog.md).

## Viết thao tác

Trình tiếp nhận assembly tự đăng ký thao tác C#. Tích hợp tường minh có thể gọi `ScenarioActionFactory.Instance.RegisterAssembly(assembly, modId)`. Khi trùng tên, mod đứng sau trong thứ tự nạp đã tính được ưu tiên, kể cả nếu GDScript của mod đứng trước đăng ký muộn hơn. Dùng tiền tố riêng cho tên mới.

`IActionContext` cho phép dùng dịch vụ game và nhật ký. `GetParam` trả chuỗi, nên cần chuyển số và xử lý giá trị thiếu. Khai báo nguồn C# trong `manifest.json`. Tập lệnh dùng `gd_sources`. Xem [Ngữ cảnh thao tác GDScript](../../../src/gdscript/actions.md).

```csharp
using Cthangover.Core.Actions;

public class TreasureAction : IScenarioAction
{
    public string Name => "my_mod.treasure";

    public void Run(IActionContext ctx)
    {
        var itemId = ctx.GetParam("item");
        if (string.IsNullOrEmpty(itemId) ||
            !int.TryParse(ctx.GetParam("count"), out var count) || count <= 0)
            return;

        ctx.Inventory.Add(itemId, count);
    }
}
```

```scenario
action my_mod.treasure item=food/ration count=5
```
