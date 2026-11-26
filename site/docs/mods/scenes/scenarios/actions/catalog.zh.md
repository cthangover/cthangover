# 动作参数目录

此表基于公开模组的动作架构，包括条件式集成。使用动作前请加载其所属模组。必填参数以粗体标出。命令面板和验证器使用这些架构，运行时由动作处理参数。测试套件不在表内。

| 动作 | 所属模组 | 参数 |
|---|---|---|
| `battle.init` | `turn_battle_base` | **`enemies`** (ref_list:character); `scene` (scene) |
| `battle.init` | `turn_battle_base__quests` | **`enemies`** (ref_list:character); `scene` (scene); `quest_id` (ref:quest); `new_tag` (text) |
| `battle.set_core` | `turn_battle_base` | **`core`** (choice) |
| `character.add_skill` | `skills_base` | **`skill_id`** (ref:skill) |
| `character.send_notification` | `characters_base` | **`type`** (ref:character) |
| `craft.open` | `crafting` | **`station`** (ref:craft_station) |
| `equip.put` | `equipment` | **`item`** (ref:item); `who` (who); `slot` (ref:equip_slot); `give` (bool) |
| `equip.remove` | `equipment` | **`slot`** (ref:equip_slot); `who` (who) |
| `inventory.grid` | `items_base` | `container` (text, 默认 `player`); **`width`** (int); **`height`** (int); `layout` (text, 默认 `grid`) |
| `inventory.profile` | `items_base` | **`id`** (ref:inventory_profile); `container` (text, 默认 `player`) |
| `item.add` | `items_base` | **`id`** (ref:item); `count` (int, 默认 `1`) |
| `item.remove` | `items_base` | **`id`** (ref:item); `count` (int, 默认 `1`) |
| `map.close_zone` | `map_base` | **`zone_id`** (text) |
| `map.hide_zone` | `map_base` | **`zone_id`** (text) |
| `map.open_zone` | `map_base` | **`zone_id`** (text) |
| `map.show_zone` | `map_base` | **`zone_id`** (text) |
| `map_battle.start` | `map_battle` | **`id`** (ref:map_battle) |
| `npc.look` | `npc_barks_base` | **`who`** (text); **`target`** (text) |
| `party.add` | `characters_base` | **`id`** (ref:character) |
| `quest.add_tag` | `quests_base` | **`quest_id`** (ref:quest); **`tag`** (text) |
| `quest.remove_tag` | `quests_base` | **`quest_id`** (ref:quest); **`tag`** (text) |
| `quest.send_notification` | `quests_base` | **`quest_id`** (ref:quest) |
| `quest.set_data_status` | `quests_base` | **`quest_id`** (ref:quest); **`level`** (int) |
| `quest.set_status` | `quests_base` | **`quest_id`** (ref:quest); **`status`** (choice) |
| `rpg.battle` | `rpg__battles` | **`enemies`** (ref_list:character); `win_flag` (flag) |
| `rpg.teleport` | `rpg` | `map` (ref:rpg_map); **`x`** (int); **`y`** (int); `dir` (choice) |
| `stat.add` | `stats_base` | **`stat`** (ref:stat); `value` (number, 默认 `1`); `who` (who) |
| `stat.archetype` | `stats_base` | `id` (ref:archetype); `who` (who) |
| `stat.exp` | `stats_base` | **`value`** (int); `who` (who, 默认 `party`) |
| `stat.restore` | `stats_base` | `who` (who, 默认 `party`); `stat` (text) |
| `trade.open` | `trading` | **`shop`** (ref:shop) |

`live2d_base` 注册 `add_live2d_model`。必填 `model_path=`，还可传入 `mod_id=`、`node_name=`（默认 `Live2DModel`）、配对的 `x=` 和 `y=` 以及 `scale=`。`toggle_cooking_workbench` 开关烹饪界面，无需参数。`npc.look` 需要背景剧本运行环境。

另见[动作示例](index.md)、[RPG](../../../rpg/)、[属性](../../../stats/)、[制作](../../../crafting/)、[交易](../../../trading/)以及[背景剧本](../background.md)。
