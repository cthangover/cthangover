# Characters and action cards

`characters_base` loads character templates, action cards, portraits and party data. Use a stable ID to reference a character from a scenario, map or battle.

## Character definitions

Put templates in `Items` in a JSON file with `Kind: character`. The entity resolver finds the file by kind, and later mods can override an ID. This is `wolf_1` from `cthangover_game`.

```json
{
  "Kind": "character",
  "Items": [
    {
      "Id": "wolf_1",
      "Name": "characters/enemies/wolf",
      "Image": "characters/enemies/wolf_1",
      "Behaviour": "base",
      "Level": 1,
      "Point": 1,
      "Health": 15,
      "Defence": 0,
      "Attack": 4,
      "Exp": 5,
      "RecruitmentChance": 0,
      "Actions": [
        "physics/attack",
        "physics/defence"
      ],
      "Loot": [
        {
          "ItemId": "food/wolf_meat",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        },
        {
          "ItemId": "resource/branches",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        }
      ]
    }
  ]
}
```

| Field | Meaning |
|---|---|
| `Id`, `Name` | Unique ID and the locale key for the display name. |
| `Image` | Portrait ID in the `characters` texture group. |
| `Behaviour`, `Level` | Behaviour ID, such as `base`, and starting level. |
| `Health`, `Defence`, `Attack`, `Point` | Initial health, defence, attack and action points. Health and points start at a minimum of 1. |
| `Exp` | Experience value. For enemies it supplies the victory reward. |
| `RecruitmentChance` | Chance used by the optional recruiting system. |
| `Actions` | IDs of available action cards. Unresolved IDs are skipped. |
| `Loot` | Item drops with `ItemId`, `MinCount`, `MaxCount` and `Probability`. Item ID is the merge key for the loot array. |

## Artwork and extra data

`Image` may include the `characters/` prefix and omit the extension. Dialog avatars use the separate avatar definitions. For an RPG walking sprite, set `Charset` to an ID in `charsets/`. The RPG resolver can look for a matching sprite using the portrait path when the explicit charset is absent.

Unknown template fields are imported into `CharacterAttributes.Properties`. Simple values keep their types, and arrays or objects are stored as JSON text. `stats_base` can consume additional `Stats` and `Traits`, and other systems may use their own fields.

## Action cards

Each `Actions` entry references a separate `Kind: action` entity. `Type` defines targeting: `ToSelf` for the caster, `ToAlias` for allies, and `ToEnemy` for enemies. The built-in `physics/attack` definition comes from `characters_base`.

```json
{
  "Kind": "action",
  "Items": [
    {
      "Id": "physics/attack",
      "Name": "characters/action/physics_attack/name",
      "Description": "characters/action/physics_attack/description",
      "Image": "characters/actions/physics_attack",
      "Type": "ToEnemy",
      "Values": [
        "RequiredPoint=1",
        "Attack=1.0",
        "AttackType=Physics"
      ]
    }
  ]
}
```

`Values` contains strings like `Key=Value`. The factory splits at the first `=`. Executors read the fields they support. `Passive` cards supply flags such as `IgnoreArmor=true` to game logic. `Active` cards can be used from the character panel; `ActiveCooldown` and `LastUsed` track cooldown in their properties.

## Runtime data and party

`CharacterFactory.Get(id)` returns null for an unknown template. A successful call copies the character and its `CharacterAttributes`. `Character.Copy()` shares the action and loot lists, so treat those lists as template data. Calling `ActionCharacterFactory.Get(id)` separately returns a copy of the action card.

`Attribute.Value` is the current value and `BaseValue` is the starting value used for ratios such as `Percent`. Setting `Value` fires `OnChange` even for an equal value. Copied attributes have their own subscriptions. A battle executor reports success and attribute deltas in `ChangedAttributes`.

`CharacterData` stores party records and their battle set. Add the story companion with `action party.add id=Murakami` if its mod is present. In the Characters editor you can set the localized name, portrait, walking sprite, battle attributes and action cards.

- [Avatars](../avatars/)
- [RPG maps](../rpg/)
- [Stats and equipment](../stats/)
- [Battles](../battle/)
- [Developer tools](../editor_tools/)
