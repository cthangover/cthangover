# 지도 소유 이벤트

보이지 않는 상호작용 영역은 RPG 지도의 `Events`에 직접 들어갑니다. 그림이나 `rpg_object`, `rpg_placement`가 필요하지 않습니다. 보이는 상자나 인물에는 배치를 사용하고 숨은 문, 이야기 영역이나 키 입력에는 지도 이벤트를 사용합니다.

```json
{
  "Id": "greeting", "X": 1, "Y": 1, "Width": 2, "Height": 1,
  "Trigger": "Step", "When": "self.done != 1", "Solid": false,
  "Commands": ["text \"Welcome to the meadow.\"", "flag self.done 1", "end"]
}
```

`rpg_map` 엔터티의 `Events`에 들어가는 항목 하나입니다. `Width`, `Height`의 기본값은 1, `Trigger`는 `Use`(E/F), `Solid`는 `false`입니다. `When`은 해당 이벤트의 범위에서 평가됩니다. 선택 항목인 `Name`은 상호작용 안내의 현지화 키입니다. 공통 `Scenario`가 `Commands` 앞에 실행될 수 있고, `Teleport`를 대신 지정할 수 있습니다.

`my_meadow`의 `greeting`은 `my_meadow/greeting` 범위를 쓰므로 `flag self.done 1`은 `my_meadow/greeting:done`에 기록합니다. ID는 지도의 이벤트와 배치 전체에서 고유해야 합니다. 이전의 그림 없는 배치를 `Events`로 옮길 때 기존 플래그를 유지하려면 ID를 보존하세요.

## 마우스로 편집

RPG 지도 편집기에서 이벤트를 선택하고 직사각형을 끌어 만든 다음 밟았을 때 또는 E/F로 발동하도록 지정합니다. 명령을 입력하고 이벤트 적용 후 저장합니다. 조건, 공통 시나리오, 순간이동도 설정할 수 있습니다. 선택으로 이동하고 모서리 손잡이로 두 투영에서 크기를 변경합니다. 실행 취소는 전체 드래그를 한 번에 되돌립니다.

지도에 `X`, `Y`, `Width`, `Height`를 저장합니다. 기존의 그림 없는 배치는 여전히 지원되고 `Footprint.Size`를 사용합니다. 충돌 그리기는 두 형식을 모두 표시하며 `o`와 `#`으로 통과 여부를 바꿀 수 있습니다.

## 다른 모드의 지도 확장

지도를 소유한 모드에 대한 의존성을 선언한 뒤 `patches/rpg_map/<your_mod>.json`을 적용합니다.

```json
{
  "Items": [{
    "Id": "my_meadow",
    "Events$add": [{
      "Id": "my_mod_exit", "X": 3, "Y": 1,
      "Trigger": "Step", "Teleport": {"Map": "rpg_village", "X": 1, "Y": 8, "Dir": "Right"}
    }]
  }]
}
```

`Events`는 `Id`를 병합 키로 사용합니다. `$add`는 동일한 이벤트를 갱신하거나 새 이벤트를 추가합니다. `"Events$remove": ["my_mod_exit"]`는 ID로 삭제합니다. 이벤트는 지도 패치에 포함됩니다. 편집기, 검증기, 리소스 아틀라스는 조건, 인라인 명령, 공통 시나리오와 순간이동 대상을 검사합니다.

구현은 `RpgMap.Events`, `RpgMapEvent`, RPG 상호작용 실행기 및 `mods/rpg_editor/src/Document/RpgMapDocument.Events.cs`에 있습니다.
