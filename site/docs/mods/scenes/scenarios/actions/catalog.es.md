# Catálogo de parámetros de acciones

La tabla sigue los esquemas de acciones de los mods públicos, incluidas las integraciones condicionales. Carga el mod propietario antes de usar su acción. Los parámetros obligatorios se resaltan en negrita. La paleta de comandos y el validador usan los esquemas. Cada acción aplica sus parámetros al ejecutarse. Se excluyen las suites de pruebas.

| Acción | Mod propietario | Parámetros |
|---|---|---|
| `battle.init` | `turn_battle_base` | **`enemies`** (ref_list:character); `scene` (scene) |
| `battle.init` | `turn_battle_base__quests` | **`enemies`** (ref_list:character); `scene` (scene); `quest_id` (ref:quest); `new_tag` (text) |
| `battle.set_core` | `turn_battle_base` | **`core`** (choice) |
| `character.add_skill` | `skills_base` | **`skill_id`** (ref:skill) |
| `character.send_notification` | `characters_base` | **`type`** (ref:character) |
| `craft.open` | `crafting` | **`station`** (ref:craft_station) |
| `equip.put` | `equipment` | **`item`** (ref:item); `who` (who); `slot` (ref:equip_slot); `give` (bool) |
| `equip.remove` | `equipment` | **`slot`** (ref:equip_slot); `who` (who) |
| `inventory.grid` | `items_base` | `container` (text, predeterminado `player`); **`width`** (int); **`height`** (int); `layout` (text, predeterminado `grid`) |
| `inventory.profile` | `items_base` | **`id`** (ref:inventory_profile); `container` (text, predeterminado `player`) |
| `item.add` | `items_base` | **`id`** (ref:item); `count` (int, predeterminado `1`) |
| `item.remove` | `items_base` | **`id`** (ref:item); `count` (int, predeterminado `1`) |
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
| `stat.add` | `stats_base` | **`stat`** (ref:stat); `value` (number, predeterminado `1`); `who` (who) |
| `stat.archetype` | `stats_base` | `id` (ref:archetype); `who` (who) |
| `stat.exp` | `stats_base` | **`value`** (int); `who` (who, predeterminado `party`) |
| `stat.restore` | `stats_base` | `who` (who, predeterminado `party`); `stat` (text) |
| `trade.open` | `trading` | **`shop`** (ref:shop) |

`live2d_base` registra `add_live2d_model`. Requiere `model_path=` y acepta `mod_id=`, `node_name=` (por defecto `Live2DModel`), `x=` e `y=` juntos y `scale=`. `toggle_cooking_workbench` abre o cierra el panel de cocina sin parámetros. `npc.look` requiere un guion de fondo en ejecución.

Consulta [Ejemplos de acciones](index.md), [RPG](../../../rpg/), [Estadísticas](../../../stats/), [Fabricación](../../../crafting/), [Comercio](../../../trading/) y [Guiones de fondo](../background.md).
