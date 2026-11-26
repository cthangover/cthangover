# 角色与行动卡

`characters_base` 加载角色模板、行动卡、肖像和队伍数据。使用稳定的 ID 从脚本、地图或战斗引用角色。

## 角色定义

在 `Kind: character` JSON 文件的 `Items` 中填写模板。实体加载器按类型找到文件，后加载的模组可覆盖相同 ID。示例是 `cthangover_game` 中的 `wolf_1`。

```json
{
  "Kind": "character",
  "Items": [
    {
      "Id": "wolf_1",
      "Name": "characters/enemies/wolf",
      "Image": "characters/enemies/wolf_1",
      "Behaviour": "base",
      "Level": 1,
      "Point": 1,
      "Health": 15,
      "Defence": 0,
      "Attack": 4,
      "Exp": 5,
      "RecruitmentChance": 0,
      "Actions": [
        "physics/attack",
        "physics/defence"
      ],
      "Loot": [
        {
          "ItemId": "food/wolf_meat",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        },
        {
          "ItemId": "resource/branches",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        }
      ]
    }
  ]
}
```

| 字段 | 含义 |
|---|---|
| `Id`, `Name` | 唯一 ID 和显示名称的本地化键。 |
| `Image` | `characters` 纹理组中的肖像 ID。 |
| `Behaviour`, `Level` | 行为 ID（例如 `base`）和起始等级。 |
| `Health`, `Defence`, `Attack`, `Point` | 初始生命、防御、攻击和行动点。生命与行动点最低为 1。 |
| `Exp` | 经验数值。对敌人而言是击败奖励。 |
| `RecruitmentChance` | 可选招募系统使用的概率。 |
| `Actions` | 可用行动卡的 ID。无法解析的 ID 会被跳过。 |
| `Loot` | 物品掉落，含 `ItemId`、`MinCount`、`MaxCount` 和 `Probability`。掉落数组按物品 ID 合并。 |

## 图像与额外数据

`Image` 可以带 `characters/` 前缀，并省略扩展名。对话头像用独立的头像定义。RPG 行走图在 `Charset` 中指定 `charsets/` 下的 ID。省略时，RPG 可按肖像路径尝试查找对应图像。

未知模板字段会导入 `CharacterAttributes.Properties`。简单值保留类型，数组和对象保存为 JSON 文本。`stats_base` 可以读取额外的 `Stats` 和 `Traits`，其他系统可定义各自的字段。

## 行动卡

`Actions` 的每项引用单独的 `Kind: action` 实体。`Type` 决定目标，`ToSelf` 指行动者，`ToAlias` 指队友，`ToEnemy` 指敌人。内置 `physics/attack` 定义来自 `characters_base`。

```json
{
  "Kind": "action",
  "Items": [
    {
      "Id": "physics/attack",
      "Name": "characters/action/physics_attack/name",
      "Description": "characters/action/physics_attack/description",
      "Image": "characters/actions/physics_attack",
      "Type": "ToEnemy",
      "Values": [
        "RequiredPoint=1",
        "Attack=1.0",
        "AttackType=Physics"
      ]
    }
  ]
}
```

`Values` 包含 `Key=Value` 字符串。工厂以第一个 `=` 分割，执行器读取它支持的字段。`Passive` 卡可为游戏逻辑提供 `IgnoreArmor=true` 等标志。`Active` 卡可在角色面板使用，属性 `ActiveCooldown` 和 `LastUsed` 记录冷却。

## 运行时数据与队伍

`CharacterFactory.Get(id)` 遇到未知模板时返回空值。查询成功时复制角色及 `CharacterAttributes`。`Character.Copy()` 共用行动与掉落列表，请将其视为模板数据。单独调用 `ActionCharacterFactory.Get(id)` 会返回行动卡副本。

`Attribute.Value` 是当前数值，`BaseValue` 是用于 `Percent` 等比例的初始值。即使赋予相同的 `Value`，也会触发 `OnChange`。副本各自管理订阅。战斗执行器在 `ChangedAttributes` 中返回结果和属性改变量。

`CharacterData` 保存队伍记录和战斗成员。如果相应模组存在，可用 `action party.add id=Murakami` 加入剧情伙伴。角色编辑器可调整本地化名称、肖像、行走图、战斗属性和行动卡。

- [头像](../avatars/)
- [RPG 地图](../rpg/)
- [属性和装备](../stats/)
- [战斗](../battle/)
- [开发工具](../editor_tools/)
