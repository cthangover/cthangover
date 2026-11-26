# 모드 저장 API

일반 모드 소스에 공개 `IModSaveable` 클래스를 모드당 하나 구현합니다. `ModAssemblyLoader.RegisterAssembly(assembly, modId)`가 `ModSaveableConsumer`를 호출하고, 이 소비자가 `ModSaveableRegistry`에 핸들러를 등록합니다.

## 핸들러 규약

```csharp
namespace ExampleMod
{
    using Cthangover.Core.Mods;
    using Cthangover.Core.Settings;

    public class CounterSave : IModSaveable
    {
        public static int Visits { get; set; }

        public void OnSave(ModSlot slot)
        {
            // ModId, ModName and ModVersion are already populated.
            slot.Data["Visits"] = new DataBlob(1, Visits);
        }

        public bool OnLoad(ModSlot slot, out string errorMessage)
        {
            errorMessage = null;
            if (slot?.Data == null || !slot.Data.TryGetValue("Visits", out var blob))
                return true;
            if (blob.Version != 1)
            {
                errorMessage = "Unsupported Visits blob version";
                return false;
            }
            Visits = blob.ReadJson<int>();
            return true;
        }

        public void OnJoinedExistingGame()
        {
            // Optional: supply starter state when no slot was restored.
        }
    }
}
```

`CollectSaveData()`는 `OnSave`를 호출하기 전에 `ModId`, `ModName`, `ModVersion`을 채웁니다. 핸들러는 `MinCoreVersion`과 선택 항목 `CustomData`를 설정하고 `Data`를 씁니다. 일반 저장에서 `OnSave`가 예외를 던지면 로그에 남기고 새 슬롯을 건너뜁니다. 상태가 완전해야 하는 재로드 체크포인트는 이 경우 실패합니다.

`DispatchLoad(modData, failedModIds)`는 호환 슬롯을 `OnLoad`에 전달합니다. `false`를 반환하거나 예외가 나면 기존 슬롯을 `LoadFailed`로 보존합니다. 다른 호환 슬롯은 계속 불러옵니다. 기본 `OnLoad`는 기존 `OnLoadVoid`를 부르므로 둘 중 하나를 구현하세요. 마이그레이션은 모드에서 처리하고 핸들러 순서에 의존하지 마세요.

슬롯을 복원한 뒤 `NotifyJoined(restoredModIds)`는 휴면 또는 거부된 슬롯처럼 복원된 데이터가 없는 모드에서 `OnJoinedExistingGame()`을 부릅니다. 새 게임 상태 초기화는 별도로 구현하세요. `OnJoinedExistingGame()`의 기본 동작은 아무것도 하지 않습니다.

## 데이터 블록과 마이그레이션

`TryGetValue`로 없는 키를 처리하고 읽기 전에 `blob.Version`을 확인하세요. 논리 블록별로 버전을 관리하고, 불러올 때 이전 DTO를 변환하며 저장할 때 현재 버전만 씁니다. 변환할 수 없으면 이유와 함께 `false`를 반환하세요. 블록마다 접근 방식을 하나 택하세요. 전체 JSON 쓰기와 개별 키 쓰기는 서로의 데이터를 덮어쓸 수 있습니다.

- JSON은 `new DataBlob(2, data)`와 `ReadJson<T>()`를 사용합니다.
- 키-값은 `SetInt`/`GetInt`, `SetFloat`/`GetFloat`, `SetString`/`GetString`, `SetBool`/`GetBool`을 사용합니다. 키-값을 쓴 뒤 `GetBytes()`를 호출해 바이트를 갱신하고 블록을 슬롯에 넣으세요.
- 바이너리는 `new DataBlob(bytes)` 또는 `SetBytes`/`GetBytes`를 사용합니다.

## 저장 목록 API

| SaveService 멤버 | 용도 |
| --- | --- |
| `SaveDirectory`, `Path` | 활성 게임의 Godot 저장 디렉터리와 실제 경로. |
| `Save(fileName)`, `Load(fileName)` | 활성 게임의 논리 슬롯 저장 또는 로드. |
| `BuildPackage(saveId)`, `ApplyPackage(package, sourceName)` | 메모리에서 저장 패키지 생성 또는 적용. |
| `GameDirectory(gameId)` | 지정한 게임의 저장 디렉터리 조회. |
| `ListSaves(gameId)` | 해당 게임의 모든 저장과 미리보기 조회. |
| `GetSaveSlots(slotCount)` | 빈 슬롯을 포함해 기존 격자 채우기. |
| `ListGamesWithSaves()` | 저장 파일이 있는 게임 목록. |
| `NextSlotName(gameId)` | 다음 사용 가능한 논리 슬롯 이름. |
| `ReadPackage(gameId, fileName)` | 적용 없이 패키지 읽기. |
| `BackupSave(gameId, fileName)` | 저장 백업 만들기. |
| `CopyGameSaves(fromGameId, toGameId)` | 다른 게임으로 저장을 복사하고 기록된 게임 ID 갱신. |
| `LastLoadDormancy` | 마지막 로드의 슬롯 분류 조회. |
| `PurgeDormantData()` | 저장 파일과 세션에서 휴면 슬롯 삭제. |
| `DeleteSave(fileName)` | 활성 게임 슬롯의 JSON과 PNG 삭제. |

게임 저장은 `user://saves/<game_id>/`를 사용합니다. 게임 없이 실행하면 `user://saves/`를 사용합니다. 게임 ID와 슬롯 이름은 파일 시스템에 맞게 정리합니다.

## 미리보기와 썸네일

`RuntimeSerializer.ReadSlotPreview(metadata)`는 코어 슬롯의 `CustomData`에서 `CurrentSceneName`, `GameTime`, `CharacterCount`를 읽습니다. `SaveSlotInfo`는 게임 식별 정보와 저장 시 모드 구성도 제공합니다. [데이터 모델](data-model.md)을 참조하세요.

`SaveScreenshotService.CaptureAndSave(fileName)`는 현재 배경 텍스처를 320×180 PNG로 줄여 JSON 옆에 씁니다. 배경이 없으면 단색을 사용합니다. `LoadScreenshot(fileName)`은 활성 게임에서, `LoadScreenshotFromPath(path)`는 지정 경로에서 PNG를 읽습니다. 파일이 없거나 읽을 수 없으면 `null`을 반환합니다.
