# Сценарии и DSL

Файл `.scenario` содержит команды диалога, выбора и игровых действий. Для автоматического запуска при входе в сцену добавьте заголовок с метаданными и разделитель `---`. Скрипт, который напрямую запускает интерактивный объект или RPG-событие, может обойтись без заголовка.

## Структура файла

```scenario
scene: target_scene_name
priority: 10
condition: QuestId.hasTag("tag_name")
save_allowed: true
is_one_run: false
light_use_time: true
---
# Script body starts after ---
background "path/to/bg"
text "- Hello, traveller." key=locale_key first=marao/smile
select "[What do you do?]" key=choice_key
option "Ask about the town" key=opt_1 -> :town
option "Leave" key=opt_2 -> :exit

:town
text "- The town is just down the road." key=town/directions
end

:exit
switch_scene home_outside
end
```

## Метаданные перед `---`

| Поле | Тип | По умолчанию | Значение |
| --- | --- | --- | --- |
| `scene` | `string` | — | ID целевой сцены. Нужен для регистрации файла как события сцены. |
| `channel` | `string` | `dialog` | `dialog` работает в основной очереди сцены. `ambient` выполняет `npc_barks_base`. См. [Фоновые сценарии NPC](background.md). |
| `priority` | `int` | `0` | Меньшие значения выполняются раньше. В очередь могут попасть все подходящие сценарии. |
| `after` | `string` | — | ID события, которое должно выполняться раньше текущего. |
| `condition` | `expression` | — | Запуск при истинном выражении. См. [Условия](dsl/conditions/). |
| `save_allowed` | `bool` | `false` | `save_allowed: true` разрешает сохранение для сцены. Текущий резолвер включает разрешение при любом корректном логическом значении, поэтому уберите поле, если этот сценарий не должен выдавать разрешение. |
| `is_one_run` | `bool` | `false` | После завершения одноразового сценария его ID записывается в историю. При повторном входе этот ID пропускается. |
| `light_use_time` | `bool` | — | Включает или отключает освещение по игровому времени. Если поле пропущено, сохраняется текущее состояние освещения. |

## Примеры из игры

### Обычная кухня

```scenario
scene: home_kitchen
priority: 10
---
light_set [{"x":0.6731463,"y":0.4611617,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.13467516,"y":0.3151215,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### Кухня с модом Cooking

```scenario
scene: home_kitchen
priority: 5
---
light_set [{"x":0.43052286,"y":0.5760054,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.103702,"y":0.26946074,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit
option "Cook" key=rooms/kitchen/opt_cook -> :cook

:exit
switch_scene home_vestibule
end

:cook
action toggle_cooking_workbench
end
```

Сценарий приготовления еды с приоритетом 5 попадает в очередь перед исходным с приоритетом 10. Выбор «Выйти» переводит в прихожую и очищает очередь кухни. Если скрипт закончится без перехода, может запуститься следующее событие.

### Спальня с разрешением на сохранение

```scenario
scene: home_bedroom
save_allowed: true
priority: 10
---
select "Your bedroom. You can rest here." key=rooms/bedroom/prompt
option "Leave" key=rooms/bedroom/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### Одноразовое интерактивное событие

Этот пример взят из тестового набора `interactives` мода `interactive_base`.

```scenario
scene: interactives_test
priority: 10
is_one_run: true
---
interactive_add kitchen_lamp
end
```

После завершения сценарий с лампой пропускается при следующих посещениях.

## Добавление и замена сценария

ID сценария — имя файла без `.scenario`, независимо от вложенной папки. Этот ID используют история выполнения, `after:` и редактор сценариев.

Чтобы добавить событие, выберите уникальное имя вроде `my_novel_town_shop` и укажите ID сцены в `scene:`. Можно указать сцену другого мода.

Для замены используйте то же имя файла и добавьте исходный мод в `depends`. Зависимости загружаются первыми. Побеждает последнее описание с данным ID, даже если оно указывает другую сцену. Атлас ресурсов отмечает конфликты между поставщиками без зависимости.

## Как собирается очередь

В канале `dialog` движок собирает сценарии сцены и классы `[SceneEvent]`, упорядочивает по `priority` и ставит каждую зависимость `after:` перед ссылающимся на неё событием. Завершённые одноразовые события и кандидаты с невыполненными условиями пропускаются. Остальные события попадают в очередь по порядку. См. [Сцены](../).
