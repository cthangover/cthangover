# Пошаговые бои

Мод `turn_battle_base` предоставляет сцену боя, эффекты состояния, награды и точки расширения. Правила боя задаёт отдельное ядро. Cthangover выбирает `card_battle`, а RPG Plus — `ff_battle` через настройку коллекции `battle.core`.

## Запуск боя

Чтобы явно выбрать загруженное ядро, вызовите `battle.set_core` перед `battle.init`. Регистр ID важен. Без явного выбора реестр использует `battle.core`, затем первое зарегистрированное ядро. Задайте фон до инициализации, если хотите использовать его в бою. `scene` — сцена возврата, `enemies` — ID персонажей через запятую.

```scenario
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_1
switch_scene Battle
end
```

`battle.init` сохраняет запрос `BattleData`. `switch_scene Battle` загружает `scenes/battle/battle.tscn`, которая вызывает `Init` и `Start` ядра. `quest_id` и `new_tag` необязательны. Интеграция квестов добавляет тег после победы. На RPG-карте команда `rpg.battle` сама запускает переход и запоминает клетку возврата.

## Боевые ядра и действия

Мод на C# с зависимостью от `turn_battle_base` может реализовать `IBattleCore`. Обработчик сборок регистрирует его по `Id`. `Init(playerChars, enemyChars, ctx)` готовит бой, `Start()` запускает боевой цикл, а `ActionProvider` предоставляет обработчики для этого ядра.

`IBattleContext` предоставляет `RootNode`, `ApplyDamage`, `ScheduleAnimation`, `EndTurn` и `EndBattle`. Общая реализация урона применяет `max(0, rawDamage - defence)`. Ядро может задать свои ходы и анимации. Очередь эффектов персонажа возвращает `StatusEffectService.Of(character)`.

`IActionExecutor.ActionId` совпадает с ID действия. `ActionExecutorHub` сначала проверяет обработчики активного ядра, затем общий реестр. `Execute(action, user, target)` возвращает `ChangedAttributes` с изменениями и результатом. При отсутствии обработчика результатом будет `Result = false`. Для глобального обработчика на GDScript объявите `get_action_id()` и `execute(action, user, target)`.

## Награды за победу

Реализации `IWingroundListener` регистрирует `WingroundListenerConsumer`. Экран победы передаёт общий `WingroundContext` в `OnBeforeExpAward` до начисления опыта, в `OnAfterLootGenerated` до выдачи добычи и в `OnBeforeShow` до показа отчёта. Меняйте `PlayerExpGained` или `GeneratedLoot` на соответствующем этапе. `DefeatedEnemies` и `BattleData` дают сведения о бое. Ошибки отдельного обработчика пишутся в журнал.

Слушатель на GDScript объявляет `get_winground_listener_id()` и может предоставить `on_winground_before_exp`, `on_winground_after_loot` или `on_winground_before_show`. Мост передаёт словарь. Изменения `exp_gained` и `generated_loot` применяются к данным боя, а `defeated_enemies` передаётся снимком.

```gdscript
extends RefCounted

func get_winground_listener_id() -> String:
    return "my_mod.double_exp"

func on_winground_before_exp(ctx) -> void:
    for id in ctx["exp_gained"]:
        ctx["exp_gained"][id] *= 2
```

## Отображение и бои на карте

Кнопки x1, x4 и x8 меняют `Engine.TimeScale` и сохраняют выбранную скорость боя. После выхода из боя игра возвращается к x1. Ядро может поставить `IBattleAnimation` в очередь, проиграть её через `IBattleAnimationPlayer` из `AnimationRegistry` и продолжить после обратного вызова.

Для пошаговых встреч на текущей двумерной карте в `map_battle` есть `action map_battle.start id=<encounter>`. Команда использует встречу, заданную на этой карте. В тестовом примере используется `map_battle_practice`.

- [Эффекты состояния](../status_effects/)
- [Боевые формулы](../stats/)
- [RPG-карты и встречи](../rpg/)
- [Расширения боя на GDScript](../src/gdscript/battle.md)
