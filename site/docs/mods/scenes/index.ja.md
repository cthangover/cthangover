# シーン

論理シーンはロケーション ID を初期リソースやイベントと関連付けます。`switch_scene` は指定 ID に移動します。Godot シーンと登録済みルートも同じコマンドを使い、`GodotSceneService` がロードします。

## シーン定義

例は `mods/cthangover_game/scenes/home_kitchen.json` です。

```json
{
  "name": "home_kitchen",
  "defaultBackground": "home/kitchen",
  "defaultAmbient": "",
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario"
}
```

| 項目 | 意味 |
| --- | --- |
| `name` | `switch_scene` が参照する一意のシーン ID。 |
| `defaultBackground` | `backgrounds/` を基準とする拡張子なしの ID、またはその配列。複数ある場合は入場時にランダムで一つ選びます。 |
| `defaultAmbient` | `sounds/` を基準とするループ音の ID。空または null なら環境音が止まります。音楽は別に選択されます。[プレイリスト](../musics/playlists/)を参照してください。 |
| `defaultScenario` | Mod ルートを基準とする `.scenario` のパス。候補イベントがない場合だけ使います。ローダーは Mod のファイルプロバイダーを検索します。 |
| `shell` | Mod が登録したシェルの種類を任意で指定します。既定値は `2d` です。 |
| `saveAllowed` | `true` にすると、セーブを許可するシナリオがない場所でも保存できます。 |

## 移動

`switch_scene` を直接呼ぶか、`option` の分岐先で呼びます。

```scenario
switch_scene home_vestibule
end
```

```scenario
select "[Where to?]" key=home_outside/prompt
option "Enter the house" key=home_outside/opt_enter -> :enter
option "To the town" key=home_outside/opt_town -> :town

:enter
switch_scene home_vestibule
end

:town
switch_scene town_entry
end
```

## シーンに入るとき

論理シーンに入るとき、エンジンは直前のシーンの `scene_exited` を発行し、イベントキューを空にして次の候補を集めます。[イベントバス](../events/)に `scene_entered` を発行し、購読者が既定の背景（優先度 0）、環境音（5）、`audio_base` がある場合は音楽（10）を設定します。

エンジンは `dialog` チャンネルの `.scenario` と `[SceneEvent]` を付けた C# クラスを合わせます。イベントは `priority` の昇順、同値なら ID 順です。`after:` で参照されたイベントは参照元より前に置かれます。

完了済みの一度限りのシナリオと `condition:` を満たさない候補は飛ばされます。残ったイベントは順にキューに入ります。先頭のイベントがシーンを切り替えると、キューは空になります。`defaultScenario` は絞り込み前から候補がない場合に使われます。条件を満たさない場合の予備イベントは、後に並ぶイベントに対応する条件を設定します。

たとえば `cooking` は優先度 5 の台所メニューを追加し、優先度 10 の `cthangover_game` の台所シナリオより先に実行します。退出すると `home_vestibule` に移り、残りの台所イベントはキューから消えます。

## ロケーションの追加

1. `scenes/{name}.json` を作成し、使用する背景と音声を追加します。
2. `scene: {name}` の `.scenario` を追加するか、登録イベントがなければ `defaultScenario` を使います。インタラクティブオブジェクトだけの場所では両方とも省略できます。
3. 既存のシナリオに `switch_scene {name}` を追加して、新しい場所へ移動できるようにします。
4. コードによるイベントには `[SceneEvent]` を付けた C# クラスを使います。[シーンイベントのメタデータ](../metadata/)を参照してください。
5. パネルやオーバーレイをこの場所だけに表示するには、`manifest.json` の `ui` 項目で `"scene": "{name}"` を指定します。
