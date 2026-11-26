# シナリオと DSL

`.scenario` ファイルには会話、選択肢、ゲーム内操作のコマンドを書きます。シーンに入ったとき自動実行するには、メタデータのヘッダーと区切り `---` を追加します。インタラクティブオブジェクトや RPG イベントが直接呼ぶスクリプトではヘッダーを省略できます。

## ファイル構成

```scenario
scene: target_scene_name
priority: 10
condition: QuestId.hasTag("tag_name")
save_allowed: true
is_one_run: false
light_use_time: true
---
# Script body starts after ---
background "path/to/bg"
text "- Hello, traveller." key=locale_key first=marao/smile
select "[What do you do?]" key=choice_key
option "Ask about the town" key=opt_1 -> :town
option "Leave" key=opt_2 -> :exit

:town
text "- The town is just down the road." key=town/directions
end

:exit
switch_scene home_outside
end
```

## `---` より前のメタデータ

| 項目 | 型 | 既定値 | 意味 |
| --- | --- | --- | --- |
| `scene` | `string` | — | 対象シーンの ID。シーンイベントとして登録するときに必須です。 |
| `channel` | `string` | `dialog` | `dialog` はメインのシーンキューで、`ambient` は `npc_barks_base` で実行します。[背景 NPC シナリオ](background.md)を参照してください。 |
| `priority` | `int` | `0` | 値が小さいほど先に実行します。条件を満たすシナリオはすべてキューに入れられます。 |
| `after` | `string` | — | このイベントより先に実行するイベントの ID。 |
| `condition` | `expression` | — | 式が真なら実行します。[条件](dsl/conditions/)を参照してください。 |
| `save_allowed` | `bool` | `false` | `save_allowed: true` はシーンでのセーブを許可します。現在のリゾルバーでは有効な真偽値が書かれていれば許可するため、このシナリオで許可しない場合は項目を省略します。 |
| `is_one_run` | `bool` | `false` | 一度きりのシナリオが完了したら ID を記録します。再訪時は同じ ID を飛ばします。 |
| `light_use_time` | `bool` | — | ゲーム内時刻による照明を有効または無効にします。省略時は現在の設定を維持します。 |

## ゲーム中の例

### 既定の台所

```scenario
scene: home_kitchen
priority: 10
---
light_set [{"x":0.6731463,"y":0.4611617,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.13467516,"y":0.3151215,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### Cooking Mod を入れた台所

```scenario
scene: home_kitchen
priority: 5
---
light_set [{"x":0.43052286,"y":0.5760054,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.103702,"y":0.26946074,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit
option "Cook" key=rooms/kitchen/opt_cook -> :cook

:exit
switch_scene home_vestibule
end

:cook
action toggle_cooking_workbench
end
```

優先度 5 の料理シナリオが優先度 10 の元のシナリオより先にキューに入ります。退出を選ぶと玄関に移り、台所の残りのイベントは消えます。シーンを変えずにスクリプトが終わると、次のイベントが実行される場合があります。

### セーブできる寝室

```scenario
scene: home_bedroom
save_allowed: true
priority: 10
---
select "Your bedroom. You can rest here." key=rooms/bedroom/prompt
option "Leave" key=rooms/bedroom/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### 一度きりのインタラクティブイベント

この例は `interactive_base` のテストスイート `interactives` にあります。

```scenario
scene: interactives_test
priority: 10
is_one_run: true
---
interactive_add kitchen_lamp
end
```

ランプのスクリプトが完了すると、次に訪れたときは飛ばされます。

## シナリオの追加と置き換え

シナリオ ID はサブディレクトリによらず `.scenario` を除いたファイル名です。完了履歴、`after:`、Scenario Studio がこの ID を使います。

イベントを追加するには、`my_novel_town_shop` のような一意のファイル名を選び、`scene:` に対象 ID を設定します。他の Mod のシーンも指定できます。

置き換えるには同じ名前を使い、`depends` で元の Mod を指定します。依存 Mod が先にロードされ、対象シーンが変わっても同じ ID の最後の定義が使われます。依存関係のない競合はリソースアトラスに表示されます。

## キューの作成

`dialog` チャンネルでは、シーンのシナリオと `[SceneEvent]` クラスを集め、`priority` 順に並べ、`after:` で参照したイベントを参照元の前に置きます。完了した一度きりのイベントと条件が偽の候補を飛ばし、残りを順にキューに入れます。[シーン](../)を参照してください。
