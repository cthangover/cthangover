# DebugHost

`DebugHost` dispatches JSON commands to the running game. It executes commands sequentially on the Godot thread and is available while the tree is paused. The same dispatcher serves the terminal client and the optional MCP adapter.

## Connect a terminal or MCP client

Launch the game with `--development-control` after `--`, or enable `development_control` in `config/mod_config.json`. Each process has a same-user local pipe. `--no-development-control` blocks external endpoints. To publish a discovery document, set `development_discovery` to a path such as `user://dev_host.json`. Substitute the Godot PID in the example.

```shell
godot --path . -- --development-control
python3 -B DebugClient/dev_control.py --pid 12345 status
```

For the MCP adapter, add the `debug_client` mod to the active collection or pass `--with-mods=debug_client` after `--`. Point your MCP client at `DebugClient/mcp_stdio.py` using an absolute path and Python 3. The adapter and game run as the same user on the same OS, sharing `TMPDIR` on Linux. Add `--pid` when several games are running.

## Discover commands and track requests

| Commands | Purpose |
|---|---|
| `status`, `commands`, `describe` | Identify the process or list available command contracts. A mod can provide additional commands. |
| `diagnose`, `errors.pull` | Read startup diagnostics and page through errors by passing the returned `next` as the next `since`. |
| `inspect`, `node.inspect` | Inspect nodes, resources or registered game state. Ask for `list_properties=true` on `node.inspect` to list property names and types. |
| `args.read`, `args.catalog`, `args.set` | Read or change effective launch arguments. |
| `memory.stats`, `memory.inspect` | Read registered memory metrics and previews. |
| `settings.read`, `settings.apply`, `settings.restore` | Read, apply or restore display settings. |
| `scene.switch`, `assets.refresh`, `mod.attach`, `mod.reload` | Switch scenes, refresh assets, attach a mod or reload an active mod. |
| `operation.status` | Look up a tracked command using `operation_id`. |

Give mutations an `operation_id` UUID. Upon a dropped connection, query `operation.status` with the same UUID before retrying. `--connect-timeout` governs opening the pipe. A receipt can acknowledge scheduling before the work completes. Verify completion in the final result or test artifacts. `--pid PID raw -` accepts JSON from stdin. The separate positional form is `PID -`.

## Inspect a live scene

Use `inspect` with `area=node` and `query` or `type` to find the node path. For `node.set`, `node.tween`, `node.sine` and `node.motion.stop`, pass `path` and `property`. Pass 3D vectors as `[x, y, z]`. A new motion replaces the current one on that property. Sine uses the current value as the midpoint, and stopping holds the current value. Verify the end of each motion with `node.inspect`.

| Commands | Purpose |
|---|---|
| `node.set` | `property="scale"`, `value=[1.5,1.5,1.5]` |
| `node.tween` | `property="rotation_degrees"`, `value=[-15,40,0]`, `duration_s=6` |
| `node.sine` | `property="position"`, `amplitude=[0,0.2,0]`, `period_s=4` |
| `node.motion.stop` | `property="position"` |

In supported 3D locations, F7 starts the development free camera. Look with the mouse and fly with WASD. Space/Ctrl moves vertically, Shift accelerates and Alt releases the pointer. F7 or Esc restores the previous view.

## Measure several variants in one process

With `perf_overlay` loaded, reset sampling with `perf.configure` and read it with `perf.read`. For a temporary display variant, get a `restore_id` from `settings.apply` with `persist` disabled and use it with `settings.restore` after measurement. Keep the same seed, route, graphics baseline, warmup and sample duration. Use separate processes when measuring cold starts. For full Windows test runs in the development workspace, follow the hostserver instructions.

```powershell
$gamePid = 12345
py -3 -B DebugClient/dev_control.py --pid $gamePid --connect-timeout 45 status
@{ provider = 'perf_overlay'; command = 'perf.configure'; enabled = $true; overlay = $false; reset = $true; operation_id = [guid]::NewGuid().ToString() } |
    ConvertTo-Json -Compress | py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
'{"provider":"perf_overlay","command":"perf.read"}' |
    py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
```

For example, the Ognishchanin battle profiling fixture exposes `battle.status` and `battle.profile` from `ognishchanin_game__battle_profile`. The matrix can schedule multiple variants in one Godot process. Compare `process_id` and `scene_host_id` in the reports to verify process reuse and the expected scene reset. `result.scheduled` only counts scheduled cases. The first collision experiment included opening-strike failures, so its measurements did not establish a performance comparison.

<a id="repeated-location-preparation-after-editing-textures"></a>

## Refresh resources and replace a tool

After texture files change, the watcher offers a reload button for up to two minutes. Use the button or press `Ctrl+Shift+R` to apply the changes. Compare `MODS_RELOAD`, the scene instance and the frame counters. A ready DebugHost and quiet error feed can coexist with a scene that is still preparing. `terrain.species.refresh` with a `world` and `species` ID reads the persisted terrain resources and replaces just that species. Verify `updated_sessions` and unchanged scene and terrain IDs. GPU presentation and visible windows can be checked separately from Godot counters.

Keep `ui_base` active while replacing a tool that supports `IToolDraftState`. Run `tool.draft.suspend`, reload the tool’s mod, then run `tool.draft.reopen` with the returned `capture_id`. Use a fresh UUID for every request. The cache stores JSON and draft attachments beneath the process account’s temporary `cthangover-tool-drafts` directory. `tool.draft.capture` can snapshot an open window, `tool.draft.inspect` reads the snapshot and `tool.draft.restore` restores to an existing window path.

```jsonl
{"provider":"ui_base","command":"tool.draft.suspend","path":"<window path>","tool":"vegetation3d_editor","operation_id":"<UUID>"}
{"command":"mod.reload","mod":"vegetation3d_editor","checkpoint":false,"operation_id":"<UUID>"}
{"provider":"ui_base","command":"tool.draft.reopen","capture_id":"<capture_id>","operation_id":"<UUID>"}
```

Check `mapping_complete`, `unmapped`, and `preview_succeeded`. A completed request can still report unmapped fields with original values and reasons. Reopen refreshes locales before creating the replacement window. In the flowering editor check, the editor and generator assemblies changed while PID and scene identity stayed stable. A cache snapshot preserves a draft during replacement. Save the document separately to publish the edit to the mod.

## Run trusted C# once

`script.run` requires `--allow-debug-scripts` in both startup and effective arguments. `--no-development-control` blocks it. Use a public `IDebugRuntimeScript` entry class in `source` up to 32 KiB, optional references in `mods`, and `timeout_ms` between 100 and 30,000 (default 5,000). The reply includes detached JSON, diagnostics, and temporary assembly unload status. Code executes with the game process’s permissions. Use trusted source that observes cooperative cancellation.

- [Launch arguments](launch-arguments.md)
- [Memory metrics](memory.md)
- [Display settings](display-settings.md)
- [Mod configuration](../mods/configs/mod_config.md)
- [Developer tools](../mods/editor_tools/)
