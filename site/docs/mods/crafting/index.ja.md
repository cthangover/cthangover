# クラフト台

`crafting` は素材から製品を作る作業台を追加します。`items_base` の `recipe` を使い、`craft_station` を追加します。台に登録されたレシピは最初から利用できます。料理には専用の画面とレシピの利用条件があります。

```json
{
  "Kind": "craft_station",
  "Items": [{
    "Id": "my_game/workbench", "Name": "my_game/workbench/name",
    "Recipes": ["my_game/salve"]
  }]
}
```

台の定義は `stations/`、レシピの定義は `recipes/` に置きます。

```json
{
  "Kind": "recipe",
  "Items": [{
    "Id": "my_game/salve", "Name": "my_game/salve/name",
    "Description": "my_game/salve/description", "Time": 5,
    "Input": [{"Id": "rpg_plus/mushroom", "Count": 2}],
    "Output": [{"Id": "rpg_plus/salve", "Count": 1}]
  }]
}
```

この例は `crafting` と、材料や製品を定義する `rpg_plus_game` に依存します。名前と説明は翻訳キーです。`Time` の分数だけゲーム内の時計が進みます。

```scenario
action craft.open station=my_game/workbench
end
```

ウィンドウにはレシピ、所持している素材と必要数、製品が表示されます。レシピ全体が有効で材料がそろうと作成できます。処理は所持品を減らす前に、全品目と数量が正であることを検証します。素材を使うのは作成を押したときです。作業中は移動できず、Escで閉じます。

製品は `items_base` が保存する通常の所持品です。作業台専用の所持品やセーブスロットはありません。データエディターは `crafting` のスキーマを使って台とレシピを編集します。

実装は `mods/crafting/src/`、スキーマは `mods/crafting/schemas/crafting.json` です。`woodland` スイートでは採集から作成までを検証します。
