# Жизненный цикл мода

GDScript с `on_mod_loaded(modId)` или `on_mod_resources_ready()` регистрируется как инициализатор мода. Ядро вызывает реализованные обработчики.

```gdscript
extends RefCounted

func on_mod_loaded(mod_id):
    print("[MY_MOD] on_mod_loaded: " + mod_id)

func on_mod_resources_ready():
    print("[MY_MOD] All mod resources are ready")
```

| Обработчик | Когда вызывается |
|---|---|
| `on_mod_loaded(modId)` | При регистрации получает ID, уже известные реестру инициализаторов. Поздняя регистрация сборок C# тоже вызывает этот обработчик у зарегистрированных инициализаторов. |
| `on_mod_resources_ready()` | Вызывается после загрузки ресурсов, в том числе при перезагрузке. Выборочная перезагрузка уведомляет затронутые инициализаторы. |

## Подписка на события (`on_mod_event_*`)

Для каждого метода, начинающегося с `on_mod_event_`, ядро подписывает объект GDScript на строковое событие. Ключ — часть имени после префикса.

```gdscript
# scripts/quest_watcher.gd
func on_mod_event_quest_status_changed(data: Dictionary) -> void:
    if data.quest_id == "main_quest" and str(data.get("new_status", "")).to_lower() == "end":
        print("Quest completed!")

func on_mod_event_battle_ended(data: Dictionary) -> void:
    if data.result == "victory":
        heal_party()
```

Метод получает `Dictionary`. Ключи в `snake_case` соответствуют свойствам типизированного события C#. Список событий и полей см. на странице [События](../../events/).

## Публикация событий из сценария

Действие сценария может опубликовать событие через `ctx.PublishEvent()`.

```gdscript
func get_name() -> String:
    return "cooking.meal_cooked"

func run(ctx) -> void:
    ctx.PublishEvent("cooking_meal_ready", {
        "dish": ctx.GetParam("dish"),
        "quality": ctx.GetParam("quality")
    })
```

Другие моды на C# или GDScript могут подписаться на строковый ключ. Полный API описан на странице [События](../../events/).
