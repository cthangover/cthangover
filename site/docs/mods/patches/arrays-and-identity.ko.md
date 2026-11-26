# 배열 연산과 식별 키 선언

패치 엔진은 JSON의 모든 깊이에서 동작합니다. 객체는 재귀적으로 합치고 스칼라와 일반 배열은 이전 값을 덮어씁니다. 연산자 없는 `null`은 속성을 제거해 역직렬화가 기본값을 사용하게 합니다. `Key$set`은 객체를 포함해 값 전체를 명시적으로 교체합니다.

| 패치 키 | 동작 |
| --- | --- |
| `Skills` / `Skills$set` | 배열을 교체합니다. |
| `Skills$add` | 항목을 추가합니다. 선언한 키로 일치하는 항목을 찾으면 해당 필드를 병합합니다. |
| `Skills$remove` | 선언한 키로 제거합니다. 키가 없다면 JSON 의미상 같은 값으로 찾아 제거합니다. |

```json
{"Items": [{"Id": "Marao", "Skills$add": ["cook"], "Skills$remove": ["block"]}]}
```

키 없는 추가는 중복을 허용합니다. JSON 속성 순서는 비교에 영향을 주지 않습니다. `$add`는 없는 배열을 만들 수 있습니다. 없는 배열에서 제거하면 아무 일도 일어나지 않습니다. 호환되지 않는 연산은 엔티티 안의 경로와 함께 오류를 보고합니다.

## 식별 키 선언

엔진은 다음 순서로 키를 찾습니다.

1. 연산 값에 명시한 `{"$key": ..., "$items": [...]}`.
2. DTO 목록 속성의 `[MergeKey("Id")]` 특성.
3. 목록 항목 타입의 `IMergeable.MergeKeyProperty` 속성.

`Id`, `ItemId`, `Name`이라는 이름만으로 키를 추정하지 않습니다. 중첩 객체, 목록, 딕셔너리는 JSON 속성 이름을 따라 탐색합니다. DTO 메타데이터가 없는 확장 필드는 `$key`를 명시하세요. 키는 한 개 이상의 속성으로 구성할 수 있으며 키 이름과 문자열 값 비교는 대소문자를 구분하지 않습니다.

다음 예제는 `Id`로 `gold` 보상을 수정하고 `exp`를 제거합니다.

```json
{
  "Items": [{
    "Id": "daily_hunt",
    "Rewards$add": {"$key": "Id", "$items": [{"Id": "gold", "Count": 200}]},
    "Rewards$remove": {"$key": "Id", "$items": ["exp"]}
  }]
}
```

`$add`는 일치하는 항목에 전달된 필드만 병합합니다. 일치하지 않으면 항목을 추가합니다. `$remove`는 키 필드가 있는 객체를 받으며 단일 속성 키는 값 자체도 받습니다. 복합 키는 예를 들어 `"$key": ["Layer", "X", "Y"]`로 선언하고 모든 필드를 각 항목에 넣습니다.

RPG의 `Parts`, `States`, `Strokes`, `Events`는 `Id`를 쓰고 `Lights`는 `id`를 씁니다. `LootEntry`는 `IMergeable`을 통해 `ItemId`를 사용합니다. 상점 판매 항목은 키를 선언하지 않습니다. 가격을 갱신하려면 `"Sells$add": {"$key": "Item", "$items": [...]}`를 사용하세요.

## 나중에 적용되는 레이어

`Variants`, 배치 덮어쓰기 값과 상태 구성 요소는 최종 객체를 만들 때까지 패치를 보관할 수 있습니다. `[PatchLayer(typeof(...))]`는 레이어를 합치고 연산을 나중에 실행하도록 둡니다. 예를 들어 배치 패치에서 `Interact.Commands`에 추가한 값은 해당 배치를 계산할 때 적용됩니다. 편집기의 필드 패치를 사용하거나 저장된 레이어 구조를 유지하세요.

## 삭제, 격리, API

특정 ID를 지정한 패치의 `"$delete": true`는 엔티티를 삭제합니다. 와일드카드 `*`로는 삭제할 수 없습니다. 일반 `null`은 속성만 제거합니다. `*` 패치를 먼저, 대상 지정 패치를 다음으로 적용하며 각 그룹은 모드 로드 순서를 따릅니다. 리졸버는 복사본에 패치를 적용하고 역직렬화를 검증합니다. 실패하면 모드, 파일, 엔티티와 JSON 경로를 기록하고 다른 패치는 계속 적용합니다.

`JsonPatchMerger.Apply(JsonObject target, JsonObject patch, Type targetType)`는 객체를 직접 변경합니다. 직접 호출한 코드는 롤백을 처리해야 합니다. `JsonPatchMerger.Merge(...)`는 그룹별로 패치를 적용하며 DTO 타입을 선택적으로 받습니다. `MergeTypeMap`은 중첩 타입과 키 정보를 제공합니다.

구현 파일

- `Core/Mods/Patches/JsonPatchMerger.cs`
- `Core/Mods/Patches/MergeTypeMap.cs`
- `Core/Mods/Patches/PatchLayerComposer.cs`
- `Core/Mods/Resolvers/Impls/PatchResolver.cs`
