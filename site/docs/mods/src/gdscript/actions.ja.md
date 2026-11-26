# シナリオアクション

`gd_sources` に含まれるスクリプトに `get_name()` と `run(ctx)` を実装します。ローダーはスクリプトが返す空でない名前でアクションを登録します。シナリオが呼び出すと、`run(ctx)` は `GDActionContext` を受け取ります。

## 最小のアクション

スクリプトを `scripts/greet.gd` として保存します。

```gdscript
extends RefCounted

func get_name():
    return "my.hello"

func run(ctx):
    ctx.Log("EVENT", "Hello from GDScript!")
```

`.scenario` ファイルから呼び出します。

```scenario
action my.hello
```

## 引数を受け取るアクション

```gdscript
extends RefCounted

func get_name():
    return "my.announce"

func run(ctx):
    var name = ctx.GetParam("name")
    var count = ctx.GetParam("count")
    if not name:
        name = "Unknown"
    if not count:
        count = "1"
    ctx.Log("EVENT", "Announcing: " + name + " x" + count)
```

```scenario
action my.announce name=Marao count=3
```

## アクションコンテキスト

| メンバー | 型 | 説明 |
| --- | --- | --- |
| `GetParam(name)` | `string` | シナリオ変数を取得します。`key=value` で渡された引数も取得できます。値がない場合と空の場合は未設定として扱います。 |
| `Log(category, msg)` | `void` | デバッグメッセージを出力します。 |
| `LogWarning(category, msg)` | `void` | 警告を出力します。 |
| `Quests` | `GDQuestService` | クエストの照会と、状態、進捗、タグの変更を行います。 |
| `Character` | `GDCharacterService` | パーティーの編成変更やスキルの解放を行います。 |
| `Lighting` | `GDLightingService` | 照明とゲーム内時刻の使用を制御します。 |
| `Scene` | `GDSceneNodeService` | シーンノードを生成・削除します。 |
| `Inventory` | `GDInventoryService` | インベントリの照会と変更を行います。 |
| `ModRegistry` | `GDModRegistryService` | ロード済みの Mod を照会します。 |
| `PublishEvent(key, data)` | `void` | グローバルイベントバスにイベントを送信します。[イベント](../../events/)を参照してください。 |

## サービスのメソッド

### GDQuestService

| メソッド | 説明 |
| --- | --- |
| `Exists(id)` | クエストが登録されているか確認します。 |
| `SetStatus(id, status)` | クエストの状態を設定します。例は `"Progress"` と `"End"` です。 |
| `SetDataStatus(id, level)` | 進捗の数値を設定します。 |
| `AddTag(id, tag)` | シナリオ条件で使うタグを追加します。 |
| `RemoveTag(id, tag)` | タグを削除します。 |
| `SendNotification(id)` | クエスト更新の通知を表示します。 |

```gdscript
func run(ctx):
    var qid = ctx.GetParam("quest_id")
    if ctx.Quests.Exists(qid):
        ctx.Quests.SetStatus(qid, "Progress")
        ctx.Quests.AddTag(qid, "started_by_gd")
        ctx.Quests.SendNotification(qid)
```

### GDCharacterService

| メソッド | 説明 |
| --- | --- |
| `AddToParty(type)` | プレイヤーのパーティーにキャラクターを加えます。 |
| `SendNotification(type)` | 新メンバーの通知を表示します。 |
| `AddSkill(id)` | ID でスキルを解放します。 |

### GDLightingService

| メソッド | 説明 |
| --- | --- |
| `ClearDepthMap()` | 照明の深度マップとアルベドマップをリセットします。 |
| `SetUseTime(useTime)` | 時刻による照明の変化を有効または無効にします。 |

### GDSceneNodeService

| メソッド | 説明 |
| --- | --- |
| `Instantiate(scenePath, nodeName)` | PackedScene をロードし、名前付きノードをシーンツリーに加えます。 |
| `Remove(nodeName)` | 名前で指定したノードを削除して解放します。 |

### GDInventoryService

| メソッド | 説明 |
| --- | --- |
| `HasItem(id)` | アイテムを持っているか確認します。 |
| `CheckCount(id)` | 全スロットにあるそのアイテムの合計を返します。 |
| `Add(id, count)` | アイテムを追加します。既定の個数は 1 です。 |
| `Remove(id, count)` | アイテムを取り除きます。成功時は `true` を返します。既定の個数は 1 です。 |

インベントリでは [GDItem](items.md) を受け取る `HasItemByItem(item)`、`CheckCountByItem(item)`、`AddByItem(item, count)`、`RemoveByItem(item, count)` も使えます。

### GDModRegistryService

| メソッド | 説明 |
| --- | --- |
| `IsLoaded(modId)` | Mod がロードされているか確認します。 |
| `GetOrderedModIds()` | ロード順に Mod ID を返します。 |

## アクションの完全な例

```gdscript
extends RefCounted

func get_name():
    return "my.quest_and_char"

func run(ctx):
    var quest = ctx.GetParam("quest_id")
    var hero = ctx.GetParam("hero")

    ctx.Quests.SetStatus(quest, "Progress")
    ctx.Quests.AddTag(quest, "gds_managed")
    ctx.Quests.SendNotification(quest)

    ctx.Character.AddToParty(hero)
    ctx.Character.SendNotification(hero)

    if ctx.ModRegistry.IsLoaded("cthangover_game"):
        ctx.Log("EVENT", "cthangover_game is loaded")
```
