# 物品动作

同时定义 `get_item_action_id()` 和 `use(item)` 的 GDScript 会注册为物品动作。该 ID 必须与物品 JSON 中的 `ItemAction` 字段匹配。

`use(item)` 接收 `GDItem` 快照。动作成功时返回 `true`。返回 `false` 时不消耗物品。

```gdscript
extends RefCounted

func get_item_action_id():
    return "my.heal_potion"

func use(item):
    print("[ITEM] Using: " + item.Name + " (id=" + item.Id + ")")
    # Perform healing logic here
    return true
```

## GDItem 字段

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| `Id` | `string` | 物品 ID |
| `Name` | `string` | 显示名称 |
| `Description` | `string` | 提示文本 |
| `Cost` | `int` | 购买价格 |
| `ItemType` | `int` | 物品类别标志 |
