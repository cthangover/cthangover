# 物品与配方

`items_base` 加载物品和配方定义并提供背包。定义 ID 连接 JSON、脚本与存档。同一种物品可以在背包内有多个独立堆叠。

## 物品定义

在 `Kind: item` JSON 文件的 `Items` 数组内填写定义。示例是 `mods/cthangover_game/items/food/` 中的口粮和狼肉。

```json
{
  "Kind": "item",
  "Items": [
    {
      "Id": "food/ration",
      "Name": "items/food/ration/name",
      "Description": "items/food/ration/desc",
      "Cost": 5,
      "Sprite": "food/ration",
      "ItemType": "Food",
      "ItemAction": "null"
    },
    {
      "Id": "food/wolf_meat",
      "Name": "items/food/wolf_meat/name",
      "Description": "items/food/wolf_meat/desc",
      "Cost": 1,
      "Sprite": "food/wolf_meat",
      "ItemType": "Resource,Food",
      "ItemAction": "null"
    }
  ]
}
```

| 字段 | 用途 |
|---|---|
| `Id` | 物品定义的唯一 ID。 |
| `Name`, `Description` | 名称和描述的本地化键。请在模组的 `locale/` 文件中提供翻译。 |
| `Cost`, `Sprite` | 基础价格和 `items` 纹理组中的图标 ID。 |
| `ItemType` | 逗号分隔的标志。`Quest`、`Used`、`TargetUsed`、`Food`、`Resource`、`Recipe`、`CantDrop` 可以组合使用。 |
| `ItemAction` | 使用动作 ID。空值或 `"null"` 表示该物品没有使用动作。 |

额外的 JSON 字段放入 `Item.Properties`。标量保持原值，数组和对象保留为 JSON 文本。其他模组可以读取这些属性。例如 `equipment` 读取 `Equip` 和 `Traits`，背包在放置物品时读取尺寸数据。

## 使用动作

实现 `IItemAction`，并使 `ID` 与 JSON 中的 `ItemAction` 一致。需要选择目标角色时，可以实现 `ITargetedItemAction`。`UseAction` 返回是否成功。返回 `false` 会保留背包中的物品。

```csharp
public interface IItemAction
{
    string ID { get; }
    bool UseAction(IItem item);
}
```

`ItemActionConsumer` 在模组程序集加载时注册实现，在卸载时移除。相同 ID 采用最先注册的实现。GDScript 可提供 `get_item_action_id()` 和 `use(item)` 来接收 `GDItem`。

## 配方与配方物品

配方是 `Kind: recipe` 实体。`Type` 目前支持 `Cooking`，`Time` 以游戏内分钟计。`Input` 和 `Output` 使用物品 `Id` 和数量 `Count`。示例来自 `mods/cooking/recipes/cooking.json`。

```json
{
  "Kind": "recipe",
  "Items": [
    {
      "Id": "recipe/wolf_meat_to_ration",
      "Name": "recipe/wolf_meat_to_ration/name",
      "Description": "recipe/wolf_meat_to_ration/desc",
      "Type": "Cooking",
      "Time": 15,
      "Input": [
        {
          "Id": "food/wolf_meat",
          "Count": 1
        },
        {
          "Id": "resource/branches",
          "Count": 2
        }
      ],
      "Output": [
        {
          "Id": "food/ration",
          "Count": 1
        }
      ]
    }
  ]
}
```

配方可以有单独的背包物品。`cooking` 中的狼肉配方物品使用 `ItemType: Recipe,Used` 和 `ItemAction: action/recipe/wolf_meat_to_ration`。使用物品即可学会配方。

## 背包与布局

`IInventory.HasItem(id)` 检查可用物品，`TryGet(id)` 查找首个可用堆叠，`CheckCount(id)` 汇总各可用堆叠中的数量。`Add(id, count)` 在可接收时加入完整数量。`Remove(id, count)` 可以跨堆叠消耗，事务失败时返回 `false` 并保留数量。GDScript 通过 `GDInventoryService` 使用 ID 或 `GDItem`。

合集的 `inventory.profile` 可设为 `inventory/grid`、`inventory/slots`、`inventory/list` 或自定义 `Kind: inventory_profile` 的 ID。`Layout`、`Width`、`Height` 决定显示和空间分配。内置网格为 10×6。各种布局共享同一组堆叠标识。

数量变化会发布 `inventory_changed`，包含 `item_id`、带符号的 `delta` 和当前可用总量 `new_count`。改变摆放位置也可能以 `delta` 为零发布此事件。

- [GDScript 物品动作](../src/gdscript/items.md)
- [开发工具与物品编辑器](../editor_tools/)
- [属性和装备](../stats/)
- [事件总线](../events/)
