# Background NPC scenarios

`npc_barks_base` runs several `.scenario` programs at once on an RPG map. NPCs speak in bubbles while the player keeps walking. Each run has its own `DialogRuntime`, variables, waits and debugger and uses the parser from `dialog_base`.

![Two NPC conversations at the city gates in Junior Reaper & Paper Grief](/img/docs/npc-concurrent.png)

## Creating a conversation

Add `npc_barks_base` to the collection, supply the named actor placements, and save this file at `scenarios/ambient/greeting.scenario`. Its ID is `ambient/greeting`. Use `key=` to translate speech through the mod’s locale files.

```scenario
scene: my_meadow
channel: ambient
actor.guard: my_meadow/guard
anchor: guard
condition: near("guard", "player", 4)
cooldown: 30
once: false
priority: 0
---
:greet
action npc.look who=guard target=player
text "Good evening." who=guard duration=3 cue=guard_greeting
end
```

| Header | Meaning |
|---|---|
| `channel: ambient` | Selects the background host. Omitting it uses ordinary modal dialogue. |
| `scene` | Logical scene ID. |
| `actor.<role>` | Required participant. The full placement ID starts with `<scene>/`. |
| `anchor` | Default speaker and `self.` scope. Defaults to the first declared role. |
| `condition` | Condition checked before the run starts. |
| `cooldown` | Seconds after completion, finite and nonnegative. Defaults to 30. |
| `once` | Once `true`, successful completion prevents future runs. Defaults to `false`. |
| `priority` | Lower values are considered first. Ties are sorted by ID. |
| `variation` | Optional group of alternative conversations on the same scene. |
| `on`, `cue`, `source_actor` | Speech reaction phase, its required cue, and optional exact source placement. |

Actors must be visible, stationary and available. A run reserves all its participants together and pauses their routes. Up to 32 runs can own different actors at the same time. Using E/F on a participant interrupts its background speech for the player’s interaction.

With `variation`, give multiple files the same group name. The director shuffles their IDs and removes an entry from the current round when it actually starts. The group shares a cooldown, including a short pause after an interruption. See the `market_prices` group in `junior_reaper_paper_grief`.

## Commands and conditions

Allowed commands are `text`, `ptext`, `when`, `goto`, `delay`, `flag`, `set`, `cset`, `end` and `action npc.look`. Speech waits for reading and rejects `wait=false`. `who=` names an owned role. `duration=` is a positive number of seconds, with a 2–8 second estimate when omitted. `npc.look` keeps the owned role facing its target.

`near("guard", "player", 4)` checks distance within four cells on RPG maps. The radius must be an integer from 0 to 1000. `visible("guard")` checks logical visibility, `moving("player")` checks movement, and `can_hear("guard", "source")` checks the RPG hearing range of eight cells. `player` and `source` are reserved roles. `source` refers to the speaker that triggered a reaction. Other spatial hosts can supply their own geometry and hearing via `BarkSpatialWorld`.

`when` also supports `wait=true` with a positive finite `timeout`. It waits for the condition, jumps to the arrow target on success, or takes `else=` on timeout. An omitted target continues to the next line. The same form works in modal dialogue.

```scenario
when "!near(\"guard\", \"player\", 5)" wait=true timeout=8 else=still_here -> :left
:still_here
text "Still here?" who=guard
end
:left
text "There they go." who=guard
end
```

## Reacting to speech

`cue=` on a speech line publishes events. A second scenario can listen to `speech.started` or `speech.finished` and optionally filter by `source_actor`.

```scenario
scene: my_meadow
channel: ambient
actor.vendor: my_meadow/vendor
on: speech.finished
cue: guard_greeting
source_actor: my_meadow/guard
condition: can_hear("vendor", "source")
cooldown: 30
---
:reply
action npc.look who=vendor target=source
text "Evening!" who=vendor duration=2
end
```

Reactions run on a subsequent world update. The director discards duplicates, events from another session or older than two simulation seconds, and reaction depth beyond eight. `speech.interrupted` is a separate published phase. Reactions use the two phases listed above.

## Patching a labeled block

Put the patch in `patches/scenarios/` and declare a dependency on the mod that owns the scenario. `replace` keeps the named label and replaces its body up to the next label. `remove: greet` removes the block. `append_blocks: true` adds labeled blocks after a body ending with `end`. The compiler rejects duplicate labels and jumps to absent labels.

```scenario
patch_of: ambient/greeting
replace: greet
---
text "The market closes soon." who=guard duration=3
end
```

## Editing and save data

Scenario Editor validates and previews background runs. Saving publishes source changes for subsequent runs. Scenario Studio’s Background tab shows definitions and live runs. Select a run to pause, step, continue, advance its clock, stop or restart it. A breakpoint uses the source ID and an execution is selected by run ID.

![Scenario Studio showing an active background run](/img/docs/npc-studio.png)

Blocking menus pause simulation and reading clocks. The authoring tools can observe without pausing and Studio also offers a world pause. Leaving the scene or reloading the world or mods releases the actors. `History` in the `npc_barks_base` save slot stores completed IDs, cooldowns and variation state. Active runs and speech events are transient. Aborted runs leave no completion record. Story flags persist as usual.
