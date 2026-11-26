# 胜利后招募

可选模组 `recruiting` 管理可加入玩家队伍的战败敌人名单。它提供招募面板、管理名单与存档，并在事件总线上处理 `CharactersDefeatedEvent`。

## 招募规则

`turn_battle_base` 在胜利界面发布 `characters_defeated`。其中 `source` 为 `battle`，`character_ids` 含战败模板 ID。其他游戏系统可以发布相同类型的事件。招募处理器先把队中招募角色的最终生命值同步回名单。

处理每个模板时，会跳过缺失模板、`RecruitmentChance` 小于或等于零的模板，以及已在名单内的模板。所有条件通过后，1 到 100 的随机值必须小于或等于 `RecruitmentChance`。例如 `cthangover_game` 的 `werewolf_girl_1` 设为 50。

内置 `enslave` 条件查看当前游戏的全局 `SkillData`，检查玩家是否拥有 `slave_master`。随机判定使用模板指定的概率。

## 名单与队伍

`Recruit` 保存实例 `ID`、模板 `CharacterID` 和 `Properties` 属性集。如果模板已在名单中，`RecruitingData.Instance.Add(id, characterID)` 返回已有记录。新记录初始为 `Health = 10`，并调用 `ConfigureRecruit`。

在招募面板中把角色加入队伍时，会创建或复用标准角色记录，并将其加入战斗队伍。`RecruitPartyBridge` 在角色记录和名单之间同步生命值。离开战斗队伍会保留记录与进度。从名单移除时会清除队伍条目和角色记录。

`NutritionBehaviour` 保存 `FullnessTime`。超过 `24 * 4 * 60` 个游戏刻未进食后，只要生命值为正，每刻扣除一点生命。

## 自定义条件和行为

在其他模组的 `depends` 中加入 `recruiting>=0.1.0`。用 `IRecruitCondition` 添加条件，用 `IRecruitBehaviour` 提供初始化、定期更新和清理。`RecruitConditionConsumer` 和 `RecruitBehaviourConsumer` 在加载时注册实现、卸载时注销。所有条件都须通过。每个已注册行为会处理名单中的所有角色。

```csharp
public interface IRecruitCondition
{
    string Id { get; }
    bool CanRecruit(Character enemy, RuntimeData runtime);
}

public interface IRecruitBehaviour
{
    string Id { get; }
    void ConfigureRecruit(Recruit recruit, RuntimeData runtime);
    void OnTick(Recruit recruit, RuntimeData runtime, long currentTick);
    void OnRemove(Recruit recruit, RuntimeData runtime);
}
```

## 存档与剧情角色

模组把 `Recruits` 写入 `recruiting` 存档槽。加载时使用存档中的名单与属性，不重复调用 `ConfigureRecruit`。新游戏会清空名单。

要让剧情角色加入队伍，请使用 `characters_base` 的 `party.add`。以下示例来自 Murakami 的脚本。通知只显示消息。这两条命令作用于剧情队伍。

```scenario
action party.add id=Murakami
action character.send_notification type=Murakami
```

- [角色](../characters/)
- [技能](../skills/)
- [模组事件](../events/)
- [存档数据](../save/data-model.md)
