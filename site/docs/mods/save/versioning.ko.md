# 버전 관리와 호환성

## 이전 저장 형식

불러오려면 `ModData`에 `__core__`가 있어야 합니다. 이 슬롯이 없는 예전 `SaveData` 파일은 변환기가 필요합니다. 예전 `Characters`/`BattleSet`, `Inventory`/`Recipes`, `Quests` 블록도 `__core__`에서 자동으로 옮겨지지 않습니다. 이제 해당 모드는 별도의 슬롯을 읽고 데이터가 없으면 초기 상태로 시작합니다.

## 버전 비교 방법

`VersionHelper.Compare`는 앞뒤 공백을 제거하고 점으로 나눈 뒤 짧은 쪽을 `0`으로 채웁니다. 두 조각 모두 `int`로 읽히면 수치로 비교합니다. 그 외에는 `String.CompareOrdinal`을 사용합니다. 처음 다른 조각이 결과를 결정합니다. 비교 함수는 빈 버전을 `0.0.0.0`으로 취급합니다.

| 예제 | 결과 |
| --- | --- |
| `1.0` 및 `1.0.0` | 0을 채우면 같습니다. |
| `2.9` < `2.10` | 다른 부분을 수치로 비교합니다. |
| `1b.2.0` | 문자가 포함된 부분을 서수로 비교합니다. |
| `v2` > `v10`, `Enigma1.5`, `alpha-1` | 접두사, 코드명, 레이블에도 서수 비교가 적용됩니다. |

## 로드 조건

슬롯의 `ModMetadata.ModVersion`과 불러온 모드의 `IModInfo.Version`을 비교합니다. 모드에 버전이 지정되지 않으면 `0.0.0`을 사용합니다. 슬롯을 저장할 때 버전이 기록되지 않았으면 모드 버전 비교를 건너뜁니다.

| 조건 | 결과 |
| --- | --- |
| 모드가 없거나 비활성화되었습니다. | 휴면 사유는 `NotLoaded`입니다. |
| 저장된 모드 버전이 더 최신입니다. | 휴면 사유는 `Downgrade`입니다. |
| 슬롯의 `MinCoreVersion`이 더 최신 코어를 요구합니다. | 휴면 사유는 `CoreTooOld`입니다. |
| 슬롯이 이 검사를 통과했습니다. | `OnLoad`에 전달합니다. |
| 모드가 데이터를 거부하거나 로드 핸들러에서 예외가 발생했습니다. | 휴면 사유는 `LoadFailed`입니다. |

검사를 통과한 슬롯은 이전 버전 데이터라도 모드에 전달됩니다. 마이그레이션은 `OnLoad`에서 처리하세요. 휴면 슬롯은 다음 저장으로 이어지며 모드가 다시 호환되면 복원하거나 저장 설정에서 직접 제거할 수 있습니다. 복원할 데이터가 없는 새 모드는 기본값 설정을 마친 뒤 `OnJoinedExistingGame()` 호출을 받습니다. [저장 시스템](index.md)을 참조하세요.

## 모드 이름 변경

고정 `id`를 유지하세요. ID를 변경할 때는 `manifest.json`의 `legacy_save_id`에 이전 ID를 지정합니다. 이전 ID는 로드된 컬렉션에 없어야 하며 모드 하나만 이 ID를 선언할 수 있습니다. 현재 ID의 슬롯이 이미 있으면 휴면 상태라도 우선합니다.

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "0.1.0",
  "legacy_save_id": "old_mod_id",
  "sources": ["src/**/*.cs"]
}
```

## 모드 작성 규칙

- `manifest.json`에는 `0.1.0`과 같은 숫자 버전을 사용하세요. 값은 `ModManifest.Version` → `IModInfo.Version` → `ModMetadata.ModVersion` 순으로 전달됩니다.
- 모드마다 `IModSaveable`을 하나 구현하세요. 코어가 `ModId`, `ModName`, `ModVersion`을 채웁니다. 모드는 `MinCoreVersion`, 선택 항목인 `CustomData`, `Data`를 설정합니다.
- `bool OnLoad(ModSlot, out string)`을 구현해 불러오기 실패를 명시적으로 보고하세요. 이전 방식인 `OnLoadVoid`는 예외로 실패를 알립니다.
- `DataBlob` 블록마다 버전을 두고, 없는 키는 초기값으로 처리하며, 모드 상태가 호출 순서에 의존하지 않게 하세요.
