# Пользовательские условия

GDScript с методами `get_condition_name()` и `evaluate(flags, args)` регистрируется как разборщик элементарного условия. Такие условия можно использовать в поле `condition:` файлов `.scenario`.

## Простое условие

`scripts/weather_check.gd`

```gdscript
extends RefCounted

func get_condition_name():
    return "gds.is_rain"

func evaluate(flags, args):
    return flags.get("weather", "") == "rain"
```

Пример использования

```scenario
scene: town_entry
priority: 5
condition: gds.is_rain
---
text "It's pouring outside."
end
```

## Условия с аргументами

Аргументы в скобках хранятся в `args` под строковыми индексами `"0"`, `"1"` и так далее.

```gdscript
extends RefCounted

func get_condition_name():
    return "gds.flag_equals"

func evaluate(flags, args):
    var expected = args.get("0", "")
    if expected == "":
        return false
    return flags.get("custom_flag", "") == expected
```

```scenario
condition: gds.flag_equals("victory")
```

## Параметры условия

| Параметр | Тип | Описание |
| --- | --- | --- |
| `flags` | `Dictionary` | Словарь флагов сцены (строка → строка). Его заполняют команды `set` и код действий. |
| `args` | `Dictionary` | Позиционные аргументы (строковый индекс → строковое значение). Без скобок словарь пуст. |
