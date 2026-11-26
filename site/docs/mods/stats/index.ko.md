# 능력치, 직업, 판정과 장비

`stats_base`는 캐릭터 능력치를 저장합니다. `stat_checks`는 시나리오에서, `battle_formulas`는 전투에서 능력치를 사용하고, `equipment`는 장비 보너스를 더합니다. RPG Plus에서 사용하는 예제 규칙은 `classic_rpg_pack`에 있습니다.

## 능력치

JSON 파일에 `Kind: stat`과 `Items` 배열을 지정합니다. 아래는 기본 힘, 수식으로 계산하는 체력, 액션이 소비할 수 있는 마나를 정의합니다.

```json
{
  "Kind": "stat",
  "Items": [
    { "Id": "str", "Name": "classic/stat/str", "Default": 5, "Min": 1 },
    { "Id": "hp", "Name": "classic/stat/hp", "Formula": "12 + vit * 3 + level * 2", "Min": 1, "Binds": "health" },
    { "Id": "mp", "Name": "classic/stat/mp", "Formula": "int * 2 + level * 2", "Min": 0, "Pool": true }
  ]
}
```

`Binds`는 결과를 전투 속성인 `health`, `attack`, `defence`, `point` 중 하나에 반영합니다. `Group`과 `Order`는 캐릭터 시트의 표시 순서를 정합니다. `Hidden`은 해당 행을 숨깁니다.

## 직업과 특성

`archetype`에는 초기 능력치나 수식, 특성, 레벨이 오를 때 배우는 액션을 정의할 수 있습니다. 예시는 `classic_rpg_pack`의 전사를 간략히 나타냅니다.

```json
{
  "Kind": "archetype",
  "Items": [
    {
      "Id": "classic/warrior",
      "Name": "classic/archetype/warrior",
      "Stats": { "str": "7 + level * 2", "vit": "6 + level * 2" },
      "Traits": [{ "Stat": "hp", "Percent": 10 }],
      "Learnings": [{ "Level": 1, "Action": "classic/power_strike" }]
    }
  ]
}
```

능력치는 캐릭터의 `Stats`, 직업의 `Stats`, 능력치의 `Formula`, `Default` 순으로 값을 찾습니다. 영구 보너스를 더한 뒤 `(값 + Add와 Formula 합계) × (1 + Percent 합계 / 100)`로 특성을 적용하고, 마지막에 `Min`과 `Max`로 범위를 제한합니다. 특성은 캐릭터, 직업, 장비에서 제공하며 다른 모드는 `ITraitSource`로 추가할 수 있습니다.

수식은 산술, 비교, `&&`, `||`, `!`, `cond ? a : b`와 `min`, `max`, `floor`, `ceil`, `round`, `abs`, `sqrt`, `clamp`, `rand(lo, hi)`, `chance(p)`, `if(c, a, b)`를 지원합니다. 0으로 나누거나 알 수 없는 변수를 읽으면 0이 됩니다. 검증 도구는 알 수 없는 이름을 보고할 수 있습니다.

## 장비

`equip_slot`의 `Accepts`에 허용하는 종류를 나열합니다. `Kind: item` 항목에서 `Equip`은 종류를, `Traits`는 착용 중 보너스를, `Archetypes`는 허용 직업을 정합니다. 인벤토리에서 착용하는 아이템에는 `ItemAction: action/equip`을 지정합니다.

```json
{
  "Kind": "equip_slot",
  "Items": [{ "Id": "weapon", "Name": "classic/slot/weapon", "Accepts": ["sword", "staff", "dagger"] }]
}
```

물약은 `ItemAction: action/stat_up`과 `"StatUp": { "str": 1 }`로 영구 보너스를 줄 수 있습니다.

## 전투 액션

아래는 `Kind: action` 항목의 일부입니다. 수식의 `a.*`는 행동하는 캐릭터, `b.*`는 대상을 가리킵니다. 양쪽의 능력치와 `hp`, `hp_max`, `attack`, `defence`, `point` 등의 전투 값을 읽을 수 있습니다.

```json
{
  "Id": "classic/fireball",
  "Type": "ToEnemy",
  "Values": ["RequiredPoint=1", "Cost=mp:4", "Pierce=1", "Formula=a.mag * 2 + rand(1, 6)"]
}
```

`RequiredPoint=1`은 행동 포인트 1을 사용합니다. `Cost=mp:4`는 마나 4를 쓰고 `Pierce=1`은 소모형 방어를 무시하며 `Effect=heal`은 치유를 적용합니다. `State`, `StateTurns`, `StateChance`는 상태 효과와 지속 시간, 백분율 확률을 정합니다. 같은 정의를 `card_battle`과 `ff_battle`에서 쓸 수 있습니다.

## 시나리오

예시는 클래식 규칙과 RPG Plus의 `rpg_hero`를 사용합니다. `stat.exp`는 기본적으로 파티 전체에 경험치를 줍니다. `give=1`을 지정하면 `equip.put`이 아이템을 지급한 뒤 장착합니다.

```scenario
action stat.archetype id=classic/rogue who=rpg_hero
action stat.add stat=cha value=1 who=rpg_hero
action stat.exp value=20
action equip.put item=classic/dagger who=rpg_hero give=1

check cha 10 who=rpg_hero else=snub -> :gift
when "level(rpg_hero) >= 3" -> :veteran else=rookie
select "choice/prompt"
option "choice/bluff" "if=stat(rpg_hero, cha) >= 6" -> :bluff
option "choice/dagger" "if=equipped(rpg_hero, 'classic/dagger')" -> :threat
option "choice/leave" -> :leave
```

`check`는 능력치에 주사위 결과와 보너스를 더해 난이도에 따라 분기합니다. `check_value`, `check_roll`, `check_bonus`, `check_total`, `check_dc`, `check_stat`, `check_result`를 기록합니다. `quiet=1`로 기본 문구를 숨기고 `dice=none`으로 고정 기준을 비교합니다. `option`은 `if`가 거짓인 항목을 숨기며 모든 항목이 숨겨지면 선택을 건너뜁니다. 다른 조건에서도 `stat(...)`, `level(...)`, `archetype(...)`, `equipped(...)`를 쓸 수 있습니다.

## 컬렉션 설정과 캐릭터 시트

`collection.json`의 `settings`에서 `stats.player`는 `player`가 누구인지 정합니다. 직업에 `ExpCurve`가 없으면 `stats.exp_curve`를 사용합니다. `stats.leveling: all`은 직업이 없는 캐릭터도 레벨을 올릴 수 있게 합니다. `checks.dice`는 `check`의 기본 주사위를 정하며, 미지정 시 `d20`입니다.

책 버튼으로 캐릭터 시트를 열면 파티, 레벨, 경험치, 능력치, 장비를 볼 수 있습니다. C# 모드는 `ISheetSection`으로 섹션을 추가할 수 있습니다. `--game=rpg_plus --new`를 실행하면 프롤로그에서 직업을 고르고 매력 판정을 한 뒤 같은 캐릭터로 맵과 전투를 진행할 수 있습니다. 콘텐츠는 `mods/rpg_plus_game`에 있습니다.
