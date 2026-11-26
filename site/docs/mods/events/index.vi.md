# Bus sự kiện

`ModEventBus` cho mod đang nạp phát sự kiện và đăng ký thay đổi trạng thái. C# dùng lớp con `ModEvent`. Tập lệnh dùng khóa chuỗi và từ điển. Autoload Godot cung cấp lớp chuỗi.

## Đăng ký C#

```csharp
using Cthangover.Core.Events;
using Cthangover.Core.Utils;

ModEventBus.Subscribe<SceneEnteredEvent>(e =>
{
    GameLogger.Log("MY_MOD", $"Entered {e.SceneName}");
}, priority: 0, modId: "my_mod");
```

Gọi `ModEventBus.Subscribe<T>(handler, priority, modId)` và giữ delegate nếu cần hủy đăng ký sau. `[LifecycleEvent]` chạy ưu tiên số nhỏ trước. Ưu tiên bằng nhau và sự kiện thường giữ thứ tự đăng ký. Trình xử lý chạy đồng bộ trên luồng phát. Ngoại lệ ghi vào `EVENT_BUS` và các trình xử lý sau vẫn chạy.

Truyền ID mod để `ClearForMod(modId)` gỡ đăng ký khi dỡ mod. Dỡ assembly cũng gỡ đăng ký định kiểu của mã được dỡ. Dùng `Unsubscribe<T>(handler)` để hủy riêng.

## GDScript và sự kiện tự tạo

`Publish` định kiểu gọi C# trước. Trên luồng chính có autoload, `[EventKey]` cũng gửi từ điển tới lớp chuỗi. Thuộc tính công khai không null, kể cả kế thừa, được đổi sang `snake_case`. Ví dụ `SceneName` thành `scene_name`. Đối tượng Godot được truyền qua tham chiếu. Bên phát đặt `SenderModId` và `Tick`, mặc định `null` và `0`.

```csharp
using Cthangover.Core.Events;

[EventKey("my_mod_ready")]
public sealed class MyReadyEvent : ModEvent
{
    public string Message { get; init; }

    public static void Send(string message)
    {
        ModEventBus.Publish(new MyReadyEvent { SenderModId = "my_mod", Message = message });
    }
}
```

```gdscript
func on_mod_event_my_mod_ready(data: Dictionary) -> void:
    print(data.get("message", ""))
```

Phương thức GDScript `on_mod_event_<key>(data)` tự đăng ký với khóa đó. Lớp chuỗi gọi theo thứ tự đăng ký. `ctx.PublishEvent(key, data)` gửi thẳng đến bên đăng ký chuỗi. C# có thể dùng `ModEventBus.Instance.Subscribe(key, callable, modId: ...)`. Xem [Vòng đời GDScript](../src/gdscript/lifecycle.md).

## Sự kiện hệ thống game

| Kiểu và khóa | Khi phát |
| --- | --- |
| `SceneExitedEvent`, `SceneEnteredEvent`<br>`scene_exited`, `scene_entered` | Rời hoặc vào cảnh logic. Khi vào có `scene_name` và `root`. |
| `ShellReadyEvent`<br>`shell_ready` | Giao diện sẵn sàng, kèm `root`. |
| `BattleStartedEvent`, `BattleEndedEvent`<br>`battle_started`, `battle_ended` | Bắt đầu và kết thúc trận từ `turn_battle_base`. Khi kết thúc có `result` như `victory` hay `defeat`. |
| `CharacterDiedEvent`, `CharactersDefeatedEvent`<br>`character_died`, `characters_defeated` | Nhân vật trong trận chết hoặc nhóm bị đánh bại. Tuyển mộ nghe sự kiện nhóm. |
| `QuestStatusChangedEvent`, `QuestTagChangedEvent`, `QuestDataStatusChangedEvent`, `QuestStateRestoredEvent`<br>`quest_status_changed`, `quest_tag_changed`, `quest_data_status_changed`, `quest_state_restored` | Trạng thái, thẻ hoặc tiến độ số của nhiệm vụ đổi. Sự kiện số có `old` và `new`. Khi khôi phục nhiệm vụ từ tệp lưu, phát `QuestStateRestoredEvent`. |
| `FlagChangedEvent`, `InteractiveStateChangedEvent`, `MapZoneChangedEvent`<br>`flag_changed`, `interactive_state_changed`, `map_zone_changed` | Đổi cờ cốt truyện hoặc vùng bản đồ, hoặc gỡ vật thể tương tác. |
| `ConditionStateChangedEvent`<br>`condition_state_changed` | Dữ liệu điều kiện dùng chung đổi. Sự kiện có thể đến trước khi cập nhật xong, nên hoãn việc đọc. |
| `InventoryChangedEvent`, `TimeTickEvent`<br>`inventory_changed`, `time_tick` | Túi đồ hoặc giờ trong game đổi. |
| `NewGameStartedEvent`<br>`new_game_started` | Trạng thái đã đặt lại cho ván mới. |
| `DialogEndedEvent`<br>`dialog_ended` | Hội thoại kết thúc. Nếu có sự kiện sở hữu, `locker_id` chỉ nó. `dialog_id` hiện chưa đặt. |
| `NotificationRequestedEvent`<br>`notification_requested` | Có yêu cầu thông báo. |
| `ModLoadedEvent`, `ModResourcesReadyEvent`<br>`mod_loaded`, `mod_resources_ready` | Nạp mod hoặc tài nguyên sẵn sàng. |
| `ScenarioContentChangedEvent`, `ModSetReloadedEvent`<br>`scenario_content_changed`, `mod_set_reloaded` | Định nghĩa đổi hoặc nạp lại mod xong. Kiểm tra `applied` trước khi dựng lại. |
| `BarkSpeechEvent`<br>`npc_speech` | Lời thoại bắt đầu, hết hoặc bị ngắt. Xem [Kịch bản NPC nền](../scenes/scenarios/background.md). |

Với `scene_entered`, nền và âm nền có ưu tiên 0 và 5, `audio_base` chọn nhạc ở 10, `UiHost` xử lý giao diện gắn cảnh ở 30. `SceneManager` dựng hàng đợi khi đổi cảnh. `SceneComposedEvent` báo kết quả xét ứng viên.

`DialogStartedEvent`, `RecruitJoinedEvent` và `RecruitLeftEvent` có khai báo trong mã. Engine hiện không phát chúng.
