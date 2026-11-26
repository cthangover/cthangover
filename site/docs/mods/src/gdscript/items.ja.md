# アイテムアクション

`get_item_action_id()` と `use(item)` を持つGDScriptはアイテムアクションとして登録されます。IDはアイテムJSONの `ItemAction` と一致させます。

`use(item)` は `GDItem` のスナップショットを受け取ります。成功時は `true` を返します。`false` の場合はアイテムを消費しません。

```gdscript
extends RefCounted

func get_item_action_id():
    return "my.heal_potion"

func use(item):
    print("[ITEM] Using: " + item.Name + " (id=" + item.Id + ")")
    # Perform healing logic here
    return true
```

## GDItem のフィールド

| フィールド | 型 | 説明 |
| --- | --- | --- |
| `Id` | `string` | アイテムID |
| `Name` | `string` | 表示名 |
| `Description` | `string` | ツールチップ文字列 |
| `Cost` | `int` | 購入価格 |
| `ItemType` | `int` | アイテムカテゴリーフラグ |
