# Schemas for editors and validation

Put a JSON schema in your mod's `schemas/` directory. `schema_base` merges descriptions of scenario actions, commands and entity kinds. `schema_tools` turns the descriptions into editor controls. The validator and resource atlas also use them.

## Example from engine mods

These excerpts describe `stat.add` from `stats_base`, `check` from `stat_checks`, and fields that `equipment` adds to `item`. Register the action or command normally in code and give the schema the same ID.

```json
{
  "Actions": [{
    "Id": "stat.add",
    "Name": "stats/schema/stats/add",
    "Params": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "value", "Type": "number", "Default": "1" },
      { "Key": "who", "Type": "who" }
    ]
  }],
  "Commands": [{
    "Id": "check",
    "Arrow": "checks/schema/checks/arrow_success",
    "Positional": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "difficulty", "Type": "int", "Required": true }
    ],
    "Params": [{ "Key": "else", "Type": "label" }, { "Key": "dice", "Type": "text" }]
  }],
  "Kinds": [{
    "Kind": "item",
    "Fields": [
      { "Key": "Equip", "Type": "pick", "Kind": "equip_slot", "From": "Accepts" },
      { "Key": "Traits", "Type": "list", "Of": [
        { "Key": "Stat", "Type": "ref", "Kind": "stat", "Required": true },
        { "Key": "Add", "Type": "number" }
      ] }
    ]
  }]
}
```

## Fields and merge rules

`Actions` and `Commands` entries with the same `Id` replace the entire earlier entry in mod load order. A `Kinds` entry merges `Fields` by `Key` without regard to case. A mod can add fields to a kind owned by another mod.

`Name` and `Description` contain locale keys. `Required` marks mandatory values for the validator. `Default` provides a form default, so use the same value as the runtime handler.

| Type | Options or purpose |
| --- | --- |
| `text`, `locale` | Plain text and a locale key with translations. |
| `int`, `number`, `bool` | Integer, decimal and Boolean value. |
| `choice` | `Options` lists the allowed values. Validation also accepts a zero-based index. |
| `ref`, `ref_list` | Reference or reference list for entity `Kind`. |
| `who`, `scene`, `picture`, `flag`, `label` | Fields for character, scene, asset group `Group`, flag or script label. |
| `formula`, `condition` | Numeric formula or shared condition expression. |
| `list`, `map` | Entry models in `Of`, or a map whose keys come from `Kind`. |
| `pick` | Collect a field `From` across entities of `Kind`, for example values in equipment slots' `Accepts`. The resulting value is independent of the entity ID. |
| `stages`, `json` | Localized numbered quest stages and arbitrary JSON. |

Unknown field types open as text.

## Tools that use schemas

The Data Editor (`schema_data_editor`) lists kinds and mod entries, builds fields and offers pickers with real resources. Save writes changed JSON and locale files, clears caches and refreshes the editor index.

The command palette (`schema_palette`) builds a line of DSL from a form, checks it and inserts it into the open scenario. Item and character editors show supplemental fields from other mods. The validator checks unknown or missing parameters, values, entity references and conditions.

## Editing data from another mod

The Data Editor can show entries from dependencies. Edits to them write changed fields to `patches/<kind>/<mod>.json`. Reset one field or the whole record to return to inherited values. Fields unknown to the form are preserved. See [Entity patches](../patches/).

Rename previews changes in the selected mod and references in other mods. Confirming writes the selected mod's files only. Undo restores the previous files. Existing save data and RPG placement IDs have their own migration rules.
