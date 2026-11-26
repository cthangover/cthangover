# Skills

`skills_base` defines collectible skills. The skills panel displays their cards, the effects of the collection, and the action cards they grant.

## Definition

The example is shipped in `mods/cthangover_game/characters/skills/slave_master.json`. The entity resolver reads JSON files with `Kind: skill` and an `Items` array.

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

| Field | Meaning |
|---|---|
| `Id` | Unique ID used in saves and lookups. |
| `Name`, `Description` | Locale keys for the name and description. |
| `Image` | Artwork resource, resolved in the `characters/skills` group. |
| `Type` | Card category: `Active` (`0`), `Passive` (`1`), or `ForCharacter` (`2`). The panel groups cards by this field. |
| `Rare` | Card frame rarity: `Common` (`0`), `Uncommon` (`1`), `Rare` (`2`), `Epic` (`3`), or `Legendary` (`4`). |
| `GrantsAction` | Optional action card ID to award with the skill. |
| `Effects` | Optional numeric effects associated with owning the skill. |

## Collection effects

`SkillEffectAggregator` sums the `Value` for each `Key` across the owned skills. `Key` also supplies the label in the locale files. Use a consistent unit for each key: `Percent: true` displays `%`. The shipped skill displays a `+10%` recruitment effect. A gameplay system can read the totals to apply them.

## Awarding a skill

`SkillService.GrantSkill(id)` looks up the definition, records the skill in `SkillData`, and adds its `GrantsAction`, if present, to the action pool. The player can assign that card to a character in the character actions panel. A second grant of the same skill leaves the pool unchanged. An unknown ID logs a warning.

A scenario can award the example skill with this action.

```scenario
action character.add_skill skill_id=slave_master
```
