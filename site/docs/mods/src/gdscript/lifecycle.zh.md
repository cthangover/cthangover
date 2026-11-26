# 模组生命周期

具有 `on_mod_loaded(modId)` 或 `on_mod_resources_ready()` 的 GDScript 会注册为模组初始化器。内核调用脚本已定义的回调。

```gdscript
extends RefCounted

func on_mod_loaded(mod_id):
    print("[MY_MOD] on_mod_loaded: " + mod_id)

func on_mod_resources_ready():
    print("[MY_MOD] All mod resources are ready")
```

| 回调 | 调用时机 |
|---|---|
| `on_mod_loaded(modId)` | 注册时接收初始化器注册表已知的 ID。此后注册 C# 程序集时，也会通知已注册的初始化器。 |
| `on_mod_resources_ready()` | 资源加载后调用，包括重载之后。选择性重载只通知受影响的初始化器。 |

## 自动订阅事件（`on_mod_event_*`）

内核会扫描 GDScript 对象以查找以 `on_mod_event_` 开头的方法。每个方法订阅以去掉前缀后的名称为键的字符串事件。

```gdscript
# scripts/quest_watcher.gd
func on_mod_event_quest_status_changed(data: Dictionary) -> void:
    if data.quest_id == "main_quest" and str(data.get("new_status", "")).to_lower() == "end":
        print("Quest completed!")

func on_mod_event_battle_ended(data: Dictionary) -> void:
    if data.result == "victory":
        heal_party()
```

方法接收 `Dictionary`，其中 `snake_case` 键对应 C# 类型化事件的属性。内置事件及字段见[事件](../../events/)。

## 从剧本动作发布事件

剧本动作可以用 `ctx.PublishEvent()` 发布事件。

```gdscript
func get_name() -> String:
    return "cooking.meal_cooked"

func run(ctx) -> void:
    ctx.PublishEvent("cooking_meal_ready", {
        "dish": ctx.GetParam("dish"),
        "quality": ctx.GetParam("quality")
    })
```

其他 C# 或 GDScript 模组可按字符串键订阅。完整 API 见[事件](../../events/)。
