# インタラクティブオブジェクト

`interactive_base` は `interactives/` 以下の `.json` からクリック可能なオブジェクトをロードします。各ファイルには `Items` 配列があります。後の Mod は同じ ID の定義を置き換えられます。`dialog_base` がシナリオコマンドとクリック時の会話を提供します。

## プロジェクト内の例

`interactive_base` の `interactives` テストスイートからの例です。テクスチャとシナリオは所有 Mod に置いてください。RPG マップと配置は [RPG イベント](../rpg/events.md)を参照してください。

```json
{
  "Items": [{
    "id": "kitchen_lamp",
    "texture": "lamp",
    "layer": "foreground",
    "zIndex": 10,
    "hitArea": {
      "type": "rect",
      "x": 0.68,
      "y": 0.40,
      "width": 0.08,
      "height": 0.08
    },
    "highlight": {
      "color": "#FFFF0033",
      "scale": 1.1,
      "duration": 0.12
    },
    "cursor": "PointingHand",
    "actions": {
      "onClick": {
        "scenario": "scenarios/kitchen_clicked.scenario"
      },
      "onHoverEnter": "set cursor_hint Кликни_лампу",
      "onHoverLeave": "set cursor_hint \"\""
    }
  }]
}
```

## 定義の項目

| 項目 | 意味 |
| --- | --- |
| `id` | シナリオコマンドで指定する ID。 |
| `texture` | 拡張子なしのテクスチャキー。画像はコンテンツ領域全体に表示されるので、オブジェクトの外側は透過にします。 |
| `layer`, `zIndex` | `background`、`foreground`（既定）、`ui` のいずれか。レイヤー内で整数 `zIndex` を指定します。 |
| `enabled`, `visible` | 入力と表示の初期状態。どちらも既定は `true` です。 |
| `cursor` | 任意の Godot カーソル名。例は `PointingHand`。 |
| `hitArea` | 下記のクリック判定領域。省略するとコンテンツ全域をクリックできます。 |
| `highlight` | 任意のホバー強調。既定は色 `#FFFF0033`、拡大率 `1.02`、時間 `0.15` 秒です。 |
| `actions` | ポインター操作。`onClick.scenario` は所有 Mod の `.scenario` を実行します。`onClick.commands` は DSL 行の配列です。両方指定するとシナリオを読んだ後にコマンドを追加します。`onHoverEnter` と `onHoverLeave` は DSL 文字列です。 |

## クリック判定

座標はコンテンツ領域に対して正規化します。`(0,0)` が左上、`(1,1)` が右下です。

| 形状 | 引数 |
| --- | --- |
| `rect` | `x`、`y` は左上です。`width`、`height` は既定で `0.1` です。形状の既定値です。 |
| `circle` | `x`、`y` は中心です。`radius` は領域の短辺に対して既定で `0.05` です。 |
| `polygon` | `x` と `y` を持つ `vertices` を三点以上指定します。 |

## シナリオコマンド

| コマンド | 効果 |
| --- | --- |
| `interactive_add kitchen_lamp` | 定義 ID でクリック可能なオブジェクトを作ります。 |
| `interactive_set kitchen_lamp enabled=false visible=true` | `enabled` または `visible`、もしくは両方を変更します。 |
| `interactive_remove kitchen_lamp` | ID でオブジェクトを削除します。 |
| `interactive_clear` | 現在のインタラクティブオブジェクトをすべて削除します。 |

レイヤーは JSON 定義で選びます。現在の `interactive_add` パーサーは `layer` を受け付けますが、実行側は定義の値を使います。
