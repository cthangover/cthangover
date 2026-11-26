# Chiến đấu theo lượt

`turn_battle_base` cung cấp cảnh chiến đấu, hiệu ứng trạng thái, phần thưởng và điểm mở rộng. Lõi chiến đấu định nghĩa luật. Cthangover chọn `card_battle`, RPG Plus chọn `ff_battle` qua `battle.core` của bộ mod.

## Bắt đầu trận

Gọi `battle.set_core` trước `battle.init` để chọn lõi đã nạp. ID phân biệt hoa thường. Nếu bỏ qua, hệ thống dùng `battle.core` rồi đến lõi được đăng ký đầu tiên. Đặt ảnh nền trước nếu muốn giữ làm nền trận. `scene` là cảnh quay lại, `enemies` là danh sách ID nhân vật cách nhau bằng dấu phẩy.

```scenario
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_1
switch_scene Battle
end
```

`battle.init` lưu yêu cầu `BattleData`. `switch_scene Battle` nạp `scenes/battle/battle.tscn` và gọi `Init` rồi `Start`. `quest_id` và `new_tag` là tùy chọn. Tích hợp nhiệm vụ thêm thẻ sau chiến thắng. Trên bản đồ RPG, `rpg.battle` thực hiện chuyển cảnh và lưu ô quay lại.

## Lõi chiến đấu và hành động

Bản mod C# phụ thuộc `turn_battle_base` có thể triển khai `IBattleCore`. Bộ xử lý assembly đăng ký theo `Id`. Dùng `Init(playerChars, enemyChars, ctx)` để chuẩn bị, `Start()` để chạy vòng chiến đấu và `ActionProvider` để cung cấp bộ thực thi riêng.

`IBattleContext` có `RootNode`, `ApplyDamage`, `ScheduleAnimation`, `EndTurn` và `EndBattle`. Cách tính sát thương chung áp dụng `max(0, rawDamage - defence)`. Lõi có thể tự xử lý lượt và hoạt ảnh. `StatusEffectService.Of(character)` lấy hàng đợi của nhân vật.

`IActionExecutor.ActionId` khớp ID hành động. `ActionExecutorHub` tìm trong provider đang dùng rồi tới bộ đăng ký chung. `Execute(action, user, target)` trả `ChangedAttributes` chứa chênh lệch và kết quả. Khi không tìm thấy thì `Result = false`. GDScript có thể dùng `get_action_id()` và `execute(action, user, target)` để đăng ký toàn cục.

## Thưởng chiến thắng

`WingroundListenerConsumer` đăng ký các triển khai `IWingroundListener`. Màn thắng chia sẻ một `WingroundContext` ở `OnBeforeExpAward` trước khi cấp kinh nghiệm, `OnAfterLootGenerated` trước khi cấp chiến lợi phẩm và `OnBeforeShow` trước khi hiện báo cáo. Đổi `PlayerExpGained` hoặc `GeneratedLoot` ở giai đoạn tương ứng. `DefeatedEnemies` và `BattleData` cung cấp thông tin về trận. Lỗi của từng bộ xử lý được ghi log.

Script khai báo `get_winground_listener_id()` và có thể thêm `on_winground_before_exp`, `on_winground_after_loot` hoặc `on_winground_before_show`. Cầu nối truyền từ điển. Sửa `exp_gained` và `generated_loot` sẽ đồng bộ về dữ liệu trận, còn `defeated_enemies` là ảnh chụp dữ liệu.

```gdscript
extends RefCounted

func get_winground_listener_id() -> String:
    return "my_mod.double_exp"

func on_winground_before_exp(ctx) -> void:
    for id in ctx["exp_gained"]:
        ctx["exp_gained"][id] *= 2
```

## Hiển thị và trận trên bản đồ

Nút x1, x4 và x8 đổi `Engine.TimeScale` và lưu tốc độ đã chọn. Rời trận sẽ đặt lại x1. Lõi có thể xếp `IBattleAnimation` vào hàng, phát bằng `IBattleAnimationPlayer` trong `AnimationRegistry` và tiếp tục qua callback hoàn thành.

Để đánh theo lượt trên bản đồ 2D hiện tại, `map_battle` có `action map_battle.start id=<encounter>`. Lệnh sử dụng cuộc giao tranh được định nghĩa cho bản đồ. Cảnh thử dùng `map_battle_practice`.

- [Hiệu ứng trạng thái](../status_effects/)
- [Công thức chiến đấu](../stats/)
- [Bản đồ RPG và giao tranh](../rpg/)
- [Mở rộng chiến đấu bằng GDScript](../src/gdscript/battle.md)
