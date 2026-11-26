# 技能

`skills_base` 定义可收集的技能。技能面板会显示技能卡、收藏效果以及技能赠送的行动卡。

## 技能定义

示例来自 `mods/cthangover_game/characters/skills/slave_master.json`。实体加载器读取包含 `Kind: skill` 和 `Items` 数组的 JSON 文件。

```json
{
  "Kind": "skill",
  "Items": [
    {
      "Id": "slave_master",
      "Name": "characters/skills/slave_master_name",
      "Description": "characters/skills/slave_master",
      "Image": "characters/skills/slave_master",
      "Type": 1,
      "Rare": 3,
      "Effects": [
        { "Key": "characters/skills/effects/recruit", "Value": 10, "Percent": true }
      ]
    }
  ]
}
```

| 字段 | 含义 |
|---|---|
| `Id` | 用于查询与存档的唯一标识。 |
| `Name`, `Description` | 名称和描述的本地化键。 |
| `Image` | 从 `characters/skills` 资源组加载的卡面插图。 |
| `Type` | 卡片类别：`Active`（`0`）、`Passive`（`1`）或 `ForCharacter`（`2`）。面板按此字段分组。 |
| `Rare` | 决定卡框样式的稀有度：`Common`（`0`）、`Uncommon`（`1`）、`Rare`（`2`）、`Epic`（`3`）或 `Legendary`（`4`）。 |
| `GrantsAction` | 可选，获得技能时赠送的行动卡 ID。 |
| `Effects` | 可选，获得技能后的数值效果。 |

## 收藏效果

`SkillEffectAggregator` 按 `Key` 对已获得技能的 `Value` 求和。`Key` 同时指定本地化文件中的标签。同一个键应使用一致的单位，`Percent: true` 会显示 `%`。示例中的技能显示招募概率 `+10%`。游戏系统可以读取并应用汇总值。

## 授予技能

`SkillService.GrantSkill(id)` 查找定义，将技能写入 `SkillData`，并在设置了 `GrantsAction` 时把对应的卡加入行动卡池。玩家可在角色行动面板将卡分配给角色。重复授予同一技能不会改变卡池。遇到未知 ID 时，服务会记录警告。

场景可使用以下命令授予示例技能。

```scenario
action character.add_skill skill_id=slave_master
```
