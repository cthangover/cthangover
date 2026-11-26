# 모드 수명 주기

`on_mod_loaded(modId)` 또는 `on_mod_resources_ready()`가 있는 GDScript는 모드 초기화 코드로 등록됩니다. 커널은 정의된 콜백을 호출합니다.

```gdscript
extends RefCounted

func on_mod_loaded(mod_id):
    print("[MY_MOD] on_mod_loaded: " + mod_id)

func on_mod_resources_ready():
    print("[MY_MOD] All mod resources are ready")
```

| 콜백 | 호출 시점 |
|---|---|
| `on_mod_loaded(modId)` | 등록할 때 초기화 레지스트리가 이미 알고 있는 ID를 받습니다. 이후 C# 어셈블리를 등록할 때도 등록된 초기화 코드로 콜백을 보냅니다. |
| `on_mod_resources_ready()` | 리소스를 로드한 뒤 호출합니다. 다시 로드한 뒤에도 호출되며 선택적 다시 로드는 영향을 받은 초기화 코드에 알립니다. |

## 이벤트 자동 구독 (`on_mod_event_*`)

커널은 GDScript에서 `on_mod_event_`로 시작하는 메서드를 찾아 자동으로 구독합니다. 접두사 뒤의 문자열을 이벤트 키로 사용합니다.

```gdscript
# scripts/quest_watcher.gd
func on_mod_event_quest_status_changed(data: Dictionary) -> void:
    if data.quest_id == "main_quest" and str(data.get("new_status", "")).to_lower() == "end":
        print("Quest completed!")

func on_mod_event_battle_ended(data: Dictionary) -> void:
    if data.result == "victory":
        heal_party()
```

메서드는 `Dictionary`를 받습니다. `snake_case` 키는 형식이 있는 C# 이벤트의 속성에 대응합니다. 목록은 [이벤트](../../events/)를 참조하세요.

## 시나리오 동작에서 이벤트 발행

시나리오 동작은 `ctx.PublishEvent()`로 이벤트를 발행할 수 있습니다.

```gdscript
func get_name() -> String:
    return "cooking.meal_cooked"

func run(ctx) -> void:
    ctx.PublishEvent("cooking_meal_ready", {
        "dish": ctx.GetParam("dish"),
        "quality": ctx.GetParam("quality")
    })
```

다른 C# 및 GDScript 모드는 문자열 이벤트 키로 구독할 수 있습니다. 전체 API는 [이벤트](../../events/)에서 볼 수 있습니다.
