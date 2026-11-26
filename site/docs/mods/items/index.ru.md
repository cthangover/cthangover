# Предметы и рецепты

Мод `items_base` загружает определения предметов и рецептов и предоставляет инвентарь. Идентификатор определения связывает JSON, сценарии и сохранения. В инвентаре может быть несколько отдельных стопок одного предмета.

## Определения предметов

Поместите определения в массив `Items` файла с `Kind: item`. В примере — паёк и волчье мясо из `mods/cthangover_game/items/food/`.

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

| Поле | Назначение |
|---|---|
| `Id` | Уникальный ID определения предмета. |
| `Name`, `Description` | Ключи названия и описания. Добавьте переводы в файлы `locale/` мода. |
| `Cost`, `Sprite` | Базовая цена и ID иконки из группы текстур `items`. |
| `ItemType` | Флаги через запятую. Доступны `Quest`, `Used`, `TargetUsed`, `Food`, `Resource`, `Recipe` и `CantDrop`. Их можно сочетать, как в примере. |
| `ItemAction` | ID действия при использовании. Пустое значение или `"null"` оставляет предмет без такого действия. |

Дополнительные поля JSON попадают в `Item.Properties`. Простые значения сохраняются, а массивы и объекты записываются как JSON-текст. Другие моды могут читать эти свойства. Например, `equipment` читает `Equip` и `Traits`, а инвентарь учитывает размер предмета при размещении.

## Действия при использовании

Реализуйте `IItemAction` с `ID`, совпадающим с `ItemAction` в JSON. Для выбора персонажа используйте `ITargetedItemAction`, если он нужен действию. `UseAction` возвращает результат. При `false` предмет остаётся в инвентаре.

```csharp
public interface IItemAction
{
    string ID { get; }
    bool UseAction(IItem item);
}
```

`ItemActionConsumer` регистрирует реализации при загрузке сборки и удаляет при выгрузке. Для одного ID побеждает первая регистрация. Скрипт GDScript может объявить `get_item_action_id()` и `use(item)`, чтобы получить `GDItem`.

## Рецепты и предметы рецептов

Рецепт — сущность `Kind: recipe`. `Type` сейчас принимает `Cooking`, а `Time` задаётся в игровых минутах. Записи `Input` и `Output` указывают ID предмета и количество в `Count`. Этот рецепт взят из `mods/cooking/recipes/cooking.json`.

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

У рецепта может быть отдельный предмет. В `cooking` рецепт из волчьего мяса использует `ItemType: Recipe,Used` и `ItemAction: action/recipe/wolf_meat_to_ration`. При использовании предмета игрок изучает рецепт.

## Инвентарь и варианты раскладки

`IInventory.HasItem(id)` проверяет доступный запас, `TryGet(id)` ищет первую доступную стопку, а `CheckCount(id)` суммирует количество во всех доступных стопках. `Add(id, count)` добавляет весь объём, если инвентарь может его принять. `Remove(id, count)` списывает из нескольких стопок и при неудаче возвращает `false` без изменений. В GDScript используйте `GDInventoryService` с ID или `GDItem`.

Параметр коллекции `inventory.profile` принимает `inventory/grid`, `inventory/slots`, `inventory/list` или ID своего `Kind: inventory_profile`. Поля `Layout`, `Width` и `Height` задают вид и размещение. Готовая сетка имеет размер 10×6. Идентификаторы стопок общие для всех вариантов.

При изменении количества публикуется `inventory_changed` с `item_id`, знаковым `delta` и `new_count` — доступным количеством предмета. Перемещение стопки также может вызвать событие с `delta`, равным нулю.

- [Действия предметов на GDScript](../src/gdscript/items.md)
- [Инструменты разработчика и редактор предметов](../editor_tools/)
- [Характеристики и экипировка](../stats/)
- [Шина событий](../events/)
