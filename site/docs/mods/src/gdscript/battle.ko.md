# 전투 동작 실행기

`get_action_id()`와 `execute(action, user, target)`이 있는 GDScript는 실행기로 등록됩니다. ID는 캐릭터 데이터의 `ActionCharacter.ID`와 일치해야 합니다.

`ModGDScriptLoader`는 `GDScriptHookRegistry`로 객체를 전달합니다. `TurnBattleGDScriptHook`은 두 메서드와 비어 있지 않은 ID를 확인해 `GDBattleActionExecutor`를 `ActionExecutorHub`에 등록합니다. 반환 값은 실행할 때 검사합니다.

## 실행기 계약

세 인수는 Godot 딕셔너리이며 동작과 두 캐릭터의 스냅샷을 제공합니다.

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

## 매개변수

| 매개변수 | 형식 | 설명 |
| --- | --- | --- |
| `action` | `Dictionary` | `id`, `name`, `description`, `type`, `properties`를 포함하는 `ActionCharacter` 정보 |
| `user` | `Dictionary` | 동작을 수행하는 캐릭터 |
| `target` | `Dictionary` | 동작을 받는 캐릭터 |

## 동작 필드

| 필드 | 형식 |
| --- | --- |
| `id` | `String` |
| `name` | `String` |
| `description` | `String` |
| `type` | `int` |
| `properties` | `Dictionary` / `PropertyData`의 원본 문자열 속성 |

## 캐릭터 필드

| 필드 | 형식 | 설명 |
| --- | --- | --- |
| `id` | `String` | 캐릭터 ID |
| `name` | `String` | 표시 이름 |
| `level` | `int` | 현재 레벨 |
| `exp` | `int` | 경험치 |
| `recruitment_chance` | `int` | 영입 확률(0~100) |
| `health_value` / `health_max` | `int` | 현재 및 기본 체력 |
| `defence_value` / `defence_max` | `int` | 현재 및 기본 방어력 |
| `attack_value` / `attack_max` | `int` | 현재 및 기본 공격력 |
| `point_value` / `point_max` | `int` | 현재 및 기본 행동 점수 |
| `properties` | `Dictionary` | `Speed`, `StunImmune` 등의 문자열 속성 |

## 반환 값

`execute`는 `Dictionary`를 반환합니다. 생략된 수치의 기본값은 0, `result`는 `true`입니다. 바뀐 값만 반환할 수 있습니다.

| 키 | 형식 | 설명 |
| --- | --- | --- |
| `source_damage` | `int` | 동작을 수행한 캐릭터의 피해 값 |
| `source_defence` | `int` | 수행자의 방어력 변화 |
| `target_damage` | `int` | 대상이 받은 피해 |
| `target_defence` | `int` | 대상의 방어력 변화 |
| `result` | `bool` | 동작 성공 여부입니다. 기본 `true` |

딕셔너리 외의 값을 반환하면 어댑터는 `Result = false`를 반환합니다.
