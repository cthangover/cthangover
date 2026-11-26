# Mod collections

A collection is a package that selects mods and organizes them into mechanics, such as story, battles, and authoring tools. The launcher builds the selected game from that composition. A mod can be required by one collection and optional in another.

## Packages and precedence

A folder or ZIP can contain `collection.json`, an optional cover and `locale/<lang>.properties`. Built-in packages live under `res://collections/`. Player packages live under `user://collections/`. `ModCollectionStore.LoadAll()` merges by ID in this order from lowest to highest priority: catalog, built-in, player package. Publish a catalog collection in the root `collections` array, and use its download entry to offer a full package with assets.

`kind` accepts `game`, `component`, `toolset` and `frontend`. The default is `game`. Games appear in the playable gallery. Components and toolsets can be included as blocks. The frontend supplies the shared menu and can run before a game is chosen.

## Collection fields

This example is a shortened composition based on Novel Template. It adds an optional card battle block that is off by default.

```json
{
  "id": "my_novel",
  "kind": "game",
  "name": "My Novel",
  "entry": { "scene": "my_novel_town" },
  "settings": { "battle.core": "card_battle" },
  "locale": [
    { "lang": "ru", "name": "Моя новелла", "description": "Вечер в маленьком городе." }
  ],
  "mechanics": [
    {
      "id": "story",
      "name": "Story",
      "role": "story",
      "mods": ["my_novel_game>=0.1.0", "town_pack>=0.1.0"]
    },
    {
      "id": "cards",
      "name": "Card battles",
      "role": "battle",
      "mods": ["card_battle>=0.1.0"],
      "optional": true,
      "selected": false
    }
  ]
}
```

| Field | Purpose |
|---|---|
| `id`, `name`, `description`, `author`, `version`, `cover`, `tags` | Collection ID, display name, description, author, version, cover path and search tags. |
| `entry.scene`, `settings` | Starting logical scene and string-valued game settings such as `battle.core` and `tile.renderer`. |
| `mechanics` | Ordered blocks of mod IDs. Give a mechanic an `id`, `name`, `description`, `role`, and `mods` as needed. |
| `includes` | References to other collections. Each can declare `ref`, `role`, `optional`, `selected`, and a local name or description via `label` and `note`. |
| `provides`, `requires` | Capability IDs. The scheme can report unsatisfied requirements and collisions between blocks that claim the same required role. |
| `locale` | Localized `lang`, `name` and `description` entries. Each mechanic can also declare its own `locale` array. |

Use dependency syntax for `mechanics[].mods` and `includes[].ref`, such as `card_battle>=0.1.0`. Use `optional: true` on a mechanic or include to let players switch it off. An omitted `selected` means on. A required block stays on. The include references use the merged collection store.

## Localizing names and descriptions

First the game looks for the selected language in `locale`. It then falls back to the flat field, English, the first entry with text, and finally the ID for a name or empty text for a description. `@key` in a display field asks the translation service to resolve it. Store its text in the package’s `locale/<lang>.properties`. For example, a collection can use `@collections/my_novel/name`.

## Resolving and editing a game

`ModCollectionResolver` expands includes recursively and groups mods by their mechanics. It derives dependency edges from each mod’s manifest and adds transitive dependencies. The scheme reports missing and cyclic includes, required role conflicts, and unmet capabilities. Mod nodes show `Installed`, `Disabled`, `InCatalog`, `VersionMismatch`, or `Missing`. `ModCollectionPlan.Build` produces the download and enable plan and records unresolved pins and missing mods.

Open Mods & Collections → Collections and choose the game. Edit scheme to add mechanics or catalog blocks, change optional selections, inspect dependencies, and review the Check and Plan panels. Save writes a player package. Apply can download available mods and enable installed ones. Missing required mods and scheme errors block apply. Version mismatches are shown in the plan. Entering a game again can switch to its updated mod set.

## Build your own collection

Copy `collections/novel_template` to a new folder and choose a unique `id`. Set `entry.scene`, `cover`, and `mechanics`, and translate the public name and description. Put your story and data in a mod such as `<game>_game`, and reuse engine or art packs through dependencies. Cthangover and RPG Plus are real collections that choose different battle cores. Launch `--game=novel_template --new` to try the starter collection.

- [Mod catalog](../catalog/)
- [Load order and dependencies](../load-order/)
- [Bundled modules](../modules/)
- [Game configuration](../configs/game_config.md)
