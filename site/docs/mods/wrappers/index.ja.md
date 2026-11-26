# UI パネル、オーバーレイ、テンプレート

`manifest.json` の `ui` 配列で UI を宣言します。`UiHost` が `Control` をルートとする `.tscn` を構築します。`panel` にはツールバーボタンがあり、`overlay` は入場時やコード、アクションから表示できます。

## パネルとオーバーレイの例

パネルは `mods/map_base/manifest.json` からの例です。ボタンには UI アイコンと翻訳済みツールチップがあります。[マップと移動ゾーン](../map/)を参照してください。

```json
{
  "ui": [
    {
      "id": "map",
      "kind": "panel",
      "slot": "ModBeforeUIPanel",
      "scene_path": "scenes/ui/map_widget.tscn",
      "button": {
        "icon": "map",
        "locale": "ui/map/title",
        "index": 10
      },
      "priority": 10
    }
  ]
}
```

オーバーレイは `mods/cooking/manifest.json` からの例です。調理台は最初に使うと保持され、初期状態では非表示です。食料パネルは台所に入ると表示され、退出時に破棄されます。

```json
{
  "ui": [
    {
      "id": "cooking_workbench",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "ModLastPanel",
      "scene_path": "scenes/cooking_panel.tscn",
      "once": true,
      "show_on_start": false,
      "priority": 10
    },
    {
      "id": "ration_stats",
      "kind": "overlay",
      "scene": "home_kitchen",
      "slot": "Lastground",
      "scene_path": "scenes/ration_statistics_panel.tscn",
      "once": false,
      "show_on_start": true,
      "priority": 20
    }
  ]
}
```

## 項目

| 項目 | 意味 |
| --- | --- |
| `id` | 有効なコレクション全体で一意の ID を使います。ホストの検索とキャッシュに使われます。 |
| `kind` | ツールバーボタンには `panel`、ボタンなしの要素には `overlay`。 |
| `scene` | 任意の論理シーン ID。指定した場合はそのシーンで使用でき、退出時に非表示または解放されます。 |
| `slot` | マニフェストに必要なアンカー名。一時オーバーレイはそのノードに付けます。パネルと `once` オーバーレイは永続ホスト層を使います。 |
| `scene_path` | Mod ルートからの `.tscn` パス。ルートは `Control` が必要です。[実行時 TSCN](../scenes/tscn-runtime/)を参照してください。 |
| `once` | 現在のホストにオーバーレイを保持します。`false` ならシーン付きのオーバーレイを退出時に解放します。パネルは常に `once` 相当です。 |
| `show_on_start` | 入場時に表示します。シーンを指定していなければシェルの準備時に表示します。 |
| `priority` | Mod 内の登録順。既定値は 10、同値なら ID 順です。 |
| `button` | パネルに必須で、オーバーレイには指定できません。`icon`、`locale` と任意の `index` を指定します。ボタンはインデックス、Mod 順、ID の順に並びます。 |

`UiRegistry` は不正な宣言をログに残して飛ばします。シナリオから `cooking_workbench` を切り替えるには、先に会話変数 `name` を設定します。[シナリオアクション](../scenes/scenarios/actions/)を参照してください。

```scenario
set name cooking_workbench
action ui.toggle_panel
```

## シーンイベント

シーンキューには `.scenario` か `[SceneEvent]` の C# クラスを追加します。[イベントバス](../events/)からシーンのライフサイクルを購読できます。[シーン](../scenes/)と[シーンイベントのメタデータ](../metadata/)を参照してください。

## 従来の `.wrappertmpl`

`WrapperTemplateResolver` はロードした Mod の `wrappers/` を再帰的に読みます。`WrapperTemplates.Collect()` は `ModId`、拡張子なしの `Name`、元のテキスト `Content` を返します。Mod から明示的に扱えます。従来の `subscriptions` はテンプレートをシーンに関連付けません。

## C# でウィジェットを構築

`ui_base` の `Cthangover.Mods.Interface.Base.Lists.ModWidget` を継承し、`Construct()` をオーバーライドします。`UiHost` は `IUiLazyConstruct` の `EnsureConstructed()` を呼びます。手動生成では表示の前に呼びます。再構築を防ぎ、構築済みならツリーを出るとき `Destruct()` を呼びます。

```csharp
using Cthangover.Mods.Interface.Base.Lists;
using Godot;

public partial class MyPanel : ModWidget
{
    protected override void Construct()
    {
        AddChild(new Label { Text = "Hello from mod!" });
    }
}
```
