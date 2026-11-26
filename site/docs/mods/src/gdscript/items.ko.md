# 아이템 동작

`get_item_action_id()`와 `use(item)`을 갖춘 GDScript는 아이템 동작으로 등록됩니다. ID는 아이템 JSON의 `ItemAction` 필드와 일치해야 합니다.

`use(item)`은 `GDItem` 스냅샷을 받습니다. 동작이 성공하면 `true`를 반환합니다. `false`를 반환하면 아이템을 소모하지 않습니다.

```gdscript
extends RefCounted

func get_item_action_id():
    return "my.heal_potion"

func use(item):
    print("[ITEM] Using: " + item.Name + " (id=" + item.Id + ")")
    # Perform healing logic here
    return true
```

## GDItem 필드

| 필드 | 형식 | 설명 |
| --- | --- | --- |
| `Id` | `string` | 아이템 ID |
| `Name` | `string` | 표시 이름 |
| `Description` | `string` | 도움말 텍스트 |
| `Cost` | `int` | 구매 가격 |
| `ItemType` | `int` | 아이템 분류 플래그 |
