# RPG マップ、オブジェクトとイベント

`rpg` は `shell2d_base` にグリッド世界を追加します。WASD または矢印で歩き、Shift で走り、E/F で正面のオブジェクトやイベントを操作します。仲間はリーダーに続き、テレポート後に集合します。歩行画像はリーダーの `Charset` を使います。移動先を選ぶ画面は次を参照してください。 [ワールドマップ](../map/)。

## マップを作る

例を `maps/meadow.json` に保存します。MOD の依存関係かコレクションに `rpg>=0.1.0`、タイルレンダラー、`village_pack>=0.1.0` を含めます。論理シーン `my_meadow` を定義し、`switch_scene my_meadow` で入るか、開始シーンに指定します。マップ ID はシーン名と同じで `/` は使いません。

```json
{
  "Kind": "rpg_map",
  "Items": [{
    "Id": "my_meadow", "Name": "my_game/meadow/name",
    "Width": 4, "Height": 3,
    "Legend": {"g": "village_pack/ground/grass"},
    "Ground": ["gggg", "gggg", "gggg"],
    "Collision": ["....", "....", "...."],
    "Spawn": {"X": 1, "Y": 1, "Dir": "Down"}
  }]
}
```

| フィールド | 意味 |
|---|---|
| `Width`, `Height`, `TileSize`, `PatchSize`, `Zoom` | セル数、セルごとの画像ピクセル数（32）、表面パッチのピクセル数（128）、ズーム（2）。 |
| `Legend` | オブジェクト ID を 1 文字に対応させます。ピリオドは空セルです。 |
| `Ground`, `Structure` | 地表と連結セグメントのセル行です。 |
| `Collision` | `.` はオブジェクトから判定、`#` は通行止め、`o` は強制通行です。 |
| `Strokes` | 元の行の上に順に適用する編集です。パッチは `Id` でストロークをマージします。 |
| `Spawn`, `Variant` | 初期 `X`、`Y`、`Dir` と既定のオブジェクトバリエーション。 |
| `Ambient`, `LightMode`, `Lights` | 色合い、`cycle`/`day`/`night`、セル単位の半径を持つライト。 |
| `Atmosphere`, `Effects` | マップの環境プロファイルと追加プロファイル、または描いたマスク。 |
| `Events` | 見えないイベント矩形。マップイベントの資料を参照してください。 |
| `Encounters` | `rpg__battles` が読む任意のランダム戦闘設定。 |

## オブジェクトと配置

再利用する `rpg_object` は `objects/`、配置用の `rpg_placement` は `placements/` に置きます。配置 ID は `<map>/<local_id>` です。`surface` は `Surface`、連結する壁や柵の `segment` は `Segment`、`sprite` は `Parts` と `Footprint` を使います。`actor` は 1 セルを使い、`Charset`、`Facing`、`Column`、任意の `Route` を設定できます。

```json
{
  "Kind": "rpg_placement",
  "Items": [{
    "Id": "my_meadow/chest",
    "Object": "village_pack/chest", "X": 2, "Y": 1,
    "Interact": {"Trigger": "Use", "Commands": [
      "text \"There is a note inside.\"", "flag self.opened 1", "end"
    ]}
  }]
}
```

既定では地表は通れ、他の形状は通行を遮ります。`Solid` で上書きできます。`Footprint.Size` は幅と高さで、`Footprint.Solid` の `#` は通行止めのセルです。マップの明示的なコリジョンが優先されます。`Hidden` は描画、コリジョン、操作を無効にします。

`rpg_images/` には個別の PNG を置きます。各部品は `Id`、拡張子なしの `Image`、ピクセル単位の `Crop`、セル単位の `At` と `Size`、`Geometry`、投影の絞り込み `Only`、`DrawOrder`、`SortOffset` を持てます。`Anchor` はセル単位の描画順と立ち位置の基準点です。

オブジェクトは `Extends` で継承し、名前付きの `Variants` を定義できます。配置の値はオブジェクトと選択したバリエーションに重ねます。最後に条件が一致した `States` の項目が指定したコンポーネントを置き換えます。この例で `self.opened` は `my_meadow/chest:opened` を指します。

`Interact` では `Scenario` とインラインの `Commands` を一緒に実行できます。シナリオが先で、共有シナリオが `end` で終わっても追加コマンドが実行されます。直接移動には `Map`、`X`、`Y`、`Dir` を持つ `Teleport` を使います。

## 戦闘とテレポート

`rpg` と `turn_battle_base` を組み合わせると、エンジンが `rpg__battles` を読み込みます。`rpg.battle` は戦闘を開始し、保存されたセルへ戻ります。勝利時は `win_flag` を `1` にします。配置の操作では `win_flag=self.won` でその配置にだけ印を付けます。戦闘開始後にシナリオを終了してください。

```scenario
action rpg.battle enemies=rpg_wolf,rpg_slime win_flag=my_wolf_dead
end
```

ランダム遭遇には、マップで `"Encounters": {"Steps": 48, "Groups": ["rpg_slime", "rpg_slime,rpg_slime"]}` と指定できます。歩数が 0 なら無効です。テレポートコマンドは `rpg` に含まれます。

```scenario
action rpg.teleport map=rpg_village x=1 y=8 dir=right
end
```

## 描画、エディター、セーブ

`tile.renderer: topdown` は真上からの正方形表示、`tile.renderer: isometric` は 2:1 のひし形表示です。対応する `tile_topdown_base` または `tile_isometric_base` を含めます。`--tile-renderer=isometric` で今回の起動だけ変更できます。座標とイベント ID は共通です。

RPG マップエディターではグリッド、コリジョン、エフェクトマスク、配置、イベントを編集し、選んだセルから試遊できます。RPG オブジェクトエディターは定義、部品、状態、バリエーションを編集し、PNG を取り込みます。どちらもゲームの描画を使い、依存 MOD への変更は選んだ書き込み可能な MOD にパッチとして保存します。

`rpg` セーブスロットには `Position` を保存します。`self.` を含む物語フラグはコアの `Flags` にあります。更新後も配置とイベントの ID を維持してください。

- [シーンの定義](../scenes/)
- [エフェクト](../effects/)
- [マップイベント](events.md)
- [セーブデータ](../save/data-model.md)
- [開発ツール](../editor_tools/)
