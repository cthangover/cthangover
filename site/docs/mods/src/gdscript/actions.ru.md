# Действия сценария

Реализуйте `get_name()` и `run(ctx)` в скрипте, выбранном через `gd_sources`. Загрузчик зарегистрирует действие под непустым именем, которое возвращает скрипт. При вызове из сценария `run(ctx)` получает `GDActionContext`.

## Простое действие

Сохраните скрипт как `scripts/greet.gd`.

```gdscript
extends RefCounted

func get_name():
    return "my.hello"

func run(ctx):
    ctx.Log("EVENT", "Hello from GDScript!")
```

Вызовите его из файла `.scenario`.

```scenario
action my.hello
```

## Действие с параметрами

```gdscript
extends RefCounted

func get_name():
    return "my.announce"

func run(ctx):
    var name = ctx.GetParam("name")
    var count = ctx.GetParam("count")
    if not name:
        name = "Unknown"
    if not count:
        count = "1"
    ctx.Log("EVENT", "Announcing: " + name + " x" + count)
```

```scenario
action my.announce name=Marao count=3
```

## Контекст действия

| Член | Тип | Описание |
| --- | --- | --- |
| `GetParam(name)` | `string` | Прочитать переменную сценария, в том числе параметр `key=value`. Считайте отсутствующее или пустое значение незаданным. |
| `Log(category, msg)` | `void` | Записать отладочное сообщение. |
| `LogWarning(category, msg)` | `void` | Записать предупреждение. |
| `Quests` | `GDQuestService` | Проверять задания и обновлять их состояние, прогресс и теги. |
| `Character` | `GDCharacterService` | Менять состав отряда и открывать навыки. |
| `Lighting` | `GDLightingService` | Управлять освещением и учётом игрового времени. |
| `Scene` | `GDSceneNodeService` | Создавать и удалять узлы сцены. |
| `Inventory` | `GDInventoryService` | Проверять и изменять инвентарь. |
| `ModRegistry` | `GDModRegistryService` | Получать сведения о загруженных модах. |
| `PublishEvent(key, data)` | `void` | Отправить событие в общую шину. См. [События](../../events/). |

## Методы сервисов

### GDQuestService

| Метод | Описание |
| --- | --- |
| `Exists(id)` | Проверить, зарегистрировано ли задание. |
| `SetStatus(id, status)` | Задать состояние задания, например `"Progress"` или `"End"`. |
| `SetDataStatus(id, level)` | Установить числовое значение прогресса. |
| `AddTag(id, tag)` | Добавить тег для условий сценария. |
| `RemoveTag(id, tag)` | Удалить тег. |
| `SendNotification(id)` | Показать уведомление об обновлении задания. |

```gdscript
func run(ctx):
    var qid = ctx.GetParam("quest_id")
    if ctx.Quests.Exists(qid):
        ctx.Quests.SetStatus(qid, "Progress")
        ctx.Quests.AddTag(qid, "started_by_gd")
        ctx.Quests.SendNotification(qid)
```

### GDCharacterService

| Метод | Описание |
| --- | --- |
| `AddToParty(type)` | Добавить персонажа в отряд игрока. |
| `SendNotification(type)` | Показать уведомление о новом участнике отряда. |
| `AddSkill(id)` | Открыть навык по ID. |

### GDLightingService

| Метод | Описание |
| --- | --- |
| `ClearDepthMap()` | Сбросить карты глубины и альбедо для освещения. |
| `SetUseTime(useTime)` | Включить или выключить освещение по времени суток. |

### GDSceneNodeService

| Метод | Описание |
| --- | --- |
| `Instantiate(scenePath, nodeName)` | Загрузить PackedScene и добавить именованный узел в дерево сцены. |
| `Remove(nodeName)` | Удалить и освободить именованный узел. |

### GDInventoryService

| Метод | Описание |
| --- | --- |
| `HasItem(id)` | Проверить, есть ли предмет в инвентаре. |
| `CheckCount(id)` | Вернуть суммарное количество предметов во всех слотах. |
| `Add(id, count)` | Добавить предметы. По умолчанию добавляется один. |
| `Remove(id, count)` | Удалить предметы. При успехе возвращает `true`. По умолчанию удаляется один. |

Для объектов [GDItem](items.md) доступны также `HasItemByItem(item)`, `CheckCountByItem(item)`, `AddByItem(item, count)` и `RemoveByItem(item, count)`.

### GDModRegistryService

| Метод | Описание |
| --- | --- |
| `IsLoaded(modId)` | Проверить, загружен ли мод. |
| `GetOrderedModIds()` | Вернуть ID модов в порядке загрузки. |

## Полный пример действия

```gdscript
extends RefCounted

func get_name():
    return "my.quest_and_char"

func run(ctx):
    var quest = ctx.GetParam("quest_id")
    var hero = ctx.GetParam("hero")

    ctx.Quests.SetStatus(quest, "Progress")
    ctx.Quests.AddTag(quest, "gds_managed")
    ctx.Quests.SendNotification(quest)

    ctx.Character.AddToParty(hero)
    ctx.Character.SendNotification(hero)

    if ctx.ModRegistry.IsLoaded("cthangover_game"):
        ctx.Log("EVENT", "cthangover_game is loaded")
```
