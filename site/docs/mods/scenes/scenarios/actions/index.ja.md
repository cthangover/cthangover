# シナリオアクション

`action` はシナリオからゲーム機能を呼び出します。カーネルと有効な Mod がアクションを提供します。C# では `IScenarioAction`、GDScript では `get_name()` と `run(ctx)` を実装します。

## アクションを呼ぶ

```scenario
action namespace.action_name param1=value1 param2=value2
```

`key=value` は `=` の前後に空白を入れずに書きます。名前付き引数は会話変数になり、アクションから `GetParam` で取得できます。DSL は `name` と `key` を予約しているので、アクションがこれらを使う場合は変数を別に設定します。未登録や例外はログに記録され、シナリオは続きます。

## 戦闘を準備する

```scenario
background "town/meetingmurakami/00031-3535505844"
action battle.set_core core=card_battle
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

これらは `turn_battle_base` が提供します。先に背景を設定します。`battle.set_core` は `card_battle`、`ff_battle` などロード済みのコアを大文字小文字も含めて指定します。`battle.init` で準備し、`switch_scene Battle` で戦闘に入ります。`scene` は戻り先、`enemies` は敵 ID のコンマ区切りです。

`quest_id` と `new_tag` は任意です。クエスト連携をロードしている場合、勝利時にタグが付きます。

## よく使うアクション

| アクション | 会話変数 | 用途 |
| --- | --- | --- |
| `party.add` | `id` | テンプレートからキャラクターをパーティーに追加します。 |
| `character.send_notification` | `type` | 新しいメンバーの通知を表示します。 |
| `character.add_skill` | `skill_id` | スキルを付与し、`GrantsAction` があれば行動カードをプールに加えます。 |
| `quest.set_status` | `quest_id`, `status` | クエスト状態に `NotStarted`、`Progress`、`End` を指定します。大文字小文字は区別しません。 |
| `quest.set_data_status` | `quest_id`, `level` | クエストの数値進捗を設定します。 |
| `quest.add_tag` | `quest_id`, `tag` | クエストタグを追加します。 |
| `quest.remove_tag` | `quest_id`, `tag` | クエストタグを削除します。 |
| `quest.send_notification` | `quest_id` | クエスト更新を通知します。 |
| `scene.instantiate` | `path`, `name` | Godot の `PackedScene` を名前付きノードとして生成します。 |
| `scene.remove_object` | `name` | 名前付きノードを削除します。 |
| `ui.toggle_panel` | `name` | シーンの `Control` を名前で、またはマニフェストの `ui` を ID で切り替えます。下の Cooking の例を参照してください。 |
| `lighting.clear_map` | — | 照明の深度マップとアルベドマップを消去します。 |
| `map.open_zone` / `map.close_zone` | `zone_id` | ワールドマップのゾーンへの移動を許可または禁止します。 |
| `map.show_zone` / `map.hide_zone` | `zone_id` | ゾーンを表示または非表示にします。変更は保存されます。 |

```scenario
set name cooking_workbench
action ui.toggle_panel
```

Cooking には `action toggle_cooking_workbench` もあります。全項目は[アクション引数一覧](catalog.md)を参照してください。

## アクションを書く

アセンブリコンシューマーは C# アクションを自動登録します。明示的な連携には `ScenarioActionFactory.Instance.RegisterAssembly(assembly, modId)` を使えます。同名ではロード順が後の Mod が優先されます。先の Mod の GDScript が後から登録されても同じです。新しい名前には Mod の接頭辞を付けてください。

`IActionContext` でゲームのサービスとログを使えます。`GetParam` は文字列を返すので、数値の変換と未設定値の処理が必要です。`manifest.json` に C# のソースを設定します。スクリプトには `gd_sources` を使い、[GDScript のアクションコンテキスト](../../../src/gdscript/actions.md)を参照してください。

```csharp
using Cthangover.Core.Actions;

public class TreasureAction : IScenarioAction
{
    public string Name => "my_mod.treasure";

    public void Run(IActionContext ctx)
    {
        var itemId = ctx.GetParam("item");
        if (string.IsNullOrEmpty(itemId) ||
            !int.TryParse(ctx.GetParam("count"), out var count) || count <= 0)
            return;

        ctx.Inventory.Add(itemId, count);
    }
}
```

```scenario
action my_mod.treasure item=food/ration count=5
```
