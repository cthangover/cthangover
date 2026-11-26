# 自定义条件

同时定义 `get_condition_name()` 和 `evaluate(flags, args)` 的 GDScript 会注册为自定义条件的叶节点解析器。这些条件可以在 `.scenario` 文件的 `condition:` 元数据字段中使用。

## 最小条件

`scripts/weather_check.gd`

```gdscript
extends RefCounted

func get_condition_name():
    return "gds.is_rain"

func evaluate(flags, args):
    return flags.get("weather", "") == "rain"
```

用法示例

```scenario
scene: town_entry
priority: 5
condition: gds.is_rain
---
text "It's pouring outside."
end
```

## 带参数的条件

括号中的参数储存在 `args` 中，键是 `"0"`、`"1"` 等字符串索引。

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

## 条件参数

| 参数 | 类型 | 说明 |
| --- | --- | --- |
| `flags` | `Dictionary` | 场景标记字典（字符串 → 字符串），由 DSL 的 `set` 命令和动作代码填充。 |
| `args` | `Dictionary` | 位置参数（字符串索引 → 字符串值）。没有括号时为空。 |
