# Thao tác trong kịch bản

Triển khai `get_name()` và `run(ctx)` trong tập lệnh được `gd_sources` chọn. Bộ nạp đăng ký thao tác bằng tên không rỗng mà tập lệnh trả về. Khi kịch bản gọi thao tác, `run(ctx)` nhận một `GDActionContext`.

## Thao tác tối giản

Lưu tập lệnh thành `scripts/greet.gd`.

```gdscript
extends RefCounted

func get_name():
    return "my.hello"

func run(ctx):
    ctx.Log("EVENT", "Hello from GDScript!")
```

Gọi từ tệp `.scenario`.

```scenario
action my.hello
```

## Thao tác có tham số

```gdscript
extends RefCounted

func get_name():
    return "my.announce"

func run(ctx):
    var name = ctx.GetParam("name")
    var count = ctx.GetParam("count")
    if not name:
        name = "Unknown"
    if not count:
        count = "1"
    ctx.Log("EVENT", "Announcing: " + name + " x" + count)
```

```scenario
action my.announce name=Marao count=3
```

## Ngữ cảnh của thao tác

| Thành viên | Kiểu | Mô tả |
| --- | --- | --- |
| `GetParam(name)` | `string` | Đọc biến kịch bản, gồm tham số truyền qua `key=value`. Coi giá trị trống hoặc không có là chưa đặt. |
| `Log(category, msg)` | `void` | Ghi thông báo gỡ lỗi. |
| `LogWarning(category, msg)` | `void` | Ghi cảnh báo. |
| `Quests` | `GDQuestService` | Tra cứu nhiệm vụ và cập nhật trạng thái, tiến độ và thẻ. |
| `Character` | `GDCharacterService` | Thay đổi đội hình và mở khóa kỹ năng. |
| `Lighting` | `GDLightingService` | Điều khiển ánh sáng và việc sử dụng giờ trong game. |
| `Scene` | `GDSceneNodeService` | Tạo và gỡ nút cảnh. |
| `Inventory` | `GDInventoryService` | Tra cứu và thay đổi túi đồ. |
| `ModRegistry` | `GDModRegistryService` | Tra cứu các mod được nạp. |
| `PublishEvent(key, data)` | `void` | Gửi sự kiện vào bus toàn cục. Xem [Sự kiện](../../events/). |

## Phương thức dịch vụ

### GDQuestService

| Phương thức | Mô tả |
| --- | --- |
| `Exists(id)` | Kiểm tra nhiệm vụ đã được đăng ký chưa. |
| `SetStatus(id, status)` | Đặt trạng thái nhiệm vụ, ví dụ `"Progress"` hoặc `"End"`. |
| `SetDataStatus(id, level)` | Đặt giá trị số của tiến độ. |
| `AddTag(id, tag)` | Thêm thẻ cho điều kiện trong kịch bản. |
| `RemoveTag(id, tag)` | Gỡ một thẻ. |
| `SendNotification(id)` | Hiện thông báo cập nhật nhiệm vụ. |

```gdscript
func run(ctx):
    var qid = ctx.GetParam("quest_id")
    if ctx.Quests.Exists(qid):
        ctx.Quests.SetStatus(qid, "Progress")
        ctx.Quests.AddTag(qid, "started_by_gd")
        ctx.Quests.SendNotification(qid)
```

### GDCharacterService

| Phương thức | Mô tả |
| --- | --- |
| `AddToParty(type)` | Thêm một nhân vật vào đội của người chơi. |
| `SendNotification(type)` | Hiện thông báo có thành viên mới. |
| `AddSkill(id)` | Mở khóa kỹ năng theo ID. |

### GDLightingService

| Phương thức | Mô tả |
| --- | --- |
| `ClearDepthMap()` | Đặt lại bản đồ chiều sâu và albedo cho ánh sáng. |
| `SetUseTime(useTime)` | Bật hoặc tắt ánh sáng theo thời gian trong ngày. |

### GDSceneNodeService

| Phương thức | Mô tả |
| --- | --- |
| `Instantiate(scenePath, nodeName)` | Nạp PackedScene và thêm nút có tên vào cây cảnh. |
| `Remove(nodeName)` | Gỡ và giải phóng nút theo tên. |

### GDInventoryService

| Phương thức | Mô tả |
| --- | --- |
| `HasItem(id)` | Kiểm tra xem túi đồ có vật phẩm hay không. |
| `CheckCount(id)` | Trả về tổng số lượng vật phẩm trong các ô. |
| `Add(id, count)` | Thêm vật phẩm. Số lượng mặc định là 1. |
| `Remove(id, count)` | Bỏ vật phẩm. Trả về `true` khi thành công. Số lượng mặc định là 1. |

Dịch vụ túi đồ còn có `HasItemByItem(item)`, `CheckCountByItem(item)`, `AddByItem(item, count)` và `RemoveByItem(item, count)` cho đối tượng [GDItem](items.md).

### GDModRegistryService

| Phương thức | Mô tả |
| --- | --- |
| `IsLoaded(modId)` | Kiểm tra mod đã nạp chưa. |
| `GetOrderedModIds()` | Trả về ID mod theo thứ tự nạp. |

## Ví dụ thao tác hoàn chỉnh

```gdscript
extends RefCounted

func get_name():
    return "my.quest_and_char"

func run(ctx):
    var quest = ctx.GetParam("quest_id")
    var hero = ctx.GetParam("hero")

    ctx.Quests.SetStatus(quest, "Progress")
    ctx.Quests.AddTag(quest, "gds_managed")
    ctx.Quests.SendNotification(quest)

    ctx.Character.AddToParty(hero)
    ctx.Character.SendNotification(hero)

    if ctx.ModRegistry.IsLoaded("cthangover_game"):
        ctx.Log("EVENT", "cthangover_game is loaded")
```
