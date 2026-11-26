# 동작 매개변수 목록

공개 모드의 동작 스키마를 따르는 표입니다. 조건부 연동도 포함합니다. 동작을 사용하기 전에 소유 모드를 로드하세요. 필수 매개변수는 굵게 표시합니다. 명령 팔레트와 검증기는 스키마를 사용하고, 런타임에서는 동작 자체가 파라미터를 처리합니다. 테스트 전용 모음은 제외합니다.

| 동작 | 소유 모드 | 매개변수 |
|---|---|---|
| `battle.init` | `turn_battle_base` | **`enemies`** (ref_list:character); `scene` (scene) |
| `battle.init` | `turn_battle_base__quests` | **`enemies`** (ref_list:character); `scene` (scene); `quest_id` (ref:quest); `new_tag` (text) |
| `battle.set_core` | `turn_battle_base` | **`core`** (choice) |
| `character.add_skill` | `skills_base` | **`skill_id`** (ref:skill) |
| `character.send_notification` | `characters_base` | **`type`** (ref:character) |
| `craft.open` | `crafting` | **`station`** (ref:craft_station) |
| `equip.put` | `equipment` | **`item`** (ref:item); `who` (who); `slot` (ref:equip_slot); `give` (bool) |
| `equip.remove` | `equipment` | **`slot`** (ref:equip_slot); `who` (who) |
| `inventory.grid` | `items_base` | `container` (text, 기본값 `player`); **`width`** (int); **`height`** (int); `layout` (text, 기본값 `grid`) |
| `inventory.profile` | `items_base` | **`id`** (ref:inventory_profile); `container` (text, 기본값 `player`) |
| `item.add` | `items_base` | **`id`** (ref:item); `count` (int, 기본값 `1`) |
| `item.remove` | `items_base` | **`id`** (ref:item); `count` (int, 기본값 `1`) |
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
| `stat.add` | `stats_base` | **`stat`** (ref:stat); `value` (number, 기본값 `1`); `who` (who) |
| `stat.archetype` | `stats_base` | `id` (ref:archetype); `who` (who) |
| `stat.exp` | `stats_base` | **`value`** (int); `who` (who, 기본값 `party`) |
| `stat.restore` | `stats_base` | `who` (who, 기본값 `party`); `stat` (text) |
| `trade.open` | `trading` | **`shop`** (ref:shop) |

`live2d_base`는 `add_live2d_model`을 등록합니다. `model_path=`가 필요하며 `mod_id=`, `node_name=`(기본값 `Live2DModel`), 짝으로 지정하는 `x=`와 `y=`, 그리고 `scale=`을 받을 수 있습니다. `toggle_cooking_workbench`는 인수 없이 요리 화면을 여닫습니다. `npc.look`은 실행 중인 배경 시나리오가 필요합니다.

[동작 예](index.md), [RPG](../../../rpg/), [능력치](../../../stats/), [제작](../../../crafting/), [거래](../../../trading/), [배경 시나리오](../background.md)를 참조하세요.
