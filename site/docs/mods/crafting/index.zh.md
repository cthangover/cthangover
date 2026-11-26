# 制作工作台

`crafting` 新增用材料制作物品的工作台。它使用 `items_base` 提供的 `recipe` 类型，并新增 `craft_station`。工作台列出的配方一开始就可用。烹饪有独立的界面和配方规则。

```json
{
  "Kind": "craft_station",
  "Items": [{
    "Id": "my_game/workbench", "Name": "my_game/workbench/name",
    "Recipes": ["my_game/salve"]
  }]
}
```

将工作台放在 `stations/`，配方定义放在 `recipes/`。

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

示例依赖 `crafting` 以及定义输入和输出物品的 `rpg_plus_game`。名称和描述使用本地化键。`Time` 指定游戏时钟前进的分钟数。

```scenario
action craft.open station=my_game/workbench
end
```

界面显示配方、已有和所需材料以及产物。完整配方有效且材料充足时才可制作。系统会在移除物品前验证所有物品和正数数量。只有点击制作才消耗材料。界面打开时无法移动，按 Esc 关闭。

产物是普通背包物品，由 `items_base` 保存。工作台没有单独的背包或存档槽。数据编辑器使用 `crafting` 提供的架构编辑工作台和配方。

实现位于 `mods/crafting/src/`，架构位于 `mods/crafting/schemas/crafting.json`。`woodland` 测试套件覆盖从采集到制作的流程。
