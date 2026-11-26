# 아이템과 레시피

`items_base`는 아이템과 레시피 정의를 읽고 인벤토리를 제공합니다. 정의 ID는 JSON, 스크립트와 저장 파일을 연결합니다. 같은 아이템도 여러 스택에 나누어 보관할 수 있습니다.

## 아이템 정의

`Kind: item` JSON 파일의 `Items` 배열에 정의를 넣습니다. 아래는 `mods/cthangover_game/items/food/`에 있는 식량과 늑대 고기입니다.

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

| 필드 | 용도 |
|---|---|
| `Id` | 아이템 정의의 고유 ID입니다. |
| `Name`, `Description` | 이름과 설명에 쓰는 키입니다. 모드의 `locale/`에 번역을 넣습니다. |
| `Cost`, `Sprite` | 기본 가격과 `items` 텍스처 그룹의 아이콘 ID입니다. |
| `ItemType` | 쉼표로 구분한 플래그입니다. `Quest`, `Used`, `TargetUsed`, `Food`, `Resource`, `Recipe`, `CantDrop`을 조합할 수 있습니다. |
| `ItemAction` | 사용 액션 ID입니다. 빈 값 또는 `"null"`이면 사용 액션이 없습니다. |

JSON의 추가 필드는 `Item.Properties`에 들어갑니다. 단일 값은 그대로 유지되며 배열과 객체는 JSON 텍스트가 됩니다. 다른 모드도 이 속성을 읽습니다. 예를 들어 `equipment`는 `Equip`과 `Traits`를 읽고 인벤토리는 배치할 때 아이템 크기를 사용합니다.

## 사용 액션

`IItemAction`의 `ID`를 JSON의 `ItemAction`과 맞춥니다. 캐릭터를 대상으로 정해야 한다면 `ITargetedItemAction`을 구현할 수 있습니다. `UseAction`은 성공 여부를 반환합니다. `false`면 아이템이 인벤토리에 남습니다.

```csharp
public interface IItemAction
{
    string ID { get; }
    bool UseAction(IItem item);
}
```

`ItemActionConsumer`는 모드 어셈블리를 로드할 때 구현을 등록하고 언로드할 때 제거합니다. 같은 ID에는 먼저 등록된 구현을 씁니다. GDScript는 `get_item_action_id()`와 `use(item)`을 제공해 `GDItem`을 받을 수 있습니다.

## 레시피와 레시피 아이템

레시피는 `Kind: recipe` 엔티티입니다. 현재 `Type`은 `Cooking`을 지원하고 `Time`은 게임 내 분 단위입니다. `Input`과 `Output`은 아이템 `Id`와 수량 `Count`를 지정합니다. 예시는 `mods/cooking/recipes/cooking.json`에서 가져왔습니다.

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

레시피에 별도의 인벤토리 아이템을 둘 수 있습니다. `cooking`의 늑대 고기 레시피 아이템은 `ItemType: Recipe,Used`와 `ItemAction: action/recipe/wolf_meat_to_ration`을 사용합니다. 아이템을 사용하면 레시피를 배웁니다.

## 인벤토리와 레이아웃

`IInventory.HasItem(id)`는 사용 가능한 재고를 검사하고 `TryGet(id)`는 첫 스택을 찾으며 `CheckCount(id)`는 사용할 수 있는 전체 스택 수량을 더합니다. `Add(id, count)`는 수용 가능할 때 요청 수량을 전부 추가합니다. `Remove(id, count)`는 여러 스택에서 소비하며 실패하면 재고를 그대로 두고 `false`를 반환합니다. GDScript에서는 ID나 `GDItem`으로 `GDInventoryService`를 사용합니다.

컬렉션의 `inventory.profile`에 `inventory/grid`, `inventory/slots`, `inventory/list` 또는 직접 만든 `Kind: inventory_profile`의 ID를 지정합니다. `Layout`, `Width`, `Height`는 표시와 공간 배치를 정합니다. 기본 제공 격자는 10×6이고 모든 레이아웃이 같은 스택 ID를 공유합니다.

수량 변경은 `item_id`, 증감량 `delta`, 사용 가능한 수량 `new_count`를 담은 `inventory_changed`를 발행합니다. 배치를 바꿀 때도 `delta`를 0으로 이 이벤트를 발행할 수 있습니다.

- [GDScript 아이템 액션](../src/gdscript/items.md)
- [개발 도구와 아이템 편집기](../editor_tools/)
- [능력치와 장비](../stats/)
- [이벤트 버스](../events/)
