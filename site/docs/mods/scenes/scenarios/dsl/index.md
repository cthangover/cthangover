# Scenario DSL commands

A scenario executes its commands in order. The loaded mods determine which commands are available. `dialog_base` supplies the commands below, and other mods add actions or commands such as `check` from `stat_checks`.

## Choices, labels and branches

Put `option` lines immediately after `select`. A blank line or comment closes the choice. `key=` supplies a locale key and the quoted text is the fallback. `select` also accepts `first=` and `second=` avatars. A false `if=` hides an option. Quote the entire `if=...` argument when the expression contains spaces. If all options are hidden, execution continues.

```scenario
select "What now?" key=choice/prompt
option "Go home" key=choice/home -> :home
option "Explore" key=choice/explore -> :explore
:home
switch_scene home_vestibule
end
:explore
goto target=next
:next
end
```

Use a local `:label`. An option can use `-> :label`, `goto=label` or a positional `:label`, in that order of precedence. A `goto` command uses the arrow or `target=label`. `when` evaluates a condition and uses its arrow for success and `else=` for failure. With `wait=true timeout=8` it waits for success and takes `else=` on timeout. `end` stops execution. `empty` is a no-op.

## Dialogue and temporary values

`text` and `ptext` support `key=`, `first=character/expression`, `second=character/expression`, `hide_color=true` and `wait=false`. `ptext` substitutes `${var}` at runtime. `title` shows a large title using literal text or `key=`. `show_dialog` and `hide_dialog` toggle the box. Background speech also supports `who=`, `duration=` and `cue=`.

`set name value` stores a literal for the current dialog. `set name=expression` and `cset name expression` or `cset name=expression` evaluate a number through `expressions_base`. `flag name value` stores game state. In an object interaction or map event, `flag self.done 1` targets that instance’s scope. Story flags persist in saves and can wake other scenarios waiting on them.

## Scenes, audio and effects

| Command | Use |
|---|---|
| `background` | Pick an image from `backgrounds/` by path without the extension. |
| `background_color` | Set a solid color using a hex code or a supported color name. |
| `background_show_hide` | Fade a background in or out with `show` or `hide`, `duration=` in seconds (default 1) and optional `wait=true`. |
| `switch_scene` | Enter a logical scene or registered route such as `Battle`. `speed=` defaults to 4 and `hidden=true` enters with background only. |
| `foreground` | Set a foreground image above the content. An empty quoted string clears it. |
| `effect` | Play a scene effect by ID from `effects/`. `EffectFactory` loads these packed scenes from folder mods. |
| `music`, `music_pause`, `music_play` | Select a playlist such as `playlists/tavern`, pause the current track, or resume it. |
| `sound` | Play a one-shot sound by resource ID, without an extension. |
| `light_set` | Set up to ten static lights using a JSON array on one line. Entries can set `x`, `y` relative to the viewport, `radius` in pixels, `influence` and `color`. Call with no argument to clear them. |
| `light_use_time` | Use `true` or `false` to control lighting based on the time of day. |
| `delay` | Wait in seconds (default 1). Use `hidden` or `hidden=true` for a hidden wait, or pass a caption as the second argument with optional `key=`. |
| `animation` | Play frames from a positional sprite base with `start=` (default 0) and `count=` (default 1), or from `sprites=` with comma-separated IDs. `speed=` defaults to 1, `loop=` to `true`. |

```scenario
background "prolog/villa"
background_show_hide show duration=0.5 wait=true
light_set [{"x":0.43,"y":0.58,"radius":500,"influence":1,"color":"#ffff00"}]
delay 1.5 hidden=true
```

## Interactive objects and notifications

`interactive_add id` adds an interactive definition, `interactive_remove id` removes it and `interactive_clear` removes all. `interactive_set id enabled=false` disables clicks and `interactive_set id visible=false` hides it. Both boolean fields also accept `true`.

`notify "Text"` queues a banner. `key=` can supply its localized text. Up to four are visible, with a ten-second display timeout for each.

## File includes

A `#` line is a comment. A line containing `---` separates header metadata from commands. For new scenarios use `include_syntax: explicit-v1` in the root header and write `$include{path}` to insert a source fragment before parsing. Paths are relative to the current file. The resolver tries a `.json` suffix if needed and rejects missing files and cycles. Older scenarios use `${path}` for includes, so use the explicit syntax when writing runtime `${var}` placeholders.

```scenario
scene: home_kitchen
include_syntax: explicit-v1
---
$include{common/ambience.txt}
set player_name Marao
ptext "Welcome, ${player_name}!"
end
```

- [Conditions](conditions/)
- [Expressions](../expressions.md)
- [Scenario actions](../actions/)
- [Background NPC scenarios](../background.md)
- [Interactive objects](../../../interactives/)
- [Sounds](../../../sounds/)
