# GDScript in mods

A mod can include GDScript alongside C# or on its own. Godot compiles the `.gd` files directly. The loader recognizes scenario actions, conditions, item actions, mod initialization and global event handlers. `turn_battle_base` adds battle executors and victory callbacks.

## Choose scripts

Put `gd_sources` in `manifest.json`. Set `depends` to the mods that provide the features your scripts use. For example, this mod uses scenario commands provided by `dialog_base`.

```json
{
  "id": "my_mod",
  "name": "My GDScript Mod",
  "version": "0.1.0",
  "gd_sources": ["scripts/*.gd"],
  "depends": ["dialog_base"]
}
```

For `scripts/*.gd`, the loader searches `scripts/` and all its subdirectories. It also accepts a directory such as `scripts` or the suffix `/*` to select all `.gd` files under that directory. Use different directories to load different sets. Patterns match a directory and a file extension, so `scripts/greet.gd` does not select a single file.

## How registration works

C# assemblies are registered before GDScript compilation. The loader reads each selected script, compiles it with `GDScript.Reload()`, creates an instance and detects methods. One instance can register for multiple features. Use a nonempty identifier for each feature that asks for one.

| Methods | Registered as |
| --- | --- |
| `get_name()` + `run(ctx)` | Scenario action |
| `get_condition_name()` + `evaluate(flags, args)` | Custom condition. Registered ahead of the general quest parser. |
| `get_item_action_id()` + `use(item)` | Item action |
| `on_mod_loaded(mod_id)` / `on_mod_resources_ready()` | Mod initializer. Either method is enough. |
| `on_mod_event_*` | Global event subscriber. The part after `on_mod_event_` is the event key. |
| `get_action_id()` + `execute(action, user, target)` | Battle executor. Requires `turn_battle_base`. |
| `get_winground_listener_id()` + `on_winground_before_exp(ctx)` / `on_winground_after_loot(ctx)` / `on_winground_before_show(ctx)` | Victory listener. Requires `turn_battle_base`, a nonempty ID and at least one `on_winground_*` callback. |

## API guides

- [Scenario actions and context](actions.md)
- [Custom conditions](conditions.md)
- [Battle executors and victory listeners](battle.md)
- [Item actions](items.md)
- [Initialization and events](lifecycle.md)
