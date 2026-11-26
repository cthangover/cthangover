# Параметры действий

Таблица собрана по схемам действий публичных модов, включая условные интеграции. Перед использованием действия подключите мод-владелец. Обязательные параметры выделены жирным. Схемы описывают параметры для палитры команд и валидатора. За их применение в рантайме отвечает само действие. Тестовые наборы в таблицу не входят.

| Действие | Мод-владелец | Параметры |
|---|---|---|
| `battle.init` | `turn_battle_base` | **`enemies`** (ref_list:character); `scene` (scene) |
| `battle.init` | `turn_battle_base__quests` | **`enemies`** (ref_list:character); `scene` (scene); `quest_id` (ref:quest); `new_tag` (text) |
| `battle.set_core` | `turn_battle_base` | **`core`** (choice) |
| `character.add_skill` | `skills_base` | **`skill_id`** (ref:skill) |
| `character.send_notification` | `characters_base` | **`type`** (ref:character) |
| `craft.open` | `crafting` | **`station`** (ref:craft_station) |
| `equip.put` | `equipment` | **`item`** (ref:item); `who` (who); `slot` (ref:equip_slot); `give` (bool) |
| `equip.remove` | `equipment` | **`slot`** (ref:equip_slot); `who` (who) |
| `inventory.grid` | `items_base` | `container` (text, по умолчанию `player`); **`width`** (int); **`height`** (int); `layout` (text, по умолчанию `grid`) |
| `inventory.profile` | `items_base` | **`id`** (ref:inventory_profile); `container` (text, по умолчанию `player`) |
| `item.add` | `items_base` | **`id`** (ref:item); `count` (int, по умолчанию `1`) |
| `item.remove` | `items_base` | **`id`** (ref:item); `count` (int, по умолчанию `1`) |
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
| `stat.add` | `stats_base` | **`stat`** (ref:stat); `value` (number, по умолчанию `1`); `who` (who) |
| `stat.archetype` | `stats_base` | `id` (ref:archetype); `who` (who) |
| `stat.exp` | `stats_base` | **`value`** (int); `who` (who, по умолчанию `party`) |
| `stat.restore` | `stats_base` | `who` (who, по умолчанию `party`); `stat` (text) |
| `trade.open` | `trading` | **`shop`** (ref:shop) |

`live2d_base` регистрирует `add_live2d_model`. Обязателен `model_path=`, необязательны `mod_id=`, `node_name=` (по умолчанию `Live2DModel`), пара `x=` и `y=`, а также `scale=`. `toggle_cooking_workbench` открывает или закрывает окно готовки без параметров. Для `npc.look` нужен выполняющийся фоновый сценарий.

Примеры и ограничения см. в разделах [Действия](index.md), [RPG](../../../rpg/), [Характеристики](../../../stats/), [Изготовление](../../../crafting/), [Торговля](../../../trading/) и [Фоновые сценарии](../background.md).
