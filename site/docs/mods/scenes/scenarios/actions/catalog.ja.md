# アクションのパラメーター一覧

公開Modのアクションスキーマに従う一覧です。条件付き連携も含みます。アクションを使う前に所有Modを読み込んでください。必須パラメーターは太字です。コマンドパレットとバリデーターがスキーマを使い、実行時の処理はアクションが行います。テスト用スイートは除外します。

| アクション | 所有Mod | パラメーター |
|---|---|---|
| `battle.init` | `turn_battle_base` | **`enemies`** (ref_list:character); `scene` (scene) |
| `battle.init` | `turn_battle_base__quests` | **`enemies`** (ref_list:character); `scene` (scene); `quest_id` (ref:quest); `new_tag` (text) |
| `battle.set_core` | `turn_battle_base` | **`core`** (choice) |
| `character.add_skill` | `skills_base` | **`skill_id`** (ref:skill) |
| `character.send_notification` | `characters_base` | **`type`** (ref:character) |
| `craft.open` | `crafting` | **`station`** (ref:craft_station) |
| `equip.put` | `equipment` | **`item`** (ref:item); `who` (who); `slot` (ref:equip_slot); `give` (bool) |
| `equip.remove` | `equipment` | **`slot`** (ref:equip_slot); `who` (who) |
| `inventory.grid` | `items_base` | `container` (text, 既定 `player`); **`width`** (int); **`height`** (int); `layout` (text, 既定 `grid`) |
| `inventory.profile` | `items_base` | **`id`** (ref:inventory_profile); `container` (text, 既定 `player`) |
| `item.add` | `items_base` | **`id`** (ref:item); `count` (int, 既定 `1`) |
| `item.remove` | `items_base` | **`id`** (ref:item); `count` (int, 既定 `1`) |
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
| `stat.add` | `stats_base` | **`stat`** (ref:stat); `value` (number, 既定 `1`); `who` (who) |
| `stat.archetype` | `stats_base` | `id` (ref:archetype); `who` (who) |
| `stat.exp` | `stats_base` | **`value`** (int); `who` (who, 既定 `party`) |
| `stat.restore` | `stats_base` | `who` (who, 既定 `party`); `stat` (text) |
| `trade.open` | `trading` | **`shop`** (ref:shop) |

`live2d_base` は `add_live2d_model` を登録します。`model_path=` は必須です。`mod_id=`、`node_name=`（既定は `Live2DModel`）、組になった `x=` と `y=`、`scale=` も指定できます。`toggle_cooking_workbench` は引数なしで料理画面を開閉します。`npc.look` には背景シナリオの実行環境が必要です。

[アクション例](index.md)、[RPG](../../../rpg/)、[能力値](../../../stats/)、[クラフト](../../../crafting/)、[取引](../../../trading/)、[背景シナリオ](../background.md)を参照してください。
