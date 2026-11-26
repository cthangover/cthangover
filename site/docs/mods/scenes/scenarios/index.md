# Scenarios and DSL

A `.scenario` file contains commands for dialogue, choices and game actions. For automatic execution on scene entry, add a metadata header followed by `---`. A script started directly by an interactive object or RPG event can omit the header.

## File structure

```scenario
scene: target_scene_name
priority: 10
condition: QuestId.hasTag("tag_name")
save_allowed: true
is_one_run: false
light_use_time: true
---
# Script body starts after ---
background "path/to/bg"
text "- Hello, traveller." key=locale_key first=marao/smile
select "[What do you do?]" key=choice_key
option "Ask about the town" key=opt_1 -> :town
option "Leave" key=opt_2 -> :exit

:town
text "- The town is just down the road." key=town/directions
end

:exit
switch_scene home_outside
end
```

## Metadata before `---`

| Field | Type | Default | Meaning |
| --- | --- | --- | --- |
| `scene` | `string` | — | Target scene ID. Required to register the file as a scene event. |
| `channel` | `string` | `dialog` | `dialog` runs in the main scene queue. `ambient` is hosted by `npc_barks_base`. See [Background NPC scenarios](background.md). |
| `priority` | `int` | `0` | Lower values run earlier. Eligible scenarios can all enter the queue. |
| `after` | `string` | — | ID of an event that must precede this one. |
| `condition` | `expression` | — | Runs when the expression is true. See [Conditions](dsl/conditions/). |
| `save_allowed` | `bool` | `false` | Use `save_allowed: true` to grant save permission for the scene. The current resolver treats any valid Boolean header value as enabled, so omit the field when this scenario should grant no permission. |
| `is_one_run` | `bool` | `false` | Records completion once the one-time scenario finishes. Later visits skip the same ID. |
| `light_use_time` | `bool` | — | Enables or disables lighting by in-game time. Omit to keep the current lighting setting. |

## Examples from the game

### Default kitchen

```scenario
scene: home_kitchen
priority: 10
---
light_set [{"x":0.6731463,"y":0.4611617,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.13467516,"y":0.3151215,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### Kitchen with the Cooking mod

```scenario
scene: home_kitchen
priority: 5
---
light_set [{"x":0.43052286,"y":0.5760054,"radius":500,"influence":1,"color":"#ffff00"},{"x":0.103702,"y":0.26946074,"radius":500,"influence":1,"color":"#ffff00"}]
select "A room equipped as a kitchen" key=rooms/kitchen/prompt
option "Leave" key=rooms/kitchen/opt_exit -> :exit
option "Cook" key=rooms/kitchen/opt_cook -> :cook

:exit
switch_scene home_vestibule
end

:cook
action toggle_cooking_workbench
end
```

The cooking scenario at priority 5 is queued before the original at priority 10. Choosing Exit moves to the vestibule and clears the remaining kitchen events. If a script ends without changing scene, the next queued event can run.

### Bedroom with saving enabled

```scenario
scene: home_bedroom
save_allowed: true
priority: 10
---
select "Your bedroom. You can rest here." key=rooms/bedroom/prompt
option "Leave" key=rooms/bedroom/opt_exit -> :exit

:exit
switch_scene home_vestibule
end
```

### One-time interactive event

This example comes from the `interactive_base` test suite `interactives`.

```scenario
scene: interactives_test
priority: 10
is_one_run: true
---
interactive_add kitchen_lamp
end
```

After completion, the lamp script is skipped on later visits.

## Adding or replacing a scenario

A scenario's ID is its filename without `.scenario`, regardless of its subdirectory. Completion history, `after:` and Scenario Studio use this ID.

To add an event, choose a unique filename such as `my_novel_town_shop` and set `scene:` to the target ID, including scenes from other mods.

To replace a scenario, use the same filename and declare the original mod in `depends`. Dependencies load first and the last definition of an ID wins, even if it targets a different scene. The resource atlas flags conflicting providers without a dependency.

## How the queue is built

For the `dialog` channel, the engine collects scene scenarios and `[SceneEvent]` classes, orders them by `priority`, and puts each `after:` dependency before its dependent. It skips completed one-time events and conditions that fail. The remaining events enter the queue in order. See [Scenes](../).
