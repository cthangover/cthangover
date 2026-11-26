# 独自の条件

`get_condition_name()` と `evaluate(flags, args)` を持つGDScriptはカスタム条件の葉ノードパーサーとして登録されます。`.scenario` ファイルのメタデータ `condition:` で使えます。

## 最小の条件

`scripts/weather_check.gd`

```gdscript
extends RefCounted

func get_condition_name():
    return "gds.is_rain"

func evaluate(flags, args):
    return flags.get("weather", "") == "rain"
```

使用例

```scenario
scene: town_entry
priority: 5
condition: gds.is_rain
---
text "It's pouring outside."
end
```

## 引数のある条件

括弧内の引数は `args` に `"0"` や `"1"` などの文字列インデックスで格納されます。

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

## 条件のパラメーター

| パラメーター | 型 | 説明 |
| --- | --- | --- |
| `flags` | `Dictionary` | シーンのフラグ辞書（文字列 → 文字列）。DSLの `set` コマンドやアクションのコードが設定します。 |
| `args` | `Dictionary` | 位置引数（文字列インデックス → 文字列値）。括弧がなければ空です。 |
