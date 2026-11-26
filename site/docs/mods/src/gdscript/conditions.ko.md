# 사용자 지정 조건

`get_condition_name()`과 `evaluate(flags, args)`를 갖춘 GDScript는 사용자 조건의 리프 파서로 등록됩니다. `.scenario` 파일의 `condition:` 메타데이터에서 사용할 수 있습니다.

## 간단한 조건

`scripts/weather_check.gd`

```gdscript
extends RefCounted

func get_condition_name():
    return "gds.is_rain"

func evaluate(flags, args):
    return flags.get("weather", "") == "rain"
```

사용 예

```scenario
scene: town_entry
priority: 5
condition: gds.is_rain
---
text "It's pouring outside."
end
```

## 인수가 있는 조건

괄호 안의 인수는 `args`에 `"0"`, `"1"` 같은 문자열 인덱스로 저장합니다.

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

## 조건 매개변수

| 매개변수 | 형식 | 설명 |
| --- | --- | --- |
| `flags` | `Dictionary` | 씬 플래그 딕셔너리(문자열 → 문자열). DSL의 `set` 명령과 동작 코드가 값을 채웁니다. |
| `args` | `Dictionary` | 위치 인수(문자열 인덱스 → 문자열 값). 괄호가 없으면 비어 있습니다. |
