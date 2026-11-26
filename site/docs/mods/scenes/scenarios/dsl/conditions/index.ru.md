# Общие условия сценариев

`condition:` определяет, может ли запуститься сценарий. Тот же синтаксис разбирают `when`, `option … if=`, состояния объектов RPG и события карты. Пустое условие выполняется. Ошибка синтаксиса записывается в журнал и даёт `false`.

## Проверки заданий

Условия заданий предоставляет `quests_base`. Указывайте точный ID задания и написание свойства. Если задания нет, проверка возвращает `false`.

| Выражение | Значение |
| --- | --- |
| `QuestId.hasTag("tag")` | У задания есть тег. |
| `QuestId.notHasTag("tag")` | Задание существует и не имеет тега. |
| `QuestId.IsActive` | Состояние задания — `Progress`. |
| `QuestId.Status <op> N` | Сравнение числового состояния. `NotStarted` = 0, `Progress` = 1, `End` = 2. |
| `QuestId.DataStatus <op> N` | Сравнение числового счётчика прогресса. |

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks
```

Сценарий Мураками ниже подходит после боя с волком и до получения тега победы над боссом. Он попадает в очередь вместе с другими подходящими событиями. `priority` задаёт порядок, а `after:` ставит зависимости раньше. См. [Сценарии](../../).

## Сюжетные флаги

Задавайте флаг через `flag door open` или `ScenarioCondition.SetFlag`. Флаги сохраняются и сбрасываются в новой игре. `set` и `cset` создают отдельные переменные диалога. См. [Выражения](../../expressions.md).

```scenario
condition: door_unlocked == "true"
condition: counter >= 3
condition: self.done == 1
```

Если обе стороны читаются как целые числа, работают все операторы сравнения. Для остальных значений доступны точные `==` и `!=`. Если флага нет, `!=` даёт `true`, остальные сравнения — `false`.

`self.done` читает флаг `done` активного экземпляра. Для события карты область — `<map>/<local_id>`, ключ хранения — `<scope>:done`. В фоновом сценарии область задаёт опорная роль. `self.` вне области считается ошибкой. См. [События RPG](../../../../rpg/events.md) и [Фоновые сценарии](../../background.md).

## Сочетание условий

Сравнения используют `==`, `!=`, `>`, `>=`, `<` и `<=`. `true` и `false` — готовые логические выражения. От большего приоритета к меньшему идут `!` (отрицание), `&&` (оба условия) и `||` (хотя бы одно). Скобки меняют группировку.

```scenario
condition: !AwakeningQuest.hasTag("tutorial_done") && (AwakeningQuest.hasTag("woke_up") || AwakeningQuest.hasTag("in_alley"))
condition: AwakeningQuest.Status >= 2
condition: MainQuest.DataStatus >= 10
condition: AwakeningQuest.hasTag("met_marao") && boss_battle == "done"
```

## Условия модов

| Выражение | Мод и назначение |
| --- | --- |
| `item('money/coin') >= 5` | `items_base` считает предметы в инвентаре. |
| `stat(cha) >= 5`, `stat('hero', cha) >= 5` | `stats_base` читает характеристику игрока или указанного персонажа. |
| `level() >= 2`, `level('hero') >= 2` | `stats_base` проверяет уровень. |
| `archetype(warrior)`, `archetype('hero', warrior)` | `stats_base` проверяет класс. |
| `equipped('classic/iron_sword')` | `equipment` проверяет надетый предмет. Необязательный первый аргумент выбирает персонажа. |
| `near("guard", "player", 4)`, `can_hear("guard", "source")` | `npc_barks_base` проверяет расстояние или слышимость по ролям фонового сценария. |

Скрипт с `get_condition_name()` и `evaluate(flags, args)` регистрирует своё имя, например `gds.is_rain`. Такие условия проверяются раньше общего парсера заданий. Аргументы доступны по строковым индексам. См. [Условия GDScript](../../../../src/gdscript/conditions.md).
