# 店と取引

`trading` は `shop` エンティティと `trade.open` アクションを追加します。通貨は通常の所持品です。既定ではこのModが定義する `money/coin` を使います。在庫は無制限で、個別には保存されません。売却した品は店の品揃えに加わりません。

店のデータを `shops/` に置き、`trading` と取扱品を定義するModに依存するようにします。

```json
{
  "Kind": "shop",
  "Items": [{
    "Id": "my_game/merchant", "Name": "my_game/merchant/name",
    "Currency": "money/coin",
    "Sells": [{"Item": "rpg_plus/elixir", "Price": 10}],
    "Buys": [{"Item": "rpg_plus/branches", "Price": 1}]
  }]
}
```

`Name` は翻訳キーです。`Sells` はプレイヤーが買える品、`Buys` は店が買い取る品です。単価は正の整数で、1未満は無視されます。例に使った品は `rpg_plus_game` が定義します。

```scenario
action trade.open shop=my_game/merchant
end
```

取引画面の左に店の商品、右にプレイヤーの所持品が表示されます。品を選び、スライダー、−/+、または「すべて」で数量を決め、購入か売却を押してください。購入は所持通貨、売却は所持数が上限です。一覧にない品は売却できません。取引中は移動できず、Escで画面を閉じます。

RPG Plusは `mods/rpg_plus_game/shops/village_merchant.json` に `rpg_plus/village_merchant` を定義しています。店を拡張するには `patches/shop/<your_mod>.json` と所有Modへの依存を指定します。品揃えにマージキーの宣言はありません。1件を更新するには次のような操作を指定します。 `"Sells$add": {"$key": "Item", "$items": [{"Item": "rpg_plus/elixir", "Price": 12}]}`. 通常の `$add` は末尾に追加します。[配列のパッチ](../patches/arrays-and-identity.md)を参照してください。

保存されるのは `items_base` のスロットにある所持品の変更です。データエディターとコマンドパレットは `mods/trading/schemas/trading.json` を使います。実装は `mods/trading/src/` にあります。
