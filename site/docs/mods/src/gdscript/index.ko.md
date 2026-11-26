# 모드에서 GDScript 사용

모드에서는 GDScript를 단독으로 쓰거나 C#과 함께 쓸 수 있습니다. Godot가 `.gd` 파일을 직접 컴파일합니다. 로더는 시나리오 액션, 조건, 아이템 액션, 모드 초기화, 전역 이벤트 핸들러를 인식합니다. `turn_battle_base`는 전투 실행기와 승리 콜백을 추가합니다.

## 스크립트 선택

`manifest.json`에 `gd_sources`를 추가하세요. 스크립트에 필요한 기능을 제공하는 모드를 `depends`에 선언합니다. 예시 모드는 `dialog_base`의 시나리오 명령을 사용합니다.

```json
{
  "id": "my_mod",
  "name": "My GDScript Mod",
  "version": "0.1.0",
  "gd_sources": ["scripts/*.gd"],
  "depends": ["dialog_base"]
}
```

`scripts/*.gd`는 `scripts/`와 모든 하위 디렉터리를 검색합니다. `scripts`처럼 디렉터리만 지정하거나 `/*`를 써서 디렉터리 아래의 모든 `.gd` 파일을 고를 수 있습니다. 서로 다른 스크립트 집합은 디렉터리를 나누세요. 패턴은 디렉터리와 확장자를 비교하므로 `scripts/greet.gd`로 개별 파일을 고를 수 없습니다.

## 등록 과정

GDScript 컴파일 전에 C# 어셈블리가 등록됩니다. 로더는 선택된 스크립트를 읽어 `GDScript.Reload()`로 컴파일하고 인스턴스를 생성한 뒤 메서드를 찾습니다. 인스턴스 하나를 여러 기능에 등록할 수 있습니다. 기능이 ID를 요구하면 비어 있지 않은 값을 반환하세요.

| 메서드 | 등록 대상 |
| --- | --- |
| `get_name()` + `run(ctx)` | 시나리오 액션 |
| `get_condition_name()` + `evaluate(flags, args)` | 사용자 정의 조건. 공통 퀘스트 파서보다 먼저 처리됩니다. |
| `get_item_action_id()` + `use(item)` | 아이템 액션 |
| `on_mod_loaded(mod_id)` / `on_mod_resources_ready()` | 모드 초기화. 두 메서드 중 하나만 있어도 됩니다. |
| `on_mod_event_*` | 전역 이벤트 구독자. `on_mod_event_` 뒤의 문자열이 이벤트 키입니다. |
| `get_action_id()` + `execute(action, user, target)` | 전투 실행기. `turn_battle_base`가 필요합니다. |
| `get_winground_listener_id()` + `on_winground_before_exp(ctx)` / `on_winground_after_loot(ctx)` / `on_winground_before_show(ctx)` | 승리 리스너. `turn_battle_base`, 비어 있지 않은 ID, 하나 이상의 `on_winground_*` 콜백이 필요합니다. |

## API 가이드

- [시나리오 액션과 컨텍스트](actions.md)
- [사용자 정의 조건](conditions.md)
- [전투 실행기와 승리 리스너](battle.md)
- [아이템 액션](items.md)
- [초기화와 이벤트](lifecycle.md)
