# Modのライフサイクル

`on_mod_loaded(modId)` または `on_mod_resources_ready()` があるGDScriptはMod初期化処理として登録されます。カーネルは定義されているフックを呼びます。

```gdscript
extends RefCounted

func on_mod_loaded(mod_id):
    print("[MY_MOD] on_mod_loaded: " + mod_id)

func on_mod_resources_ready():
    print("[MY_MOD] All mod resources are ready")
```

| フック | 呼び出し条件 |
|---|---|
| `on_mod_loaded(modId)` | 登録時に、初期化レジストリに既にあるIDを受け取ります。後からC#アセンブリを登録すると、登録済みの初期化処理にも通知します。 |
| `on_mod_resources_ready()` | リソースの読み込み後に呼ばれ、再読み込み後も通知されます。選択的な再読み込みでは対象の初期化処理に通知します。 |

## イベントの自動購読（`on_mod_event_*`）

`on_mod_event_` で始まるGDScriptのメソッドは自動で登録されます。接頭辞の後ろが文字列イベントのキーになります。

```gdscript
# scripts/quest_watcher.gd
func on_mod_event_quest_status_changed(data: Dictionary) -> void:
    if data.quest_id == "main_quest" and str(data.get("new_status", "")).to_lower() == "end":
        print("Quest completed!")

func on_mod_event_battle_ended(data: Dictionary) -> void:
    if data.result == "victory":
        heal_party()
```

メソッドは `Dictionary` を受け取ります。`snake_case` のキーはC#の型付きイベントのプロパティに対応します。一覧は[イベント](../../events/)を参照してください。

## シナリオアクションからイベントを発行する

シナリオアクションは `ctx.PublishEvent()` でイベントを発行できます。

```gdscript
func get_name() -> String:
    return "cooking.meal_cooked"

func run(ctx) -> void:
    ctx.PublishEvent("cooking_meal_ready", {
        "dish": ctx.GetParam("dish"),
        "quality": ctx.GetParam("quality")
    })
```

他のC#やGDScriptのModは、イベントの文字列キーで購読できます。APIの詳細は[イベント](../../events/)を参照してください。
