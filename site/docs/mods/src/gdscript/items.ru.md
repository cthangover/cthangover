# Действия предметов

GDScript с методами `get_item_action_id()` и `use(item)` регистрируется как действие предмета. Идентификатор должен совпадать с полем `ItemAction` в JSON-описании предмета.

`use(item)` получает снимок `GDItem`. Верните `true` при успехе. При `false` предмет останется в инвентаре.

```gdscript
extends RefCounted

func get_item_action_id():
    return "my.heal_potion"

func use(item):
    print("[ITEM] Using: " + item.Name + " (id=" + item.Id + ")")
    # Perform healing logic here
    return true
```

## Поля GDItem

| Поле | Тип | Описание |
| --- | --- | --- |
| `Id` | `string` | Идентификатор предмета |
| `Name` | `string` | Отображаемое имя |
| `Description` | `string` | Текст подсказки |
| `Cost` | `int` | Цена покупки |
| `ItemType` | `int` | Флаги категории предмета |
