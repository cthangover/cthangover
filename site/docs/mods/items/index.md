# Items and recipes

`items_base` loads item and recipe definitions and provides the inventory. A definition ID links JSON, scripts and saves. The inventory can hold several separate stacks of the same item.

## Item definitions

Put definitions in the `Items` array of a JSON file with `Kind: item`. These examples are the ration and wolf meat in `mods/cthangover_game/items/food/`.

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

| Field | Purpose |
|---|---|
| `Id` | Unique ID of the item definition. |
| `Name`, `Description` | Locale keys for the name and description. Translate them in the mod’s `locale/` files. |
| `Cost`, `Sprite` | Base price and the icon ID from the `items` texture group. |
| `ItemType` | Comma-separated flags. Choose `Quest`, `Used`, `TargetUsed`, `Food`, `Resource`, `Recipe`, `CantDrop`, or combine them as in the example. |
| `ItemAction` | ID of a use action. An empty value or `"null"` gives the item no use action. |

Additional JSON fields go into `Item.Properties`. Scalars remain values and arrays or objects are stored as JSON text. Other mods can consume these properties. For example, `equipment` reads `Equip` and `Traits` and the inventory uses item size metadata for placement.

## Use actions

Implement `IItemAction` with an `ID` that matches the JSON `ItemAction`. For character targeting, implement `ITargetedItemAction` as appropriate. `UseAction` returns success. A `false` result leaves the item in the inventory.

```csharp
public interface IItemAction
{
    string ID { get; }
    bool UseAction(IItem item);
}
```

`ItemActionConsumer` registers implementations when a mod assembly loads and removes them when it unloads. The first registration for an ID wins. A GDScript can provide `get_item_action_id()` and `use(item)` to receive a `GDItem`.

## Recipes and recipe items

A recipe is a `Kind: recipe` entity. `Type` currently supports `Cooking` and `Time` is in in-game minutes. `Input` and `Output` entries refer to item definitions by `Id` and specify `Count`. This recipe comes from `mods/cooking/recipes/cooking.json`.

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

A recipe can have a separate inventory item. In `cooking`, the wolf-meat recipe item uses `ItemType: Recipe,Used` and `ItemAction: action/recipe/wolf_meat_to_ration`. Using that item teaches the recipe.

## Inventory and layouts

`IInventory.HasItem(id)` checks available stock, `TryGet(id)` finds the first available stack, and `CheckCount(id)` sums across accessible stacks. `Add(id, count)` adds the full amount if accepted. `Remove(id, count)` consumes across stacks and returns `false` without changing stock if the transaction fails. GDScript uses `GDInventoryService` by ID or `GDItem`.

Set `inventory.profile` in the collection to `inventory/grid`, `inventory/slots`, `inventory/list`, or an ID of your own `Kind: inventory_profile`. `Layout`, `Width` and `Height` configure how the bag displays and allocates space. The included grid is 10×6. All layouts share the same stack identities.

Count changes publish `inventory_changed` with `item_id`, signed `delta`, and `new_count`, the accessible count for the item. Placement updates can also publish this event with `delta` set to zero.

- [GDScript item actions](../src/gdscript/items.md)
- [Developer tools and the Items editor](../editor_tools/)
- [Stats and equipment](../stats/)
- [Event bus](../events/)
