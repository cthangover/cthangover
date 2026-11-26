# 共通シナリオ条件

`condition:` はシナリオを開始できるか決めます。同じ構文を `when`、`option … if=`、RPG オブジェクトの状態、マップイベントで使えます。空条件は真です。構文エラーはログに記録され、偽になります。

## クエスト条件

`quests_base` がクエスト条件を提供します。クエスト ID とメンバー名は正確に指定します。クエストが存在しない場合は偽です。

| 式 | 意味 |
| --- | --- |
| `QuestId.hasTag("tag")` | クエストにタグがあります。 |
| `QuestId.notHasTag("tag")` | クエストが存在し、タグがありません。 |
| `QuestId.IsActive` | クエストの状態が `Progress` です。 |
| `QuestId.Status <op> N` | 状態を数値で比較します。`NotStarted` = 0、`Progress` = 1、`End` = 2。 |
| `QuestId.DataStatus <op> N` | クエストの数値進捗を比較します。 |

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks
```

次のムラカミのシナリオは狼戦の後、ボス勝利のタグが付く前に条件を満たします。他の条件を満たすイベントと一緒にキューに入ります。`priority` が順序を決め、`after:` の依存先は先に置かれます。[シナリオ](../../)を参照してください。

## ストーリーフラグ

`flag door open` または `ScenarioCondition.SetFlag` でフラグを設定します。フラグは保存され、新しいゲームでリセットされます。`set` と `cset` は別の会話変数を作ります。[式](../../expressions.md)を参照してください。

```scenario
condition: door_unlocked == "true"
condition: counter >= 3
condition: self.done == 1
```

両側を整数として読める場合は、すべての比較演算子が使えます。それ以外は完全一致の `==` と `!=` を使えます。フラグがなければ `!=` は真で、それ以外は偽です。

`self.done` は対象インスタンスの `done` フラグを読みます。マップイベントのスコープは `<map>/<local_id>`、保存キーは `<scope>:done` です。背景シナリオではアンカー役がスコープを決めます。スコープ外の `self.` はエラーです。[RPG イベント](../../../../rpg/events.md)と[背景シナリオ](../../background.md)を参照してください。

## 条件の組み合わせ

比較には `==`、`!=`、`>`、`>=`、`<`、`<=` を使います。`true` と `false` は真偽式です。優先順は、否定の `!`、両方を要求する `&&`、いずれかを要求する `||` です。括弧でグループ化できます。

```scenario
condition: !AwakeningQuest.hasTag("tutorial_done") && (AwakeningQuest.hasTag("woke_up") || AwakeningQuest.hasTag("in_alley"))
condition: AwakeningQuest.Status >= 2
condition: MainQuest.DataStatus >= 10
condition: AwakeningQuest.hasTag("met_marao") && boss_battle == "done"
```

## Mod が提供する条件

| 式 | Mod と用途 |
| --- | --- |
| `item('money/coin') >= 5` | `items_base` が所持数を調べます。 |
| `stat(cha) >= 5`, `stat('hero', cha) >= 5` | `stats_base` がプレイヤーか指定キャラクターの能力値を読みます。 |
| `level() >= 2`, `level('hero') >= 2` | `stats_base` がレベルを調べます。 |
| `archetype(warrior)`, `archetype('hero', warrior)` | `stats_base` がクラスを調べます。 |
| `equipped('classic/iron_sword')` | `equipment` が装備を調べます。任意の最初の引数でキャラクターを指定します。 |
| `near("guard", "player", 4)`, `can_hear("guard", "source")` | `npc_barks_base` が背景シナリオの役割を使って距離や聴覚を調べます。 |

`get_condition_name()` と `evaluate(flags, args)` を持つスクリプトで `gds.is_rain` などを登録できます。共通のクエストパーサーより先に調べます。引数は文字列インデックスで取得します。[GDScript 条件](../../../../src/gdscript/conditions.md)を参照してください。
