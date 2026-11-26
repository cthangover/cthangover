# 剧本动作

在 `gd_sources` 选中的脚本中实现 `get_name()` 和 `run(ctx)`。加载器会将脚本返回的非空名称注册为动作名。剧本调用动作时，`run(ctx)` 会收到 `GDActionContext`。

## 最小动作

将脚本保存为 `scripts/greet.gd`。

```gdscript
extends RefCounted

func get_name():
    return "my.hello"

func run(ctx):
    ctx.Log("EVENT", "Hello from GDScript!")
```

从 `.scenario` 文件调用。

```scenario
action my.hello
```

## 带参数的动作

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

## 动作上下文

| 成员 | 类型 | 说明 |
| --- | --- | --- |
| `GetParam(name)` | `string` | 读取剧本变量，包括用 `key=value` 传入的参数。空值和缺失值均按未设置处理。 |
| `Log(category, msg)` | `void` | 写入调试消息。 |
| `LogWarning(category, msg)` | `void` | 写入警告。 |
| `Quests` | `GDQuestService` | 查询任务并更新状态、进度和标签。 |
| `Character` | `GDCharacterService` | 调整队伍并解锁技能。 |
| `Lighting` | `GDLightingService` | 控制光照和是否使用游戏时间。 |
| `Scene` | `GDSceneNodeService` | 实例化和删除场景节点。 |
| `Inventory` | `GDInventoryService` | 查询和修改物品栏。 |
| `ModRegistry` | `GDModRegistryService` | 查询已加载的模组。 |
| `PublishEvent(key, data)` | `void` | 向全局事件总线发送事件。参见[事件](../../events/)。 |

## 服务方法

### GDQuestService

| 方法 | 说明 |
| --- | --- |
| `Exists(id)` | 检查任务是否已注册。 |
| `SetStatus(id, status)` | 设置任务状态，例如 `"Progress"` 或 `"End"`。 |
| `SetDataStatus(id, level)` | 设置数值进度。 |
| `AddTag(id, tag)` | 添加可用于剧本条件的标签。 |
| `RemoveTag(id, tag)` | 删除标签。 |
| `SendNotification(id)` | 显示任务更新通知。 |

```gdscript
func run(ctx):
    var qid = ctx.GetParam("quest_id")
    if ctx.Quests.Exists(qid):
        ctx.Quests.SetStatus(qid, "Progress")
        ctx.Quests.AddTag(qid, "started_by_gd")
        ctx.Quests.SendNotification(qid)
```

### GDCharacterService

| 方法 | 说明 |
| --- | --- |
| `AddToParty(type)` | 将角色加入玩家队伍。 |
| `SendNotification(type)` | 显示新队员加入的通知。 |
| `AddSkill(id)` | 按 ID 解锁技能。 |

### GDLightingService

| 方法 | 说明 |
| --- | --- |
| `ClearDepthMap()` | 重置光照所用的深度图和反照率图。 |
| `SetUseTime(useTime)` | 启用或停用按游戏时段变化的光照。 |

### GDSceneNodeService

| 方法 | 说明 |
| --- | --- |
| `Instantiate(scenePath, nodeName)` | 加载 PackedScene 并将具名节点添加到场景树。 |
| `Remove(nodeName)` | 删除并释放指定名称的节点。 |

### GDInventoryService

| 方法 | 说明 |
| --- | --- |
| `HasItem(id)` | 检查物品栏是否包含该物品。 |
| `CheckCount(id)` | 返回各槽位中该物品的总数量。 |
| `Add(id, count)` | 添加物品。默认数量为 1。 |
| `Remove(id, count)` | 移除物品。成功时返回 `true`。默认数量为 1。 |

物品栏还为 [GDItem](items.md) 对象提供 `HasItemByItem(item)`、`CheckCountByItem(item)`、`AddByItem(item, count)` 和 `RemoveByItem(item, count)`。

### GDModRegistryService

| 方法 | 说明 |
| --- | --- |
| `IsLoaded(modId)` | 检查模组是否已加载。 |
| `GetOrderedModIds()` | 按加载顺序返回模组 ID。 |

## 完整动作示例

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
