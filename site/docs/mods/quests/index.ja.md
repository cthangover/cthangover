# クエスト

`quests_base` はジャーナルを追加し、クエストの状態、段階番号、タグを記録します。シナリオは値の変更と条件判定に使えます。

## 定義とジャーナル

`Kind: quest` ファイルの `Items` にクエスト定義を入れます。固定の `Id`、ローカライズキーの `Name`、必要なら段階番号を説明キーに対応づける `StatusToDescription` を指定します。例は `mods/cthangover_game/quests/quests.json` からです。

```json
{
  "Kind": "quest",
  "Items": [
    {
      "Id": "AwakeningQuest",
      "Name": "quest/awakening",
      "StatusToDescription": {
        "0": "quest/awakening/0",
        "1": "quest/awakening/1",
        "2": "quest/awakening/2",
        "3": "quest/awakening/3",
        "4": "quest/awakening/4",
        "5": "quest/awakening/5"
      }
    },
    {
      "Id": "OldHouseQuest",
      "Name": "quest/old_house"
    }
  ]
}
```

翻訳は MOD の `locale/` に置きます。ジャーナルは `NotStarted` を表示せず、現在の段階を表示し、済んだ段階に取り消し線を付けます。例の `OldHouseQuest` のように説明がなくても表示できます。

## 状態と段階

`QuestBase.Status` は `NotStarted`（`0`）が未開始、`Progress`（`1`）が進行中、`End`（`2`）が完了です。`quest.set_status` は名前の大文字小文字を区別しません。段階は `QuestData.Status` にある別の整数で、`quest.set_data_status level=N` で変更します。それぞれのコマンドは担当するフィールドだけを変えます。

```scenario
action quest.set_status quest_id=AwakeningQuest status=Progress
action quest.set_data_status quest_id=AwakeningQuest level=3
action quest.set_status quest_id=AwakeningQuest status=End
action quest.set_status quest_id=OldHouseQuest status=Progress
action quest.send_notification quest_id=OldHouseQuest
```

例は Cthangover のプロローグからの抜粋です。通知アクションはジャーナル更新の翻訳済みバナーを表示し、クエストの状態はそのままです。

## タグ、条件、戦闘

`quest.add_tag` と `quest.remove_tag` には `quest_id` と `tag` を指定します。ジャーナルに表示するタグのキーは `{Name}/tag/{tag}` です。例は `quest/meeting/murakami/tag/wolf_battle` です。

`mods/cthangover_murakami/scenarios/murakami/meeting/murakami_meeting_after_battle.scenario` は次の条件を使います。オオカミ戦のタグがあり、ボス戦のタグがまだないときに成立します。

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

`turn_battle_base` のクエスト連携では、`battle.init` に `quest_id` を指定すると勝利時に `new_tag` を追加できます。例では `Battle` に切り替えて戦闘を開始します。

## イベントとセーブ

| イベント | ペイロード |
|---|---|
| `quest_status_changed` | `quest_id`, `old_status`, `new_status` |
| `quest_tag_changed` | `quest_id`, `tag`, `added` |

状態イベントは状態が変わったときに送ります。`new_status` はサービスに渡した文字列なので、大文字小文字を無視して比較できます。タグイベントも実際の変更時に発行されます。未知の ID を変更しようとするとログに出して処理を飛ばします。

`quests_base` は状態、段階、タグを `Quests` ブロブに保存します。ファクトリは ID で復元します。見つからないクエストの記録は `Unresolved` に保ち、MOD が戻ったときに復元できるようセーブにも書き戻します。ニューゲームでクエストをリセットします。C# でクエストが存在しない可能性があれば、`Get(id)` の前に `IQuestService.Exists(id)` を使います。

- [シナリオの条件](../scenes/scenarios/dsl/conditions/)
- [イベントバス](../events/)
