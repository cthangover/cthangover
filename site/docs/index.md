![cthangover logo](/img/logo.png)

# Documentation

Welcome to the cthangover documentation. Here you'll find guides, code examples, and configuration references for mod and core development.

## Kernel

The C# kernel (`Core/`) boots the game, compiles assemblies at runtime, resolves resources, and provides scenes, saves, events, and UI hosting. It targets .NET 10 on Godot 4.6.3 .NET. Collections provide the selected gameplay systems and their entry scenes.

| Topic | Description |
|---|---|
| [Kernel overview](core/) | Build, boot, reload, and compilation cache |
| [Launch arguments](core/launch-arguments.md) | Typed launch arguments and effective runtime values |
| [DebugHost](core/debug-host.md) | Local transport, diagnostics, and command results |
| [Memory and caches](core/memory.md) | Observable stores and heap metrics |
| [Display settings](core/display-settings.md) | Display profiles and 3D render scale |
| [Resource discovery](resources/) | Scanners, loaders, and providers |

## Engine mods and games

**Engine mods** (`*_base`) are the building blocks a game picks: the 2D shell (`shell2d_base`), dialogues with the
scenario DSL (`dialog_base`), characters, items, quests, skills, the world map, time and lighting, the turn-based battle
platform with its cores (`card_battle`, `ff_battle`), the tile world (`rpg`), the UI toolkit and the main menu.

A **game** is a [collection](mods/collections/): the game's own content mod plus the mechanics it chooses. The project
ships four of them, all running on the same engine mods and switching inside one process:

| Game | Content | Built from |
|---|---|---|
| `cthangover` | `cthangover_game`, `cthangover_murakami` | a visual novel with characters, quests, items, cooking and turn-based battles |
| `rpg_plus` | `rpg_plus_game`, `village_pack`, `classic_rpg_pack` | an RPG Maker style game: a novel prologue picks the class, tile maps walked with WASD, events on E/F, [stats, checks and gear](mods/stats/), formula skills, the map editor and the [Data Editor](mods/schemas/) |
| `junior_reaper_paper_grief` | `junior_reaper_paper_grief` | an isometric investigation with mouse-driven interiors, map-owned events and concurrent NPC speech |
| `novel_template` | `my_novel_game`, `town_pack` | the smallest playable novel, a starting point for a new story |

| Layer | Location | Responsibility |
|---|---|---|
| Kernel | `Core/` | Genre-neutral services: mod pipeline, data resolvers, scenes, saves, events, UI hosting |
| Engine mods | `mods/<subject>_base`, mechanics | Subsystems a game may take: shell, dialogues and DSL, characters, battles, tile world, menu |
| Game | `collections/<game>` | The set of mechanics and the entry scene of one game |
| Content mods | `mods/<game>_game`, `mods/<theme>_pack` | Scenes, maps, scenarios, characters, art and text of a game, or reusable art |

The kernel never depends on a game or a genre. A mod that needs another one declares it in `depends` — see
[Configs — manifest.json](mods/configs/).

## Mod assets & data

| Topic | Description |
|---|---|
| [Avatars](mods/avatars/) | Dialog portraits and [logical avatars with PNG layers](mods/avatars/layers.md) |
| [Backgrounds](mods/backgrounds/) | Scene background images and depth maps |
| [Characters](mods/characters/) | Character JSON definitions and attributes |
| [Interactive Objects](mods/interactives/) | Clickable scene objects with hit areas and actions |
| [Items](mods/items/) | Item system — consumables, resources, recipes |
| [Property Patches](mods/patches/) | Extend entity properties from another mod without redefining JSON |
| [Skills](mods/skills/) | Card-based skill system |
| [Sounds](mods/sounds/) | Sound effect definitions |
| [Shaders](mods/shaders/) | Custom shader effects |

## Mod configuration

| Topic | Description |
|---|---|
| [Configs — manifest.json](mods/configs/) | Mod manifest reference |
| [Game Config](mods/configs/game_config) | Default game settings |
| [Mod Config](mods/configs/mod_config) | Mod system cache and file discovery |
| [Catalog & Network](mods/catalog/) | Online mod catalog schema, merging, and export |
| [Collections](mods/collections/) | Games and reusable toolsets, their mechanics and dependency graph |

## Scenarios & DSL

| Topic | Description |
|---|---|
| [Scenes](mods/scenes/) | Scene definitions and lifecycle |
| [Runtime TSCN Scenes](mods/scenes/tscn-runtime/) | Loading Godot `.tscn` scene files at runtime from mods |
| [Scenarios](mods/scenes/scenarios/) | `.scenario` format and metadata |
| [Scenario Actions](mods/scenes/scenarios/actions/) | `action` command reference |
| [DSL Commands](mods/scenes/scenarios/dsl/) | Built-in and mod-provided command reference |
| [Conditions](mods/scenes/scenarios/dsl/conditions/) | Shared condition language: flags, quests and optional mechanics |
| [Expressions](mods/scenes/scenarios/expressions.md) | Numeric assignments, random functions and strict dialog variables |
| [Background scenarios](mods/scenes/scenarios/background.md) | Concurrent NPC speech, spatial conditions, cue reactions, patches and debugging |

## Gameplay systems

| Topic | Description |
|---|---|
| [RPG world](mods/rpg/) | Maps, objects, placements, projections, party followers and optional battles |
| [Map events](mods/rpg/events.md) | Invisible interaction rectangles, inline scripts and scoped flags |
| [Stats and equipment](mods/stats/) | Classes, checks, gear, formulas and the character sheet |
| [Crafting](mods/crafting/) | Data-driven stations, recipes and material exchange |
| [Trading](mods/trading/) | Shops, currencies, buying and selling |
| [Effects](mods/effects/) | Scene effects, atmosphere emitters and painted map masks |
| [Battle](mods/battle/) | Battle system architecture and custom battle mods |
| [Quests](mods/quests/) | Quest definitions and progression |
| [Status Effects](mods/status_effects/) | Buff, debuff, and stun effect definitions |
| [Time](mods/time/) | In-game clock, day/night phases, lighting |
| [Map & Travel Zones](mods/map/) | World map, travel zones, map DSL actions, in-game map editor |
| [Recruiting](mods/recruiting/) | Character recruitment system |
| [Save System](mods/save/) | Save/load data structure and persistence |
| [Mod Settings](mods/settings/) | Per-mod settings in the in-game menu |

## Audio

| Topic | Description |
|---|---|
| [Music & Playlists](mods/musics/) | Background music and playlist configuration |
| [Playlists — JSON Reference](mods/musics/playlists/) | Detailed playlist schema |

## Mod development

| Topic | Description |
|---|---|
| [Launching and testing](mods/testing/) | Game selection, developer flags, mod tests and diagnostic atlases |
| [Integrations and reload](mods/src/integrations.md) | Conditional glue mods, assembly consumers and hot reload |
| [Bundled modules](mods/modules/) | Installed subsystems, mechanics, tools, content and their references |
| [Source Code (C#)](mods/src/) | C# in mods — Roslyn compilation, interfaces |
| [GDScript in Mods](mods/src/gdscript/) | Scenario actions, conditions, battle, items, lifecycle |
| [Developer Tools](mods/editor_tools/) | Custom editor windows and toolbar integration |
| [Locale](mods/locale/) | Localization system |
| [UI Wrappers](mods/wrappers/) | UI template wrapper system |
| [Scene Event Metadata](mods/metadata/) | `[SceneEvent]` attribute for declarative hooks |
| [ZIP Distribution](mods/zip/) | Mod packaging and distribution |

## Resources — Pluggable Infrastructure

| Topic | Description |
|---|---|
| [Resources Overview](resources/) | Scanner → Loader → Provider pipeline |
| [Providers](resources/providers/) | `IModFileProvider` — folder, zip, and custom backends |
| [Scanners](resources/scanners/) | `IModScanner` — user and game directories, and custom sources |
| [Loaders](resources/loaders/) | `IModLoader` — directories, ZIP and 7z |
| [Discovery Registry](resources/discovery-registry/) | `ModDiscoveryRegistry` — registration and reverse-order lookup |
