# 属性、职业、检定和装备

`stats_base` 保存角色属性。`stat_checks` 在脚本中使用属性，`equipment` 提供装备加成，`battle_formulas` 将属性用于战斗。RPG Plus 的示例规则来自 `classic_rpg_pack`。

## 属性

在 JSON 中指定 `Kind: stat` 和 `Items` 数组。以下条目分别定义基础力量、计算得出的生命值，以及可由行动消耗的法力池。

```json
{
  "Kind": "stat",
  "Items": [
    { "Id": "str", "Name": "classic/stat/str", "Default": 5, "Min": 1 },
    { "Id": "hp", "Name": "classic/stat/hp", "Formula": "12 + vit * 3 + level * 2", "Min": 1, "Binds": "health" },
    { "Id": "mp", "Name": "classic/stat/mp", "Formula": "int * 2 + level * 2", "Min": 0, "Pool": true }
  ]
}
```

`Binds` 把结果写入战斗属性 `health`、`attack`、`defence` 或 `point`。`Group` 和 `Order` 决定角色面板中各行的排列。`Hidden` 会隐藏该行。

## 职业与特质

`archetype` 可以配置初始属性或公式、特质，以及升级时习得的行动。示例摘自 `classic_rpg_pack` 的战士职业。

```json
{
  "Kind": "archetype",
  "Items": [
    {
      "Id": "classic/warrior",
      "Name": "classic/archetype/warrior",
      "Stats": { "str": "7 + level * 2", "vit": "6 + level * 2" },
      "Traits": [{ "Stat": "hp", "Percent": 10 }],
      "Learnings": [{ "Level": 1, "Action": "classic/power_strike" }]
    }
  ]
}
```

计算属性时，优先采用角色的 `Stats`，其次是职业的 `Stats`、属性的 `Formula` 和 `Default`。加上永久加成后，再按 `(数值 + Add 与 Formula 的总和) × (1 + Percent 总和 / 100)` 应用特质，最后应用 `Min` 和 `Max`。角色、职业和装备均可提供特质。其他模组也能通过 `ITraitSource` 提供特质。

公式支持算术、比较、`&&`、`||`、`!`、`cond ? a : b` 以及 `min`、`max`、`floor`、`ceil`、`round`、`abs`、`sqrt`、`clamp`、`rand(lo, hi)`、`chance(p)` 和 `if(c, a, b)`。除以零或读取未知变量时得到零，校验器可以报告未知名称。

## 装备

`equip_slot` 在 `Accepts` 中列出允许的类型。对于 `Kind: item` 条目，`Equip` 指定类型，`Traits` 提供穿戴时的加成，`Archetypes` 可限制职业。要让物品能从背包中装备，请设置 `ItemAction: action/equip`。

```json
{
  "Kind": "equip_slot",
  "Items": [{ "Id": "weapon", "Name": "classic/slot/weapon", "Accepts": ["sword", "staff", "dagger"] }]
}
```

药剂可以同时使用 `ItemAction: action/stat_up` 和 `"StatUp": { "str": 1 }`，以提供永久加成。

## 战斗行动

以下片段取自 `Kind: action` 条目。公式中 `a.*` 表示行动者，`b.*` 表示目标。可读取其角色属性和 `hp`、`hp_max`、`attack`、`defence`、`point` 等战斗数值。

```json
{
  "Id": "classic/fireball",
  "Type": "ToEnemy",
  "Values": ["RequiredPoint=1", "Cost=mp:4", "Pierce=1", "Formula=a.mag * 2 + rand(1, 6)"]
}
```

`RequiredPoint=1` 消耗一点行动点数。`Cost=mp:4` 消耗四点法力，`Pierce=1` 绕过可消耗的防御，`Effect=heal` 将效果设为治疗。`State`、`StateTurns` 和 `StateChance` 分别指定状态效果、持续时间和百分比概率。这些定义可以在 `card_battle` 和 `ff_battle` 中使用。

## 脚本

这些片段使用经典规则及 RPG Plus 的 `rpg_hero`。`stat.exp` 默认给整个队伍发放经验。设置 `give=1` 时，`equip.put` 会先发放物品再装备。

```scenario
action stat.archetype id=classic/rogue who=rpg_hero
action stat.add stat=cha value=1 who=rpg_hero
action stat.exp value=20
action equip.put item=classic/dagger who=rpg_hero give=1

check cha 10 who=rpg_hero else=snub -> :gift
when "level(rpg_hero) >= 3" -> :veteran else=rookie
select "choice/prompt"
option "choice/bluff" "if=stat(rpg_hero, cha) >= 6" -> :bluff
option "choice/dagger" "if=equipped(rpg_hero, 'classic/dagger')" -> :threat
option "choice/leave" -> :leave
```

`check` 把掷骰结果和加成加入属性值，并按难度决定分支。它会设置 `check_value`、`check_roll`、`check_bonus`、`check_total`、`check_dc`、`check_stat` 和 `check_result`。`quiet=1` 隐藏默认提示，`dice=none` 只比较固定阈值。当 `if` 为假时，`option` 隐藏该选项。全部选项隐藏时跳过选项菜单。`stat(...)`、`level(...)`、`archetype(...)` 和 `equipped(...)` 也能用于其他条件。

## 合集设置与角色面板

在 `collection.json` 的 `settings` 中，`stats.player` 指定 `player` 所指的角色。职业没有 `ExpCurve` 时会读取 `stats.exp_curve`。`stats.leveling: all` 让无职业的角色也可以升级。`checks.dice` 设置 `check` 的默认骰子，缺省时使用 `d20`。

书本按钮打开角色面板，显示队伍、等级、经验、属性和装备。C# 模组可以通过 `ISheetSection` 添加区块。运行 `--game=rpg_plus --new`，可在序章选择职业并进行魅力检定，然后让同一角色进入地图和战斗。内容位于 `mods/rpg_plus_game`。
