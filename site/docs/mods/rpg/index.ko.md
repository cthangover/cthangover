# RPG 맵, 오브젝트와 이벤트

`rpg`는 `shell2d_base`에 격자 월드를 추가합니다. WASD나 화살표로 걷고 Shift로 달리며 E/F로 앞의 오브젝트나 이벤트와 상호작용합니다. 파티는 리더를 따라가고 순간이동 후 모입니다. 리더의 `Charset`을 걷기 그림으로 사용합니다. 지역 간 이동은 [세계 지도 가이드](../map/)를 참고하세요.

## 맵 만들기

예시를 `maps/meadow.json`에 저장합니다. 모드의 의존성이나 컬렉션에 `rpg>=0.1.0`, 타일 렌더러, `village_pack>=0.1.0`을 넣습니다. 논리 씬 `my_meadow`를 정의하고 `switch_scene my_meadow`로 들어가거나 시작 씬으로 지정합니다. 맵 ID는 씬 이름과 같고 `/`를 쓰지 않습니다.

```json
{
  "Kind": "rpg_map",
  "Items": [{
    "Id": "my_meadow", "Name": "my_game/meadow/name",
    "Width": 4, "Height": 3,
    "Legend": {"g": "village_pack/ground/grass"},
    "Ground": ["gggg", "gggg", "gggg"],
    "Collision": ["....", "....", "...."],
    "Spawn": {"X": 1, "Y": 1, "Dir": "Down"}
  }]
}
```

| 필드 | 의미 |
|---|---|
| `Width`, `Height`, `TileSize`, `PatchSize`, `Zoom` | 격자 크기, 칸당 그림 픽셀(기본 32), 표면 패치 픽셀(128), 확대 배율(2)입니다. |
| `Legend` | 오브젝트 ID에 문자 하나를 연결합니다. 마침표는 빈 칸입니다. |
| `Ground`, `Structure` | 표면과 연결 구간의 격자 행입니다. |
| `Collision` | `.`은 오브젝트 충돌을 따르고 `#`는 막으며 `o`는 통과시킵니다. |
| `Strokes` | 기본 행에 순서대로 적용할 편집입니다. 패치는 스트로크를 `Id`로 병합합니다. |
| `Spawn`, `Variant` | 초기 `X`, `Y`, `Dir` 및 기본 오브젝트 변형입니다. |
| `Ambient`, `LightMode`, `Lights` | 빛 색조, `cycle`/`day`/`night` 모드, 칸 단위 반경의 광원입니다. |
| `Atmosphere`, `Effects` | 맵의 분위기, 추가 프로필 또는 그린 마스크입니다. |
| `Events` | 보이지 않는 이벤트 사각형입니다. 맵 이벤트 문서를 참고하세요. |
| `Encounters` | `rpg__battles`가 읽는 선택적 무작위 전투 설정입니다. |

## 오브젝트와 배치

재사용하는 `rpg_object`는 `objects/`, 배치하는 `rpg_placement`는 `placements/`에 넣습니다. 배치 ID는 `<map>/<local_id>`입니다. `surface`는 `Surface`, 연결 벽과 울타리인 `segment`는 `Segment`, `sprite`는 `Parts`와 `Footprint`를 씁니다. `actor`는 한 칸을 차지하며 `Charset`, `Facing`, `Column`, 선택적 `Route`를 사용합니다.

```json
{
  "Kind": "rpg_placement",
  "Items": [{
    "Id": "my_meadow/chest",
    "Object": "village_pack/chest", "X": 2, "Y": 1,
    "Interact": {"Trigger": "Use", "Commands": [
      "text \"There is a note inside.\"", "flag self.opened 1", "end"
    ]}
  }]
}
```

기본적으로 표면은 통과할 수 있고 다른 형태는 통과를 막습니다. `Solid`로 기본값을 바꿀 수 있습니다. `Footprint.Size`는 너비와 높이이며 `Footprint.Solid`의 `#`는 막힌 칸을 표시합니다. 맵의 명시적 충돌이 우선합니다. `Hidden`은 그리기, 충돌, 상호작용을 끕니다.

개별 PNG를 `rpg_images/`에 넣습니다. 각 파트에 `Id`, 확장자 없는 `Image`, 픽셀 단위 `Crop`, 칸 단위 `At`과 `Size`, `Geometry`, 투영 필터 `Only`, `DrawOrder`, `SortOffset`을 설정할 수 있습니다. `Anchor`는 칸 단위의 정렬 기준점이자 서는 위치입니다.

오브젝트는 `Extends`로 상속하고 이름 있는 `Variants`를 지정할 수 있습니다. 배치는 오브젝트와 선택한 변형 위에 값을 덮어씁니다. 마지막으로 일치하는 `States` 항목이 지정한 구성 요소를 바꿉니다. 예시의 `self.opened`는 `my_meadow/chest:opened`를 가리킵니다.

`Interact`는 `Scenario` 다음에 인라인 `Commands`를 함께 실행할 수 있습니다. 공유 시나리오가 `end`로 끝나도 뒤에 붙인 명령은 실행됩니다. 바로 이동하려면 `Map`, `X`, `Y`, `Dir`이 있는 `Teleport`를 사용합니다.

## 전투와 순간이동

`rpg`와 `turn_battle_base`를 함께 선택하면 엔진이 `rpg__battles`를 로드합니다. `rpg.battle`은 전투를 시작하고 저장한 맵 칸으로 돌아옵니다. 승리하면 `win_flag`에 `1`을 넣습니다. 배치 상호작용의 `win_flag=self.won`은 해당 배치만 표시합니다. 전투 시작 뒤 시나리오를 끝냅니다.

```scenario
action rpg.battle enemies=rpg_wolf,rpg_slime win_flag=my_wolf_dead
end
```

맵에서 `"Encounters": {"Steps": 48, "Groups": ["rpg_slime", "rpg_slime,rpg_slime"]}`처럼 무작위 전투를 설정할 수 있습니다. 걸음 수가 0이면 꺼집니다. 순간이동 명령은 `rpg`에 포함됩니다.

```scenario
action rpg.teleport map=rpg_village x=1 y=8 dir=right
end
```

## 렌더링, 편집기, 저장

`tile.renderer: topdown`은 정사각형을 위에서 보여 주고 `tile.renderer: isometric`은 2:1 마름모로 보여 줍니다. 대응하는 `tile_topdown_base`나 `tile_isometric_base`를 넣으세요. `--tile-renderer=isometric`으로 한 번의 실행만 바꿀 수 있습니다. 두 보기의 좌표와 이벤트 ID는 같습니다.

RPG 맵 편집기에서 격자, 충돌, 효과 마스크, 배치와 이벤트를 편집하고 선택한 칸에서 플레이할 수 있습니다. RPG 오브젝트 편집기는 정의, 파트, 상태, 변형과 PNG 가져오기를 다룹니다. 두 편집기 모두 게임 렌더러를 사용하고 의존 모드 변경은 선택한 쓰기 가능 모드에 패치로 저장합니다.

`rpg` 저장 슬롯은 `Position`을 보관합니다. `self.`를 포함한 이야기 플래그는 코어의 `Flags`에 있습니다. 업데이트 시 배치와 이벤트 ID를 유지합니다.

- [씬 정의](../scenes/)
- [효과](../effects/)
- [맵 이벤트](events.md)
- [저장 데이터](../save/data-model.md)
- [개발 도구](../editor_tools/)
