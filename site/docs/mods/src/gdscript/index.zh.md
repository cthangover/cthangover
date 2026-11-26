# 模组中的 GDScript

模组可以单独使用 GDScript，也可以与 C# 一起使用。Godot 直接编译 `.gd` 文件。加载器识别剧本动作、条件、物品动作、模组初始化和全局事件处理器。`turn_battle_base` 还提供战斗执行器和胜利回调。

## 选择脚本

在 `manifest.json` 中添加 `gd_sources`。在 `depends` 中声明提供脚本所需功能的模组。例如，此模组使用 `dialog_base` 提供的剧本命令。

```json
{
  "id": "my_mod",
  "name": "My GDScript Mod",
  "version": "0.1.0",
  "gd_sources": ["scripts/*.gd"],
  "depends": ["dialog_base"]
}
```

使用 `scripts/*.gd` 时，加载器搜索 `scripts/` 及其所有子目录。也可以直接指定 `scripts` 目录或使用 `/*` 后缀，选择目录下的所有 `.gd` 文件。用不同目录区分脚本集合。模式只匹配目录和扩展名，因此 `scripts/greet.gd` 不会选中单个文件。

## 注册过程

C# 程序集先注册，然后再编译 GDScript。加载器读取每个选中的脚本，用 `GDScript.Reload()` 编译，创建实例并检测方法。同一个实例可以注册多种功能。如果功能要求标识符，须返回非空值。

| 方法 | 注册为 |
| --- | --- |
| `get_name()` + `run(ctx)` | 剧本动作 |
| `get_condition_name()` + `evaluate(flags, args)` | 自定义条件。其优先级高于通用任务解析器。 |
| `get_item_action_id()` + `use(item)` | 物品动作 |
| `on_mod_loaded(mod_id)` / `on_mod_resources_ready()` | 模组初始化器。实现任一方法即可。 |
| `on_mod_event_*` | 全局事件订阅者。`on_mod_event_` 后的部分就是事件键。 |
| `get_action_id()` + `execute(action, user, target)` | 战斗执行器。需要 `turn_battle_base`。 |
| `get_winground_listener_id()` + `on_winground_before_exp(ctx)` / `on_winground_after_loot(ctx)` / `on_winground_before_show(ctx)` | 胜利监听器。需要 `turn_battle_base`、非空 ID 和至少一个 `on_winground_*` 回调。 |

## API 指南

- [剧本动作和上下文](actions.md)
- [自定义条件](conditions.md)
- [战斗执行器和胜利监听器](battle.md)
- [物品动作](items.md)
- [初始化与事件](lifecycle.md)
