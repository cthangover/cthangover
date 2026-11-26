# Действия сценария

`action` вызывает механику игры из сценария. Действия предоставляют ядро и моды активной коллекции. C#-действия реализуют `IScenarioAction`, а GDScript — `get_name()` и `run(ctx)`.

## Вызов действия

```scenario
action namespace.action_name param1=value1 param2=value2
```

Пишите `key=value` без пробелов вокруг `=`. Команда кладёт именованные аргументы в переменные диалога, которые `GetParam` читает в действии. DSL резервирует `name` и `key`. Если действие ждёт такой параметр, задайте переменную отдельным `set`. Отсутствующее действие или исключение записывается в журнал, а сценарий продолжается.

## Подготовка боя

```scenario
background "town/meetingmurakami/00031-3535505844"
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

Эти действия предоставляет `turn_battle_base`. Сначала задайте фон. `battle.set_core` выбирает подключённое боевое ядро по ID с учётом регистра, например `card_battle` или `ff_battle`. `battle.init` готовит встречу, а `switch_scene Battle` открывает бой. `scene` — место возврата, `enemies` — список ID противников через запятую.

`quest_id` и `new_tag` необязательны. Если загружена интеграция заданий, тег добавляется к заданию при победе.

## Частые действия

| Действие | Переменные диалога | Назначение |
| --- | --- | --- |
| `party.add` | `id` | Добавить персонажа из шаблона в отряд. |
| `character.send_notification` | `type` | Показать уведомление о новом участнике отряда. |
| `character.add_skill` | `skill_id` | Выдать навык и, если указан `GrantsAction`, добавить карту в запас действий. |
| `quest.set_status` | `quest_id`, `status` | Задать состояние задания. Используйте `NotStarted`, `Progress` или `End`. Регистр не важен. |
| `quest.set_data_status` | `quest_id`, `level` | Задать числовой прогресс задания. |
| `quest.add_tag` | `quest_id`, `tag` | Добавить тег задания. |
| `quest.remove_tag` | `quest_id`, `tag` | Удалить тег задания. |
| `quest.send_notification` | `quest_id` | Показать уведомление об обновлении задания. |
| `scene.instantiate` | `path`, `name` | Создать именованный узел из Godot `PackedScene`. |
| `scene.remove_object` | `name` | Удалить именованный узел. |
| `ui.toggle_panel` | `name` | Переключить `Control` по имени или запись `ui` манифеста по ID. См. пример Cooking ниже. |
| `lighting.clear_map` | — | Очистить карты глубины и альбедо для освещения. |
| `map.open_zone` / `map.close_zone` | `zone_id` | Разрешить или запретить переход в зону карты мира. |
| `map.show_zone` / `map.hide_zone` | `zone_id` | Показать или скрыть зону карты мира. Изменения зон сохраняются. |

```scenario
set name cooking_workbench
action ui.toggle_panel
```

В Cooking для верстака также предусмотрено `action toggle_cooking_workbench`. Все схемы перечислены в [справочнике параметров действий](catalog.md).

## Своё действие

Обработчик загрузки сборок регистрирует C#-действия автоматически. Для явной интеграции можно вызвать `ScenarioActionFactory.Instance.RegisterAssembly(assembly, modId)`. При одинаковом имени побеждает мод, который идёт позже в вычисленном порядке загрузки, даже если GDScript-действие более раннего мода зарегистрировалось позднее. Для новых имён используйте префикс мода.

`IActionContext` даёт доступ к игровым сервисам и журналу. `GetParam` возвращает строку, поэтому числа нужно разобрать, а отсутствующие значения обработать. Укажите C#-исходники в `manifest.json`. Для скриптов используйте `gd_sources` и см. [Контекст действия GDScript](../../../src/gdscript/actions.md).

```csharp
using Cthangover.Core.Actions;

public class TreasureAction : IScenarioAction
{
    public string Name => "my_mod.treasure";

    public void Run(IActionContext ctx)
    {
        var itemId = ctx.GetParam("item");
        if (string.IsNullOrEmpty(itemId) ||
            !int.TryParse(ctx.GetParam("count"), out var count) || count <= 0)
            return;

        ctx.Inventory.Add(itemId, count);
    }
}
```

```scenario
action my_mod.treasure item=food/ration count=5
```
