# Danh mục tham số hành động

Bảng dùng lược đồ hành động từ các mod công khai, gồm cả tích hợp có điều kiện. Nạp mod sở hữu trước khi dùng hành động. Tham số in đậm là bắt buộc. Bảng chọn lệnh và trình xác thực dùng lược đồ. Khi chạy, chính hành động áp dụng tham số. Bảng bỏ qua bộ thử nghiệm.

| Hành động | Mod sở hữu | Tham số |
|---|---|---|
| `battle.init` | `turn_battle_base` | **`enemies`** (ref_list:character); `scene` (scene) |
| `battle.init` | `turn_battle_base__quests` | **`enemies`** (ref_list:character); `scene` (scene); `quest_id` (ref:quest); `new_tag` (text) |
| `battle.set_core` | `turn_battle_base` | **`core`** (choice) |
| `character.add_skill` | `skills_base` | **`skill_id`** (ref:skill) |
| `character.send_notification` | `characters_base` | **`type`** (ref:character) |
| `craft.open` | `crafting` | **`station`** (ref:craft_station) |
| `equip.put` | `equipment` | **`item`** (ref:item); `who` (who); `slot` (ref:equip_slot); `give` (bool) |
| `equip.remove` | `equipment` | **`slot`** (ref:equip_slot); `who` (who) |
| `inventory.grid` | `items_base` | `container` (text, mặc định `player`); **`width`** (int); **`height`** (int); `layout` (text, mặc định `grid`) |
| `inventory.profile` | `items_base` | **`id`** (ref:inventory_profile); `container` (text, mặc định `player`) |
| `item.add` | `items_base` | **`id`** (ref:item); `count` (int, mặc định `1`) |
| `item.remove` | `items_base` | **`id`** (ref:item); `count` (int, mặc định `1`) |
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
| `stat.add` | `stats_base` | **`stat`** (ref:stat); `value` (number, mặc định `1`); `who` (who) |
| `stat.archetype` | `stats_base` | `id` (ref:archetype); `who` (who) |
| `stat.exp` | `stats_base` | **`value`** (int); `who` (who, mặc định `party`) |
| `stat.restore` | `stats_base` | `who` (who, mặc định `party`); `stat` (text) |
| `trade.open` | `trading` | **`shop`** (ref:shop) |

`live2d_base` đăng ký `add_live2d_model`. Lệnh cần `model_path=`, có thể nhận `mod_id=`, `node_name=` (mặc định `Live2DModel`), cặp `x=` và `y=` cùng `scale=`. `toggle_cooking_workbench` mở hoặc đóng bảng nấu ăn và không nhận tham số. `npc.look` cần ngữ cảnh chạy kịch bản nền.

Xem [Ví dụ hành động](index.md), [RPG](../../../rpg/), [Chỉ số](../../../stats/), [Chế tạo](../../../crafting/), [Giao dịch](../../../trading/) và [Kịch bản nền](../background.md).
