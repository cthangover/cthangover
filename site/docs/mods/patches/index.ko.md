# 엔티티 패치

패치는 종류별 리졸버가 로드하는 엔티티의 필드를 변경합니다. 대상을 제공하는 모드를 의존 관계에 넣으세요. 상속된 `.tscn` 노드에 대해서는 [장면 패치](scenes.md)를 참조하세요.

## 위치와 형식

`patches/<kind>.json` 또는 `patches/<kind>/` 바로 아래의 `.json` 파일을 사용하세요. 종류는 대상 파일의 `Kind`이며 `character`, `item`, `action`, `quest`, `recipe` 등이 있습니다. 모드마다 디렉터리 파일을 이름의 서수 순으로 읽은 뒤 같은 종류의 단일 파일을 읽습니다. `Items`의 각 항목에 `Id`와 변경 필드를 씁니다.

`Id`는 대소문자를 구분하지 않습니다. `Id: "*"`는 같은 종류의 모든 엔티티에 적용합니다. 예제는 `test_defaults_and_patches` 픽스처의 `patches/character.json`입니다.

```json
{
  "Items": [
    { "Id": "Marao", "TestPatched": 42, "TestDefault": 100 },
    { "Id": "*", "TestDefault": -20, "TestGlobalPatch": 1 }
  ]
}
```

## 변경 순서

리졸버는 엔티티 데이터에서 시작합니다. `Extends`가 있으면 부모를 해결하고 패치한 뒤 자식이 선언한 필드를 병합합니다. 그 뒤 와일드카드 패치, 특정 ID 패치를 적용합니다. 각 그룹에서는 [모드 로드 순서](../load-order/)를 따르며 파일에서는 작성 순서를 따릅니다.

예제에서는 다른 캐릭터가 `TestDefault: -20`, `TestGlobalPatch: 1`을 받습니다. `Marao`는 `TestGlobalPatch: 1`을 유지하면서 `TestDefault: 100`, `TestPatched: 42`를 받습니다. 같은 필드는 대상 패치가 우선합니다.

## 아이템 패치

`ItemInfo`는 확장 속성을 받습니다. `IItem.Properties`에서 읽을 수 있습니다. 픽스처에 아이템 예제도 있습니다.

```json
{
  "Items": [
    { "Id": "food/ration", "Durability": 99, "SpecialProp": true },
    { "Id": "*", "Durability": 50, "GlobalItemProp": "patched" }
  ]
}
```

## 교체, 추가와 제거

객체는 재귀 병합하며 스칼라나 일반 배열은 값을 바꿉니다. 일반 `null`은 속성을 삭제합니다. `$set`은 값 전체를 바꾸고 `$add`는 추가하거나 선언한 키로 병합하며 `$remove`는 일치 항목을 제거합니다. `"$delete": true`는 특정 ID의 엔티티를 제거합니다. [배열 연산과 식별 키](arrays-and-identity.md)를 참조하세요.

`PatchResolver`는 복사본에 편집을 적용하고 역직렬화를 확인합니다. 실패하면 로그에 모드, 파일, 엔티티, JSON 경로가 남습니다. 다른 유효한 패치는 계속 적용됩니다.

## API와 테스트 픽스처

`Patches.Collect(kind)`는 대상 ID별 패치를 반환합니다. `JsonPatchMerger.Apply(JsonObject, JsonObject, Type)`는 전달한 객체를 편집합니다. `JsonPatchMerger.Merge(..., Type targetType = null)`는 와일드카드와 대상 패치를 적용합니다. 타입 있는 목록 키 정보는 `MergeTypeMap`을 씁니다.

픽스처 경로는 `tests/fixtures/mods/test_defaults_and_patches/`입니다. 러너의 `property_patches` 테스트가 이를 로드해 아이템과 캐릭터 결과를 확인합니다. 직접 선택하려면 `--test-fixtures`와 `--with-mods=test_defaults_and_patches`를 전달하세요.

```text
dotnet run --project tests/Cthangover.TestRunner -- --test property_patches
```
