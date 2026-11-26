# Stats, classes, checks and gear

`stats_base` stores a character’s numbers. `stat_checks` uses them in scenarios, `equipment` adds gear bonuses, and `battle_formulas` uses them in combat. `classic_rpg_pack` supplies the example rules used by RPG Plus.

## Stats

Use a JSON file with `Kind: stat` and an `Items` array. These entries define basic strength, derived health and a mana pool that actions can spend.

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

`Binds` copies the resulting value to one of the combat attributes `health`, `attack`, `defence` or `point`. `Group` and `Order` arrange rows on the character sheet. `Hidden` hides a row.

## Classes and traits

An `archetype` can define starting stats or formulas, traits and actions learned on level-up. The example is a shortened warrior from `classic_rpg_pack`.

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

To compute a stat, the game tries the character’s own `Stats`, its class `Stats`, the stat’s `Formula`, then `Default`. It adds permanent bonuses, then applies traits as `(value + sum of Add and Formula) × (1 + sum of Percent / 100)`. Finally it applies `Min` and `Max`. Traits can come from the character, class or equipment. Other mods can contribute through `ITraitSource`.

Formulas support arithmetic, comparisons, `&&`, `||`, `!`, `cond ? a : b`, and functions such as `min`, `max`, `floor`, `ceil`, `round`, `abs`, `sqrt`, `clamp`, `rand(lo, hi)`, `chance(p)` and `if(c, a, b)`. Division by zero and unknown variable reads produce zero. The validator can report unknown names.

## Equipment

An `equip_slot` lists accepted types in `Accepts`. On a `Kind: item` entry, `Equip` sets the type, `Traits` adds bonuses while worn, and `Archetypes` can restrict who can wear it. Set `ItemAction` to `action/equip` for an item that equips from the inventory.

```json
{
  "Kind": "equip_slot",
  "Items": [{ "Id": "weapon", "Name": "classic/slot/weapon", "Accepts": ["sword", "staff", "dagger"] }]
}
```

A tonic can use `ItemAction: action/stat_up` with `"StatUp": { "str": 1 }` to add a permanent bonus.

## Combat actions

These are excerpts from `Kind: action` entries. `a.*` refers to the character acting and `b.*` to the target. The formula can read their stats and combat values such as `hp`, `hp_max`, `attack`, `defence` and `point`.

```json
{
  "Id": "classic/fireball",
  "Type": "ToEnemy",
  "Values": ["RequiredPoint=1", "Cost=mp:4", "Pierce=1", "Formula=a.mag * 2 + rand(1, 6)"]
}
```

`RequiredPoint=1` spends one action point. `Cost=mp:4` spends four mana, `Pierce=1` bypasses consumable defence, and `Effect=heal` switches from damage to healing. `State`, `StateTurns` and `StateChance` set an effect to apply, its duration, and its chance in percent. The same definitions work in `card_battle` and `ff_battle`.

## Scenarios

Use these snippets with the classic rules and the `rpg_hero` character from RPG Plus. `stat.exp` targets the party by default. `give=1` lets `equip.put` grant the item before equipping it.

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

The `check` command adds the roll and any bonus to the stat, then branches by the difficulty. It sets `check_value`, `check_roll`, `check_bonus`, `check_total`, `check_dc`, `check_stat` and `check_result`. Use `quiet=1` to hide the standard line and `dice=none` for a fixed threshold. `option` hides an entry with a false `if`, and skips the choice if all entries are hidden. `stat(...)`, `level(...)`, `archetype(...)` and `equipped(...)` also work in other conditions.

## Collection settings and character sheet

Under `settings` in `collection.json`, `stats.player` sets who `player` refers to. `stats.exp_curve` is the fallback when a class has no `ExpCurve`. `stats.leveling: all` allows characters without classes to level up. `checks.dice` sets the default for `check`, which otherwise uses `d20`.

The book button opens the character sheet with party, level, experience, stats and equipment. A mod can add a section in C# with `ISheetSection`. Launch `--game=rpg_plus --new` to try class selection and a charisma check in the prologue, then use the same character in maps and combat. The content is in `mods/rpg_plus_game`.
