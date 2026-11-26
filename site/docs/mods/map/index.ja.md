# ワールドマップと移動先のゾーン

`map_base` は目的地のシーンへ移動できる全画面マップを追加します。MOD がゾーンと初期状態を定義し、シナリオが進行に合わせて開放、封鎖、表示、非表示を設定できます。

## ゾーンのファイル

MOD の `map/` 内に JSON ファイルを作り、`Items` 配列を指定します。ローダーは MOD の読み込み順に `map/*.json` を読みます。同じ `ID` は後から読み込んだ定義で置き換わります。例は `mods/cthangover_game/map/map.json` の 2 件を簡略化したものです。

```json
{
  "Items": [
    {
      "ID": "home",
      "points": [[0.59, 0.26], [0.62, 0.24], [0.61, 0.19], [0.56, 0.20]],
      "scene": "home_outside",
      "description": "mapzone/home/info",
      "locked": false,
      "hidden": false
    },
    {
      "ID": "home_label",
      "title": "mapzone/home",
      "label_pos": [0.60, 0.15]
    }
  ]
}
```

### フィールド一覧

| フィールド | 意味 |
|---|---|
| `ID` | アクションとセーブデータが使うゾーン ID。`ID` は大文字で書きます。 |
| `points` | マップ上のポリゴンの頂点。クリックできる領域を描くには 3 点以上が必要です。 |
| `title`, `description` | タイトルとカード上の任意の説明に使うローカライズキー。 |
| `scene` | 移動先のシーン ID。空欄や未知の ID の場合は移動できません。現在のシーンはプレイヤーの現在地として表示されます。 |
| `image`, `image_pos` | 任意のマーカー素材とマップ上の位置。 |
| `label_pos` | 任意の文字ラベルの位置。位置がありマーカーがないゾーンは文字だけの表示になり、移動カードやゾーン数には含まれません。 |
| `locked`, `hidden` | 封鎖と非表示の初期値。非表示のゾーンはマップとゾーン数から除外されます。 |

座標は背景を基準に 0～1 の `[x, y]` で指定します。移動先にはマーカーのないポリゴンも使えます。`MapWidget` は背景リソース `map` を読み込みます。

## マップを開く

`map_base` のマニフェストは `map` パネルを `ModBeforeUIPanel` に登録し、ツールバーにボタンを追加します。`UiHost` が `scenes/ui/map_widget.tscn` を生成します。ツールバーのボタンで表示を切り替え、Escape、閉じるボタン、移動の完了でも閉じます。

## シナリオのアクション

各アクションに `zone_id` を指定します。未知のゾーンでは警告がログに出ます。

| DSL | 効果 |
|---|---|
| `action map.open_zone` | 有効なシーンがあれば移動を解放します。 |
| `action map.close_zone` | 移動を封鎖します。 |
| `action map.show_zone` | ゾーンを表示します。 |
| `action map.hide_zone` | ゾーンを非表示にします。 |

```scenario
action map.open_zone zone_id=home
action map.show_zone zone_id=home_label
```

## 保存と編集

`MapZoneService` はファイルの初期値に変更後の `open` と `visible` を重ねます。状態が変わると `MapZoneChangedEvent` を発行し、開いているマップが更新されます。`RuntimeSerializer` は差分を `__core__` の `MapZones` に保存します。ニューゲームは差分を消去し、変更されていないゾーンは JSON の最新の初期値を使います。

`map_editor` ではポリゴン、マーカー、ラベルの座標と移動先を編集し、ゲームのマップウィジェットでプレビューできます。保存すると選択した MOD の `map/*.json` に書き込み、実行中のマップを更新します。エディターとゲームは `MapZoneRules` と `MapZoneStyle` を共有します。

[カスタムツールを作る](../editor_tools/tutorial.md)
