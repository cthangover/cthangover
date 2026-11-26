# 商店与交易

`trading` 新增 `shop` 实体和 `trade.open` 动作。货币是普通背包物品，默认使用该模组定义的 `money/coin`。商店库存无限，不单独保存。卖出的物品不会加入商品列表。

将商店放在 `shops/` 下，并声明对 `trading` 及商品所属模组的依赖。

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

`Name` 是本地化键。`Sells` 列出玩家可以买到的商品，`Buys` 列出商人收购的物品。单价是正整数，小于 1 的价格会被忽略。示例物品属于 `rpg_plus_game`。

```scenario
action trade.open shop=my_game/merchant
end
```

交易窗口左侧是商品，右侧是玩家背包。选择一个物品，通过滑块、−/+ 或“全部”调整数量，再点击购买或出售。购买数量受余额限制，出售数量受背包库存限制。商人只收购列表中的物品。交易期间无法移动，按 Esc 关闭窗口。

RPG Plus 在 `mods/rpg_plus_game/shops/village_merchant.json` 中定义了 `rpg_plus/village_merchant`。扩展现有商店需依赖其所属模组，并使用 `patches/shop/<your_mod>.json`。商品列表没有声明合并键。更新单项商品时，请指定明确的操作，例如 `"Sells$add": {"$key": "Item", "$items": [{"Item": "rpg_plus/elixir", "Price": 12}]}`. 普通 `$add` 会在末尾追加一条记录。见[数组补丁](../patches/arrays-and-identity.md)。

交易变更保存在 `items_base` 的存档槽中。数据编辑器和命令面板使用 `mods/trading/schemas/trading.json`，实现位于 `mods/trading/src/`。
