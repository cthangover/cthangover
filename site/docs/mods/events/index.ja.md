# イベントバス

`ModEventBus` でロード済み Mod がイベントを発行し、ゲーム状態の変更を購読できます。C# は `ModEvent` の派生型、スクリプトは文字列キーと辞書を使います。Godot のオートロードが文字列側を提供します。

## C# で購読する

```csharp
using Cthangover.Core.Events;
using Cthangover.Core.Utils;

ModEventBus.Subscribe<SceneEnteredEvent>(e =>
{
    GameLogger.Log("MY_MOD", $"Entered {e.SceneName}");
}, priority: 0, modId: "my_mod");
```

`ModEventBus.Subscribe<T>(handler, priority, modId)` を呼びます。後で解除する場合はデリゲートを保持します。`[LifecycleEvent]` では優先度の小さいものが先です。同じ優先度や通常イベントは購読順です。発行スレッドで同期実行します。例外は `EVENT_BUS` に記録され、残りは続行します。

Mod ID を渡すと、アンロード時に `ClearForMod(modId)` で購読を解除できます。アセンブリ解放時は所有コードの型付き購読も解除します。個別の解除は `Unsubscribe<T>(handler)` を使います。

## GDScript とカスタムイベント

型付き `Publish` は先に C# を呼びます。メインスレッドでオートロードがあるとき、`[EventKey]` は文字列側にも辞書を送ります。継承分を含む null 以外の公開プロパティは `snake_case` に変換します。例は `SceneName` から `scene_name` です。Godot オブジェクトは参照のまま渡し、`SenderModId` と `Tick` は発行元が設定します。既定は `null` と `0` です。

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

GDScript の `on_mod_event_<key>(data)` は自動で購読されます。文字列側は登録順です。`ctx.PublishEvent(key, data)` は文字列側に直接送ります。C# では `ModEventBus.Instance.Subscribe(key, callable, modId: ...)` も使えます。[GDScript のライフサイクル](../src/gdscript/lifecycle.md)を参照してください。

## ゲームシステムのイベント

| 型とキー | 発行時 |
| --- | --- |
| `SceneExitedEvent`, `SceneEnteredEvent`<br>`scene_exited`, `scene_entered` | 論理シーンに入るか出るとき。入場には `scene_name` と `root` があります。 |
| `ShellReadyEvent`<br>`shell_ready` | UI シェルが準備できたとき。`root` を渡します。 |
| `BattleStartedEvent`, `BattleEndedEvent`<br>`battle_started`, `battle_ended` | `turn_battle_base` の戦闘開始と終了。終了時は `victory` や `defeat` などの `result` を渡します。 |
| `CharacterDiedEvent`, `CharactersDefeatedEvent`<br>`character_died`, `characters_defeated` | 戦闘キャラクターの死亡やグループ撃破。勧誘はグループイベントを使います。 |
| `QuestStatusChangedEvent`, `QuestTagChangedEvent`, `QuestDataStatusChangedEvent`, `QuestStateRestoredEvent`<br>`quest_status_changed`, `quest_tag_changed`, `quest_data_status_changed`, `quest_state_restored` | クエスト状態、タグ、数値の進捗が変わったとき。数値イベントは `old` と `new` を渡します。セーブからの復元後は `QuestStateRestoredEvent` を発行します。 |
| `FlagChangedEvent`, `InteractiveStateChangedEvent`, `MapZoneChangedEvent`<br>`flag_changed`, `interactive_state_changed`, `map_zone_changed` | ストーリーフラグやマップゾーンの変更、またはインタラクティブの削除。 |
| `ConditionStateChangedEvent`<br>`condition_state_changed` | 共通条件が参照する状態の変更。更新途中に届くことがあるため読み取りを遅延します。 |
| `InventoryChangedEvent`, `TimeTickEvent`<br>`inventory_changed`, `time_tick` | インベントリまたは時刻の変更。 |
| `NewGameStartedEvent`<br>`new_game_started` | ニューゲーム用の状態リセット後。 |
| `DialogEndedEvent`<br>`dialog_ended` | 会話の終了。所有イベントがあれば `locker_id` で表します。`dialog_id` は現在未設定です。 |
| `NotificationRequestedEvent`<br>`notification_requested` | 通知の要求。 |
| `ModLoadedEvent`, `ModResourcesReadyEvent`<br>`mod_loaded`, `mod_resources_ready` | Mod ロードまたはリソース準備完了。 |
| `ScenarioContentChangedEvent`, `ModSetReloadedEvent`<br>`scenario_content_changed`, `mod_set_reloaded` | 定義の変更や Mod の再ロード完了。再構築前に `applied` を確認します。 |
| `BarkSpeechEvent`<br>`npc_speech` | セリフの開始、終了、または中断。[背景 NPC シナリオ](../scenes/scenarios/background.md)を参照してください。 |

`scene_entered` では背景と環境音が優先度 0 と 5、`audio_base` が 10 で音楽、`UiHost` が 30 でシーン付き UI を扱います。`SceneManager` はシーン切替中にキューを構築します。`SceneComposedEvent` が候補の結果を通知します。

`DialogStartedEvent`、`RecruitJoinedEvent`、`RecruitLeftEvent` はコードに宣言されています。現在のエンジンでは発行されません。
