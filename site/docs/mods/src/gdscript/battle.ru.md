# Исполнители боевых действий

GDScript с `get_action_id()` и `execute(action, user, target)` регистрируется как исполнитель. ID должен совпадать с `ActionCharacter.ID` в данных персонажа.

`ModGDScriptLoader` передаёт объекты через `GDScriptHookRegistry`. Обработчик `TurnBattleGDScriptHook` требует оба метода и непустой ID. Он добавляет адаптер `GDBattleActionExecutor` в общий `ActionExecutorHub`. Результат проверяется при выполнении.

## Контракт исполнителя

Все три аргумента — словари Godot со снимками действия и обоих персонажей.

```gdscript
extends RefCounted

func get_action_id():
    return "my.custom_attack"

func execute(action, user, target):
    var damage = user["attack_value"] * 2 - target["defence_value"]
    if damage < 1:
        damage = 1

    return {
        "target_damage": damage,
        "target_defence": target["defence_value"],
        "result": true,
    }
```

## Параметры

| Параметр | Тип | Значение |
| --- | --- | --- |
| `action` | `Dictionary` | Описание `ActionCharacter` с `id`, `name`, `description`, `type` и `properties` |
| `user` | `Dictionary` | Персонаж, выполняющий действие |
| `target` | `Dictionary` | Цель действия |

## Поля действия

| Поле | Тип |
| --- | --- |
| `id` | `String` |
| `name` | `String` |
| `description` | `String` |
| `type` | `int` |
| `properties` | `Dictionary` / Строковые свойства из `PropertyData` |

## Поля персонажа

| Поле | Тип | Значение |
| --- | --- | --- |
| `id` | `String` | Идентификатор |
| `name` | `String` | Отображаемое имя |
| `level` | `int` | Текущий уровень |
| `exp` | `int` | Опыт |
| `recruitment_chance` | `int` | Шанс найма (0–100) |
| `health_value` / `health_max` | `int` | Текущее и базовое здоровье |
| `defence_value` / `defence_max` | `int` | Текущая и базовая защита |
| `attack_value` / `attack_max` | `int` | Текущая и базовая атака |
| `point_value` / `point_max` | `int` | Текущие и базовые очки действия |
| `properties` | `Dictionary` | Строковые свойства, например `Speed` и `StunImmune` |

## Возвращаемое значение

`execute` должен вернуть `Dictionary`. Числовые поля по умолчанию равны нулю, `result` — `true`. Поэтому можно указать только изменившиеся значения.

| Ключ | Тип | Значение |
| --- | --- | --- |
| `source_damage` | `int` | Значение урона для инициатора |
| `source_defence` | `int` | Изменение защиты инициатора |
| `target_damage` | `int` | Урон цели |
| `target_defence` | `int` | Изменение защиты цели |
| `result` | `bool` | Успех действия. По умолчанию `true` |

Если возвращён не словарь, адаптер возвращает `Result = false`.
