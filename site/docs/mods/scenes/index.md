# Scenes

A logical scene ties a location ID to its loading defaults and its events. The `switch_scene` command navigates to the selected ID. Godot scenes and registered scene routes use the same command but load through `GodotSceneService`.

## Scene definition

The following is `mods/cthangover_game/scenes/home_kitchen.json`.

```json
{
  "name": "home_kitchen",
  "defaultBackground": "home/kitchen",
  "defaultAmbient": "",
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario"
}
```

| Field | Meaning |
| --- | --- |
| `name` | Unique scene ID, used by `switch_scene`. |
| `defaultBackground` | One ID or an array of IDs relative to `backgrounds/`, without an extension. If there are several, one is selected at random on entry. |
| `defaultAmbient` | Looping sound ID relative to `sounds/`. An empty or null value stops ambient sound. Music is selected separately. See [Playlists](../musics/playlists/). |
| `defaultScenario` | Path to a `.scenario` from a mod root, used only when the scene has no event candidates. The loader searches mod providers for this path. |
| `shell` | Optional shell kind registered by a mod. The default is `2d`. |
| `saveAllowed` | Set to `true` to permit saving in a location even if it has no scenario granting save permission. |

## Navigation

Use `switch_scene` directly or jump to it from an `option` branch.

```scenario
switch_scene home_vestibule
end
```

```scenario
select "[Where to?]" key=home_outside/prompt
option "Enter the house" key=home_outside/opt_enter -> :enter
option "To the town" key=home_outside/opt_town -> :town

:enter
switch_scene home_vestibule
end

:town
switch_scene town_entry
end
```

## What happens on entry

For a logical scene, the engine publishes `scene_exited` for the previous scene, clears its event queue and collects the new candidates. It publishes `scene_entered` on the [event bus](../events/). Subscribers apply the default background (priority 0), ambient sound (5), and music if `audio_base` is loaded (10).

The engine combines `.scenario` files for the `dialog` channel with C# classes marked `[SceneEvent]`. It orders events by ascending `priority` and then ID. A named `after:` dependency is inserted before the event that refers to it.

Completed one-time scenarios and candidates whose `condition:` fails are skipped. Eligible events are queued in order. If the first event switches scenes, the new switch clears this queue. `defaultScenario` is used if there were no candidates before filtering. To supply a fallback when a condition fails, create a later event with a matching condition.

For example, `cooking` adds a kitchen menu at priority 5, before the `cthangover_game` kitchen scenario at priority 10. Choosing Exit leaves for `home_vestibule` and clears remaining kitchen events.

## Adding a location

1. Create `scenes/{name}.json` and add the referenced background and sound resources.
2. Provide a `.scenario` with `scene: {name}` or use `defaultScenario` for a location without registered events. A location with only interactive objects can omit both.
3. Add a `switch_scene {name}` command to an existing scenario so the player can reach the new scene.
4. For code hooks, use a C# class with `[SceneEvent]`. See [Scene event metadata](../metadata/).
5. To restrict a panel or overlay to this location, set `"scene": "{name}"` in its `ui` entry in `manifest.json`.
