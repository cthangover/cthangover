# 이벤트 버스

`ModEventBus`는 로드한 모드가 이벤트를 게시하고 게임 상태 변화를 구독하게 합니다. C#은 `ModEvent` 하위 타입을 쓰고 스크립트는 문자열 키와 딕셔너리를 씁니다. 문자열 계층은 Godot 오토로드가 제공합니다.

## C# 구독

```csharp
using Cthangover.Core.Events;
using Cthangover.Core.Utils;

ModEventBus.Subscribe<SceneEnteredEvent>(e =>
{
    GameLogger.Log("MY_MOD", $"Entered {e.SceneName}");
}, priority: 0, modId: "my_mod");
```

`ModEventBus.Subscribe<T>(handler, priority, modId)`를 호출하고 나중에 구독 취소가 필요하면 델리게이트를 보관하세요. `[LifecycleEvent]`는 우선순위 숫자가 낮을수록 먼저 실행합니다. 같은 우선순위와 일반 이벤트는 구독 순서입니다. 게시 스레드에서 동기 실행합니다. 예외는 `EVENT_BUS`에 기록하며 다른 핸들러는 계속 실행합니다.

모드 ID를 전달하면 언로드 때 `ClearForMod(modId)`로 구독을 제거할 수 있습니다. 어셈블리 언로드는 해당 코드 소유의 타입 구독도 제거합니다. 개별 제거에는 `Unsubscribe<T>(handler)`를 사용하세요.

## GDScript와 사용자 정의 이벤트

타입 `Publish`는 C#을 먼저 호출합니다. 메인 스레드에서 오토로드가 있으면 `[EventKey]`가 문자열 계층에도 딕셔너리를 보냅니다. 상속 속성을 포함한 null 아닌 공개 속성이 `snake_case`가 됩니다. 예를 들어 `SceneName`은 `scene_name`입니다. Godot 객체는 참조로 전달합니다. `SenderModId`와 `Tick`은 게시자가 지정하며 기본은 `null`과 `0`입니다.

```csharp
using Cthangover.Core.Events;

[EventKey("my_mod_ready")]
public sealed class MyReadyEvent : ModEvent
{
    public string Message { get; init; }

    public static void Send(string message)
    {
        ModEventBus.Publish(new MyReadyEvent { SenderModId = "my_mod", Message = message });
    }
}
```

```gdscript
func on_mod_event_my_mod_ready(data: Dictionary) -> void:
    print(data.get("message", ""))
```

GDScript의 `on_mod_event_<key>(data)`가 해당 키에 자동 등록됩니다. 문자열 계층은 등록 순서로 호출합니다. `ctx.PublishEvent(key, data)`는 문자열 구독자에게 바로 보냅니다. C#에서는 `ModEventBus.Instance.Subscribe(key, callable, modId: ...)`로 구독할 수 있습니다. [GDScript 수명 주기](../src/gdscript/lifecycle.md)를 참조하세요.

## 게임 시스템 이벤트

| 타입과 키 | 발생 시점 |
| --- | --- |
| `SceneExitedEvent`, `SceneEnteredEvent`<br>`scene_exited`, `scene_entered` | 논리 장면 퇴장과 입장. 입장에는 `scene_name`과 `root`가 있습니다. |
| `ShellReadyEvent`<br>`shell_ready` | UI 셸 준비 완료. `root`를 전달합니다. |
| `BattleStartedEvent`, `BattleEndedEvent`<br>`battle_started`, `battle_ended` | `turn_battle_base`의 전투 시작과 종료. 종료는 `victory` 또는 `defeat` 같은 `result`를 알립니다. |
| `CharacterDiedEvent`, `CharactersDefeatedEvent`<br>`character_died`, `characters_defeated` | 전투 캐릭터 사망 또는 그룹 격파. 영입은 그룹 이벤트를 구독합니다. |
| `QuestStatusChangedEvent`, `QuestTagChangedEvent`, `QuestDataStatusChangedEvent`, `QuestStateRestoredEvent`<br>`quest_status_changed`, `quest_tag_changed`, `quest_data_status_changed`, `quest_state_restored` | 퀘스트 상태, 태그, 숫자 진행도의 변경. 숫자 이벤트는 `old`와 `new`를 전달합니다. 저장 복원 이후에는 `QuestStateRestoredEvent`를 게시합니다. |
| `FlagChangedEvent`, `InteractiveStateChangedEvent`, `MapZoneChangedEvent`<br>`flag_changed`, `interactive_state_changed`, `map_zone_changed` | 스토리 플래그나 지도 구역이 바뀌거나 상호작용 오브젝트가 제거됐습니다. |
| `ConditionStateChangedEvent`<br>`condition_state_changed` | 공통 조건이 읽는 상태가 바뀌었습니다. 변경 도중 도착할 수 있으므로 나중에 읽으세요. |
| `InventoryChangedEvent`, `TimeTickEvent`<br>`inventory_changed`, `time_tick` | 인벤토리 또는 게임 내 시간이 바뀌었습니다. |
| `NewGameStartedEvent`<br>`new_game_started` | 새 게임이 초기화되었습니다. |
| `DialogEndedEvent`<br>`dialog_ended` | 대화가 끝났습니다. 소유 이벤트가 있으면 `locker_id`를 전달합니다. `dialog_id`는 현재 설정하지 않습니다. |
| `NotificationRequestedEvent`<br>`notification_requested` | 알림을 요청했습니다. |
| `ModLoadedEvent`, `ModResourcesReadyEvent`<br>`mod_loaded`, `mod_resources_ready` | 모드 로드 또는 리소스 준비. |
| `ScenarioContentChangedEvent`, `ModSetReloadedEvent`<br>`scenario_content_changed`, `mod_set_reloaded` | 정의 변경 또는 재로드가 끝났습니다. 다시 구성하기 전에 `applied`를 확인하세요. |
| `BarkSpeechEvent`<br>`npc_speech` | 대사가 시작되거나 종료되거나 중단됐습니다. [배경 NPC 시나리오](../scenes/scenarios/background.md)를 참조하세요. |

`scene_entered`에는 배경과 환경음이 우선순위 0과 5, `audio_base`가 10에 음악을, `UiHost`가 30에 장면 UI를 처리합니다. `SceneManager`는 장면 전환 중 큐를 구성합니다. `SceneComposedEvent`가 후보 처리 결과를 알립니다.

`DialogStartedEvent`, `RecruitJoinedEvent`, `RecruitLeftEvent`는 코드에 선언됩니다. 현재 엔진은 게시하지 않습니다.
