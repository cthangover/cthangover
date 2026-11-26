# 저장 데이터 모델

## 저장 패키지

| 필드 | 타입 | 의미 |
| --- | --- | --- |
| `SaveId` | `string` | `slot_1`과 같은 논리 저장 이름. |
| `Timestamp` | `DateTime` | UTC 저장 시간. |
| `CoreVersion` | `string` | 저장을 작성한 코어 버전. |
| `ModData` | `Dictionary<string, ModSlot>` | 코어와 활성 모드의 슬롯. 소유자 ID를 키로 사용합니다. |
| `Game` | `SaveGameInfo` | 게임 ID, 이름, 버전과 로드 순서대로 기록한 모드 ID와 버전. 게임 없이 저장하면 `null`입니다. 이전 ID는 현재 매니페스트에서 읽습니다. |
| `Dormant` | `Dictionary<string, ModSlot>` | 보존한 휴면 또는 비호환 슬롯. 휴면 슬롯이 없으면 `null`. |

## 코어 슬롯

| 블록 키 | 타입 | 의미 |
| --- | --- | --- |
| `Time` | `long` | 분 단위의 게임 내 시각. |
| `Lamp` | `Dictionary<string, float>` | 실수 값 `Radius`와 `Influence`. |
| `ActionPool` | `List<string>` | 유지되는 행동 카드 ID. |
| `Skills` | `List<string>` | 해금한 스킬 ID. |
| `CompletedScenarios` | `List<string>` | 완료한 시나리오 ID. |
| `MapZones` | `MapZoneStateData` | 월드맵 표시 여부와 접근 상태 덮어쓰기. |
| `Flags` | `Dictionary<string, string>` | 전역 플래그와 `<map>/<event>:<name>` 같은 범위 지정 플래그. |

## 모드별 슬롯

| 모드 ID | 블록 키 | 의미 |
| --- | --- | --- |
| `characters_base` | `Characters`, `BattleSet` | 파티 기록과 전투 참가자 ID. |
| `items_base` | `Inventory`, `Recipes`, `Storage`, `Instances` | 아이템 수량, 습득한 제작법, 보관함과 고유 아이템 인스턴스. 해석할 수 없는 데이터도 보존합니다. |
| `quests_base` | `Quests` | 퀘스트 상태와 식별하지 못한 기록. |
| `rpg` | `Position` | 현재 RPG 지도와 위치. |
| `stats_base` | `Stats` | 능력치와 성장 상태. |
| `equipment` | `Worn` | 장착한 아이템. |
| `recruiting` | `Recruits` | 영입 목록. |
| `npc_barks_base` | `History` | 이미 재생한 배경 대사와 남은 재사용 시간. |
| `map_battle` | `Encounter` | 명령 사이의 조우 상태와 완료한 전투 기록. |
| `fog2d_base` | `RememberedScenes` | 장면별로 기억한 모습. |
| `exploration_base` | `Exploration` | 탐험한 셀. |

각 소유자는 `IModSaveable`을 통해 자기 슬롯을 씁니다. 이전 `__core__`의 캐릭터, 인벤토리, 퀘스트 데이터는 명시적 마이그레이션이 필요합니다. `turn_battle_base`의 진행 중인 조우와 동시 대사의 실행 위치는 임시 상태입니다.

## 슬롯 메타데이터

`ModSlot`에는 검증용 `Metadata`(`ModMetadata`)와 이름 있는 블록을 위한 `Data`(`Dictionary<string, DataBlob>`)가 있습니다. 코어는 식별 정보와 휴면 상태를 설정합니다. 모드는 `MinCoreVersion`, 선택 항목 `CustomData`, 자체 블록을 설정합니다.

| 필드 | 타입 | 의미 |
| --- | --- | --- |
| `ModId` | `string` | `IModInfo.Id`에서 가져온 모드 ID. |
| `ModName` | `string` | `IModInfo.DisplayTitle`에서 가져온 표시 이름. |
| `ModVersion` | `string` | 로드한 모드의 버전으로, 보통 `manifest.json`에서 읽습니다. |
| `MinCoreVersion` | `string` | 호환되는 최소 코어 버전. |
| `Dormant` | `bool` | 슬롯이 휴면 상태인지 여부. |
| `DormantReason` | `string` | `NotLoaded`, `Downgrade`, `CoreTooOld`, `LoadFailed` 중 하나. |
| `DormantSince` | `DateTime?` | 처음 휴면 상태가 된 날짜. |
| `CustomData` | `string` | 문자열로 저장한 선택 JSON. |

## 버전이 있는 데이터 블록

`DataBlob`에는 `Version`과 바이트 데이터가 들어 있습니다. 논리 블록마다 별도로 버전을 두고 접근 방식을 하나만 사용하세요.

| 접근 방식 | API |
| --- | --- |
| 키-값 | `GetInt`/`SetInt`, `GetFloat`/`SetFloat`, `GetString`/`SetString`, `GetBool`/`SetBool` |
| JSON | `ReadJson<T>()`, `WriteJson<T>(data)` |
| 바이너리 | `GetBytes()`, `SetBytes(byte[])` |

```csharp
new DataBlob();                          // version=1, empty
new DataBlob(version: 2);               // version=2, empty
new DataBlob(version: 2, myObject);      // version=2, serialises myObject as JSON byte payload
new DataBlob(rawBytes);                  // version=1, stores raw bytes
```

`Payload`는 `byte[]`입니다. `null`을 넣으면 빈 배열이 됩니다. 직렬화 전에 `GetBytes()`를 호출하면 키-값 변경이 바이트에 반영됩니다. `Payload`를 직접 읽으면 반영되지 않습니다.

## 저장 목록 미리보기

`__core__`의 `CustomData`에 `CurrentSceneName`, `GameTime`, `CharacterCount`가 JSON으로 저장됩니다. 불러온 뒤 기록된 장면으로 이동합니다. `RuntimeData.CurrentScene`은 실행 중에 결정합니다. `SaveService.ListSaves(gameId)`와 기존 `GetSaveSlots(slotCount)`는 미리보기를 `SaveSlotInfo`로 제공합니다.

| 필드 | 타입 | 의미 |
| --- | --- | --- |
| `FileName` | `string` | `slot_1`과 같은 논리 슬롯 이름과 파일 식별자. |
| `SaveTime` | `DateTime` | UTC 시간. 빈 슬롯은 `DateTime.MinValue`. |
| `SceneName` | `string` | 미리보기의 장면 이름. 없으면 `unknown`. |
| `ScreenshotPath` | `string` | 선택 PNG 썸네일의 Godot 경로. |
| `HasScreenshot` | `bool` | 썸네일이 있는지 여부. |
| `IsEmpty` | `bool` | 빈 자리 표시자인지 여부. |
| `GameTime` | `long` | 분 단위 게임 내 시간. |
| `CharacterCount` | `int` | 저장할 때의 캐릭터 수. |
| `GameId, GameName` | `string` | 게임 ID와 표시 이름. |
| `Mods` | `List<SaveGameMod>` | 저장된 모드 구성. |
| `LampPercent` | `float` | 현재 자리 표시 값 `0f`. |
