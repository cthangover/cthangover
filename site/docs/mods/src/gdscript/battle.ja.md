# 戦闘アクションの実行処理

`get_action_id()` と `execute(action, user, target)` を持つGDScriptはアクション実行処理になります。IDはキャラクターデータの `ActionCharacter.ID` と一致させます。

`ModGDScriptLoader` が `GDScriptHookRegistry` 経由でオブジェクトを渡します。`TurnBattleGDScriptHook` が両メソッドと空でないIDを確認し、`GDBattleActionExecutor` を `ActionExecutorHub` に登録します。戻り値は実行時に確認します。

## 実行処理のインターフェース

3つの引数はいずれもGodot辞書で、アクションと両キャラクターのスナップショットを持ちます。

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

## 引数

| 引数 | 型 | 説明 |
| --- | --- | --- |
| `action` | `Dictionary` | `id`、`name`、`description`、`type`、`properties` を含む `ActionCharacter` |
| `user` | `Dictionary` | アクションを行うキャラクター |
| `target` | `Dictionary` | アクションの対象キャラクター |

## アクションのフィールド

| フィールド | 型 |
| --- | --- |
| `id` | `String` |
| `name` | `String` |
| `description` | `String` |
| `type` | `int` |
| `properties` | `Dictionary` / `PropertyData` の文字列プロパティ |

## キャラクターのフィールド

| フィールド | 型 | 説明 |
| --- | --- | --- |
| `id` | `String` | キャラクターID |
| `name` | `String` | 表示名 |
| `level` | `int` | 現在のレベル |
| `exp` | `int` | 経験値 |
| `recruitment_chance` | `int` | 勧誘確率（0～100） |
| `health_value` / `health_max` | `int` | 現在と基準の体力 |
| `defence_value` / `defence_max` | `int` | 現在と基準の防御力 |
| `attack_value` / `attack_max` | `int` | 現在と基準の攻撃力 |
| `point_value` / `point_max` | `int` | 現在と基準のアクションポイント |
| `properties` | `Dictionary` | `Speed` や `StunImmune` などの文字列プロパティ |

## 戻り値

`execute` は `Dictionary` を返します。省略した数値は0、`result` は `true` です。変化した値だけを返せます。

| キー | 型 | 説明 |
| --- | --- | --- |
| `source_damage` | `int` | アクションを行った側のダメージ値 |
| `source_defence` | `int` | アクションを行った側の防御力変化 |
| `target_damage` | `int` | 対象へのダメージ |
| `target_defence` | `int` | 対象の防御力変化 |
| `result` | `bool` | 成功なら `true`。既定も `true` |

辞書以外を返すと、アダプターは `Result = false` を返します。
