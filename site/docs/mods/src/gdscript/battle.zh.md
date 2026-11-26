# 战斗动作执行器

同时定义 `get_action_id()` 和 `execute(action, user, target)` 的 GDScript 注册为动作执行器。ID 应匹配角色数据的 `ActionCharacter.ID`。

`ModGDScriptLoader` 通过 `GDScriptHookRegistry` 传递脚本对象。`TurnBattleGDScriptHook` 检测两个方法及非空 ID，将 `GDBattleActionExecutor` 适配器注册到 `ActionExecutorHub`。执行时检查返回值。

## 执行器约定

三个参数都是 Godot 字典，包含动作及两个角色的快照。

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

## 参数

| 参数 | 类型 | 说明 |
| --- | --- | --- |
| `action` | `Dictionary` | `ActionCharacter` 数据，包含 `id`、`name`、`description`、`type` 和 `properties` |
| `user` | `Dictionary` | 执行动作的角色 |
| `target` | `Dictionary` | 目标角色 |

## 动作字段

| 字段 | 类型 |
| --- | --- |
| `id` | `String` |
| `name` | `String` |
| `description` | `String` |
| `type` | `int` |
| `properties` | `Dictionary` / 来自 `PropertyData` 的字符串属性 |

## 角色字段

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| `id` | `String` | 角色 ID |
| `name` | `String` | 显示名称 |
| `level` | `int` | 当前等级 |
| `exp` | `int` | 经验点数 |
| `recruitment_chance` | `int` | 招募概率（0–100） |
| `health_value` / `health_max` | `int` | 当前和基础生命值 |
| `defence_value` / `defence_max` | `int` | 当前和基础防御力 |
| `attack_value` / `attack_max` | `int` | 当前和基础攻击力 |
| `point_value` / `point_max` | `int` | 当前和基础行动点 |
| `properties` | `Dictionary` | 原始字符串属性，例如 `Speed`、`StunImmune` |

## 返回值

`execute` 返回 `Dictionary`。缺失的数值默认为 0，`result` 默认为 `true`。脚本可以只返回变化值。

| 键 | 类型 | 说明 |
| --- | --- | --- |
| `source_damage` | `int` | 发起方角色的伤害值 |
| `source_defence` | `int` | 发起方的防御变化 |
| `target_damage` | `int` | 对目标的伤害 |
| `target_defence` | `int` | 目标的防御变化 |
| `result` | `bool` | 动作是否成功。默认 `true` |

返回非字典值时，适配器返回 `Result = false`。
