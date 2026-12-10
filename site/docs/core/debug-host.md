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
| `inspect`, `node.inspect` | Inspect nodes, resources or registered game state. `inspect` selects `area` (`node`, `cache`, `runtime`, `resource`, `mod`) and accepts only that area's fields; `describe` lists them. Ask for `list_properties=true` to list property names and types. |
| `args.read`, `args.catalog`, `args.set` | Read or change effective launch arguments. |
| `memory.stats`, `memory.inspect` | Read registered memory metrics and previews. |
| `settings.read`, `settings.apply`, `settings.restore` | Read, apply or restore display settings. |
| `window.read`, `window.apply` | Inspect the live mode and dimensions or change them in place. See [display settings](display-settings.md). |
| `vision.raycast`, `vision.clear` | Raycast vision. Identifies objects, shows matching player labels and clears them. |
| `scene.switch`, `assets.refresh`, `mod.attach`, `mod.reload` | Switch scenes, refresh assets, attach a mod or reload an active mod. |
| `operation.status` | Look up a tracked command using `operation_id`. |

### Command contracts and error replies

Each command has one name in one namespace: the kernel (omit `provider`) or a mod (`"provider":"<mod id>"`). `commands` lists `owner`, `name`, a short `description` and `availability` for every registered command, optionally limited to `mod`. `{"command":"describe","name":"tests.results"}` returns that command's `input_schema` and `output_schema` (JSON Schema). Add `"mod":"<id>"` for a mod command. Every command, kernel or mod, `describe` included, publishes both schemas. `describe` without `name` searches the catalogue by `query`, `mod`, `offset` and `limit`.

A request is one flat JSON object. The envelope fields `command`, `provider`, `operation_id`, `client`, `keep_connection` and `io_timing` sit beside the command's arguments. A command with a published contract validates its arguments strictly before it runs. It refuses unknown fields, missing required fields, wrong JSON types and values outside a declared range, and never clamps them. One reply lists every problem with the field path, the received value and the rule, and points to `describe`:

```json
{"ok":false,"code":"invalid_arguments","error":"tests.list: invalid arguments: invalid value 500 for field 'limit': maximum allowed is 50 (allowed range 1..50). Send {\"command\":\"describe\",\"name\":\"tests.list\"} for the input contract."}
```

A successful reply is `{"ok":true,"revision":N,"result":...}`. A command that completes without success but has structured diagnostics answers `{"ok":false,"revision":N,"result":...}` with its typed result, for example `mod.reload` with compile errors or `app.quit` with `result.code="unsaved_state"`. Every refusal or failure is `{"ok":false,"code":"...","error":"..."}`, and the text names the command and says what to change. Codes from the registry:

| Code | Meaning |
|---|---|
| `invalid_request` | No `command` string, or `provider` is not a string. |
| `unknown_provider` | No loaded mod publishes commands under `provider`. The error lists the loaded providers. |
| `unknown_command` | The namespace has no such command. The error names any other owner that has it. |
| `invalid_arguments` | The arguments break the input contract. |
| `test_run_in_progress`, `transition_in_progress` | The command is not declared available now. The error lists the commands allowed meanwhile. |
| `command_rejected` | The command refused, with its own message. |
| `development_control_disabled` | The process runs with `--no-development-control`; `tests.*`, `log.*` and `app.quit` refuse. |
| `reply_confirmation_required` | The command acts only after a confirmed reply (`app.quit`), and the transport cannot confirm delivery. |
| `command_failed` | Unexpected exception. Its type and message are returned and the stack is logged under `DEVHOST`. |
| `contract_violation` | A command declared available during test runs changed state. The change was applied. |

A command may refuse with its own stable code by throwing `ModDevelopmentRefusalException(code, message)`; the code is lower snake_case.
A successful state mutation advances the response revision. A command reports one with `context.MarkChanged()` only when the game or process state changed. Diagnostic bookkeeping, such as a journal bookmark from `log.mark`, is not a state change and must not call it. `log.mark` therefore leaves `revision` unchanged and runs during test runs like `log.query` and `log.summary`.

Each command declares its availability. While a test run is active, only commands with `during_test_run` run. During a hot reload, game switch or mod set reload, only commands with `during_transition` run, and `during_test_run` commands also run while the run is active. `status` has both.

Mod authors implement `Cthangover.Core.Mods.HotReload.ModDevelopmentCommand<TInput, TOutput>`, one class per command. Describe the input with properties: `[JsonRequired]`, initializers for defaults, `[Range]`, `[MinLength]`, `[MaxLength]`, `[RegularExpression]`, `[Description]`, enums (snake_case names; pin another wire name with `[JsonStringEnumMemberName]`), and `[JsonPolymorphic]`/`[JsonDerivedType]` for a discriminator such as `inspect`'s `area`. Input types must be acyclic and must not declare envelope names. Read the operation id from `context.OperationId`. Command instances are shared, so mutable or collection-valued instance fields are rejected when the mod registers. Keep per-call state in locals or the context, and cross-call state in a separate owner class (never cached scene nodes). A mod is also rejected when its batch declares one name twice. The registry discovers only public concrete `ModDevelopmentCommand<TInput, TOutput>` subclasses with a parameterless constructor; there is no untyped command interface. Declare `Availability => ModDevelopmentAvailability.DuringTestRun` only for a genuinely read-only observer: such a command must never call `MarkChanged`, otherwise the reply is `contract_violation`. Mod observers today: `perf.read` (perf_overlay), `tool.draft.inspect` (ui_base), `terrain.cover.sample` (terrain_base), `status` (ognishchanin_terrain_lab) and `battle.status` (the battle_profile suite of ognishchanin_game). A command whose effect must follow its delivered reply overrides `RequiresConfirmedReply` and does that work in `CompleteAfterReply(SceneTree)`.

Give mutations an `operation_id` UUID. Upon a dropped connection, query `operation.status` with the same UUID before retrying. `--connect-timeout` governs opening the pipe. A receipt can acknowledge scheduling before the work completes. Verify completion in the final result or test artifacts. `--pid PID raw -` accepts JSON from stdin. The separate positional form is `PID -`.

<a id="raycast-vision"></a>

## Raycast vision (Рейкастовое зрение)

Start with `vision.raycast` for questions about what an object is, which recipe or material it uses, or whether the
vegetation shader bends it in the wind. Analyse a frame only when the text cannot answer the question.
Use a frame and the reviewer's judgment for rendered colour, appearance and composition.

```powershell
'{"command":"vision.raycast","depth":12,"radius":0.4,"scan":100,"max":10}' | py -3 -B DebugClient/dev_control.py --pid $pidGame raw -
```

### Core vision in every game

In 3D the default is a 10 m centre ray. Set `depth` from 0.01 to 100 m and `radius` from 0 to 8 m. A positive
radius sweeps a sphere of constant thickness. `scan` defaults to 100 and accepts 1–256 examined candidates, including placements that fail the bounds test.
`max` defaults to 10 and accepts 1–64 returned hits. The world ray follows the centre pixel. The body that owns
a third-person camera and its subtree are skipped. World hits are ordered by distance. A terrain contact can
appear in `hits` as `source:"terrain"` and is also described in `terrain`. At the same distance,
geometry and leaves are ranked ahead of position-only group nodes. Each hit has a scene path, type and point.

The core tests every kind of visible Godot node in its bounded discovery pass. In 3D it uses VisualInstance3D
bounds when available and the node's position otherwise (`source:"node_position"`). Simple collision shapes
supply `collision_bounds`. Batch and cell bounds select candidates. Each instance must intersect the cast at
its own oriented mesh bounds in front of the camera. A cast starting inside those bounds uses the forward
surface. A sphere keeps the nearest centre-ray hit first and sorts the remaining rows by swept distance.
A producer can publish CPU transforms using `RaycastVisionBatch.Publish`. The unindexed sampler tests up to
64 entries in that snapshot. With no CPU transforms, a batch contributes to the estimate using authored bounds.
The query avoids reading back the render buffer and running a native physics sweep.
In 2D the core uses painted Control sizes, known canvas bounds, or the point at the transform origin
(`source:"canvas_position"`). A TileMapLayer, procedural drawing, or custom Node2D with unpublished bounds
can still be found at that point.

`shown` and `visited` distinguish output from examined candidates. `stopped_by` reports `distance`, `scan_limit`,
`result_limit`, `batch_limit`, `work_limit`, or `time_limit`. `truncated` flags a partial result.
`elapsed_ms` is measured in the game and excludes the named-pipe round trip. `estimated_ahead` counts discovered nodes and uses instance counts for intersecting groups without
examining their members. Group bounds can include placements outside the cast. Use the hint to ask the reviewer
to move closer or reduce radius or depth when the results are crowded.

The world and UI share a 24 ms search deadline; warm queries take a few milliseconds. The first query of a process also compiles the vision path: if that uses up the deadline, the query runs once more and reports the first pass as `warm_up_ms`. On expiry the query returns completed results from that pass.
The linked token also requests cancellation at 200 ms. Each pass has up to 2048 coarse checks, 2048 queue
steps, and 1024 pending jobs. `work_visited` includes scene nodes, cells and index branches, including discarded
ones. Candidates and rejected instance leaves count toward `visited`. The indexed providers can
avoid visiting most scene nodes and read only their relevant cells. The command produces text from geometry.
Shaded pixels, deformation, alpha cutouts and exact occlusion require a frame. Hidden nodes are ignored.
Use `describe` to discover the commands in the live process.

### Optional mod refinements

The core implementation lives in `Core/Mods/Vision` and is callable independently of DebugHost.
A mod can implement `Cthangover.Core.Mods.Vision.IRaycastVisionProvider` on a visible owner node.
The core discovers it during either traversal. In `CollectRaycastVision`, a null screen area means the 3D
world pass. Queue richer candidates using conservative distance bounds via `Enqueue`, charge candidates
with `TryVisit` before examining a placement, even if it is rejected. Charge index and node visits with
`TryDiscover`, and report group counts via `EstimateInstances`. The probe aborts the pass at its deadline.
Provider callbacks run synchronously. Keep work between checkpoints bounded and publish CPU data ahead of
queries, since cancellation cannot interrupt arbitrary managed code or a blocking native call.
Call `ClaimSubtree(this)` during collection when the mod can replace that pass for the entire owned subtree.
Leaving the subtree unclaimed preserves the generic path. Terrain uses its resident spatial cells to add
recipe, model, materials, tint and wind flags. Its centre ray annotation includes the dominant layer and biome,
through a bounded CPU heightfield lookup. The tile renderer reads its indexed chunks.

Each result's `label` is the exact name shown at its contact in the game. Indexed placements get a short model
name and an instance identifier. The overlay moves projected labels within the viewport and spaces overlapping
labels apart. `overlay` reports reserved viewport rectangles for visible labels and the Esc prompt. A new
request replaces the current labels. Esc dismisses the overlay and
consumes that press. Use `vision.clear` to dismiss it from DebugHost or `labels:false` when you only need JSON.

The command selects 3D when the viewport has an active Camera3D and selects 2D otherwise. Pass
`"dimension":"2d"` to inspect the screen and canvas without the world ray in a mixed scene. In 2D the
query starts at the viewport centre or `"at":"cursor"`. Choose `"area":"point"` (default), `"circle"` with
`screen_radius`, `"rect"` with `size:[width,height]`, or `"screen"` for the whole viewport. Dimensions accept
1–4096 logical pixels and hit distances use the same units. The same candidate and result limits apply.

```powershell
'{"command":"vision.raycast","dimension":"2d","at":"cursor","area":"rect","size":[180,100]}' | py -3 -B DebugClient/dev_control.py --pid $pidGame raw -
'{"command":"vision.raycast","area":"screen","max":20,"labels":false}' | py -3 -B DebugClient/dev_control.py --pid $pidGame raw -
'{"command":"vision.clear"}' | py -3 -B DebugClient/dev_control.py --pid $pidGame raw -
```

In 3D the area also selects screen UI in the separate `ui` list. Set `ui_max` from 1 to 20 (default 5), or
use `"ui":false` for the world alone. UI has its own budget of up to 32 examined candidates and distances in
logical pixels. A painted control reports its path, type, text when available, screen rectangle and disabled state.
Empty layout controls are skipped. A custom Control can publish its own draw bounds through a provider.
The active modal panel or exclusive embedded window replaces the background controls in the screen query.
Invisible nodes, including children hidden by a parent, are skipped.
For world UI, a Label3D or Sprite3D can appear directly. A centre-ray hit on an XY plane or sprite with a
ViewportTexture can resolve the interior Control when the texture's viewport is available and the surface
does not billboard. Other surfaces remain ordinary 3D hits. Bounds cannot determine final pixel occlusion or
read text baked into a texture.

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

### Capture a tool window

`py -3 -B DebugClient/tool_review.py --pid <pid> --tool <tool id> --sheet-dir <directory>` opens a tool in a running game the way `tool.open` does. It then runs the repeatable `--step` items in order: `wait:<frames>`, `sleep:<milliseconds>` (1–20000 ms of real time), `press:<node>` (emits `pressed` on a button), `set:<node>=<value>` (SpinBox, LineEdit, CheckBox, or OptionButton by item text or index; each emits the signal a user edit emits), `click:<node>@<x>,<y>[,right][,shift]`, `drag:<node>@<x1>,<y1>><x2>,<y2>`, `key:<Name>` (a Godot key name such as `Delete` or `Ctrl+S`), `entity:<key>[@<mod>]` and `shot:<name>`. `entity` works only when the tool opens an `EntityEditorWindow`. It selects the record with that key, own or foreign, through the window’s public `Select`, as a click in its list does. With `@<mod>` that mod is opened first. The step fails when the window is not an entity editor, the mod cannot be opened (it is not writable, or the open draft has unsaved changes), or the key is not in the open document. A node is a name searched below the window, or a path under it when it contains `/`. Click and drag push real mouse events into the tool window; their positions are 0..1 fractions of the node's rectangle. After every interaction the driver waits, for up to 3 s, until the window's one-shot timers have fired. Editors debounce their rebuilds on such timers, and a frame count alone is shorter than the debounce at high frame rates. `--window-size <W>x<H>` resizes the tool window before the first step. `--reuse` continues the window of that tool an earlier run left open instead of opening a new one (it opens one when there is none) and keeps it open unless `--close` is given. Use it to watch a long load across several 30 s calls. The driver captures the tool window's own viewport through `ViewportCapture` and writes `<tool>-<shot>.jpg` files. Without a `shot` step it takes one `window` picture at the end. It waits until the tool is registered, `--frames` sets the frames to wait after opening, and `--keep-open` leaves the window open. All steps run in one debug-script call with a 30 s budget, so split long sequences into separate runs. The `benchmark_live_run.py` wrapper can start a disposable game for it.

For example, the Ognishchanin battle profiling fixture exposes `battle.status` and `battle.profile` from `ognishchanin_game__battle_profile`. The matrix can schedule multiple variants in one Godot process. Compare `process_id` and `scene_host_id` in the reports to verify process reuse and the expected scene reset. `result.scheduled` only counts scheduled cases. The first collision experiment included opening-strike failures, so its measurements did not establish a performance comparison.

<a id="debug-panel"></a>

## Give the owner a switch

`ui_base` draws an on-screen debug panel whose controls run DebugHost requests when the owner uses them, so a comparison needs no typed JSON. An agent describes only meaning: `id`, a free-text `label` (the owner reads Russian), `kind`, the bound request and, for valued controls, the initial `value`, `choices` or `min`/`max`/`step`. The panel lays itself out at the top right edge, groups controls under their `section`, scrolls when long and hides while empty. The `−` button in its header collapses it to a small tab, and `+` expands it again. Only the panel takes clicks and no control takes keyboard focus. It lives under `ModRoot`, so it survives scene switches, but a reload of `ui_base` drops it: add the controls again.

| Kind | Sends |
|---|---|
| `button` | `request` as written |
| `check` | `request` with `true`/`false` in `value_field`, or the explicit `on` / `off` requests |
| `option` | each choice's own `request`, or `request` with the choice's `value` (its `id` by default) in `value_field` |
| `slider` | `request` with the number, snapped to `step` and clamped to `min`..`max`, in `value_field` on release |
| `section` | nothing; a header for the controls whose `section` equals its label |

A request template is `{"provider": "<mod, omitted for kernel commands>", "command": "<name>", "fields": {...}}`. The panel adds `command`, `provider` and a fresh `operation_id` to every use. It sends through the same queue as an external request (`DebugHost.ExecuteAsync`), with the same validation and consent rules. A control in flight is disabled until its reply arrives. Afterwards the control shows `✓` briefly or `✗ <code>: <message>` until the next use. A value is kept only after a successful call, so a refused switch springs back.

A value control may also carry `read` (a request template that reports the live state) and `read_field` (a dotted path into that reply's `result`, for example `far_end` or `frame.mean_ms`). The panel sends every `read` after `debug_panel.add` or `debug_panel.apply`, after any successful use of a control (a preset may move other values) and when the owner presses ⟳ in the header. Read passes never overlap: a request during a pass runs one more pass after it, and each read gives up after 5 s. A `read` must be a cheap getter: it runs on every pass, on the one game-thread command queue, so a debug script or a command that rebuilds content does not belong there. A check takes `true` or a non-zero number as on, a slider snaps the number to its step, and an option matches a choice `id` or `value`. Without `read` a control shows the last value set through the panel, which goes stale when something else changes it.

| Command (provider `ui_base`) | Effect |
|---|---|
| `debug_panel.apply` | Batch edit in one call: `clear`, `remove` (ids), `remove_sections`, `remove_prefixes` (id prefixes), then `items` (controls in display order, each as `debug_panel.add` takes it). Steps run in that order, so a tool replaces its own sections without touching other tools' controls. Reports every entry as `added`, `replaced`, `removed`, `not_found` or `refused`; a missing id or an invalid item does not fail the rest. Starts one read pass |
| `debug_panel.add` | Adds the control, or replaces the control with the same `id` in place. A replacement without `value` keeps the owner's current value |
| `debug_panel.remove` | Removes one control by `id`, or every control of one `section` with its header |
| `debug_panel.clear` | Removes every control; a reply still in flight no longer reaches any control |
| `debug_panel.list` | Returns the controls with their current `value`, `busy`, `calls`, `last_ok`, `last_code` and `last_message` |

**Build a panel with one `debug_panel.apply` call, never one call per control.** Each call is a transport round trip (and, through the Windows bridge, one host action); a 90-control panel built control by control took over two minutes.

Refusals: `panel_control_invalid` (a description contradicts its kind, for example a slider without `min` < `max`, or a template field naming a transport field) and `panel_control_unknown` (no such `id` or `section`).

```json
{"provider":"ui_base","command":"debug_panel.add","id":"far_band","label":"Дальняя полоса травы","kind":"check","section":"Обзор травы","value":true,
 "on":{"provider":"terrain_base","command":"terrain.grass.layers","fields":{"reset":true}},
 "off":{"provider":"terrain_base","command":"terrain.grass.layers","fields":{"far_end":0}}}
{"provider":"ui_base","command":"debug_panel.add","id":"far_end","label":"Конец дальней полосы, м","kind":"slider","section":"Обзор травы",
 "request":{"provider":"terrain_base","command":"terrain.grass.layers"},"value_field":"far_end","min":0,"max":200,"step":5,
 "read":{"provider":"terrain_base","command":"terrain.grass.layers"},"read_field":"far_end"}
{"provider":"ui_base","command":"debug_panel.remove","section":"Обзор травы"}
{"provider":"ui_base","command":"debug_panel.clear"}
{"provider":"ui_base","command":"debug_panel.apply","remove_sections":["Обзор травы"],"items":[
 {"id":"grass_review","label":"Обзор травы","kind":"section"},
 {"id":"far_end","label":"Конец дальней полосы, м","kind":"slider","section":"Обзор травы","request":{"provider":"terrain_base","command":"terrain.grass.layers"},
  "value_field":"far_end","min":0,"max":200,"step":5,"read":{"provider":"terrain_base","command":"terrain.grass.layers"},"read_field":"far_end"}]}
```

Read what the owner chose with `debug_panel.list`. When a request file passes through a Windows shell, write non-ASCII labels as `\u` escapes: a file read without a byte order mark loses its Cyrillic.

<a id="repeated-location-preparation-after-editing-textures"></a>

## Refresh resources and replace a tool

After texture files change, the watcher offers a reload button for up to two minutes. Use the button or press `Ctrl+Shift+R` to apply the changes. Compare `MODS_RELOAD`, the scene instance and the frame counters. A ready DebugHost and quiet error feed can coexist with a scene that is still preparing. `terrain.species.refresh` with a `world` and `species` ID reads the persisted terrain resources and replaces just that species. Verify `updated_sessions` and unchanged scene and terrain IDs. GPU presentation and visible windows can be checked separately from Godot counters.

For terrain and vegetation experiments, use the commands from the owning mods in a playable location. Each request reloads saved mod files. Use `assets.refresh` first when a plant recipe or atlas changes, then republish the attached scatter profile. The commands report elapsed milliseconds and replacement counts.

To survey ground before placing buildings, run `DebugClient/rain_review.py --pid <PID> --probe-grid x0,z0,x1,z1,step --probe-out <file>` in a ready location. The rectangle is in terrain-local metres. The script makes several `script.run` calls (grid bands of at most 4,000 points and 30 m scatter tiles), so each call fits the 30 s budget. It writes one JSON file and prints only the path and counts. The file holds row-major grids of height, the authored trail mask, footprint wear, the drawn tread and water. It also lists the blockers: the placements of every scatter profile that is not ground cover, trees and bushes included. They come from the runtime's own placement code, so cells far from the camera that are not realised yet are covered too. Each blocker has a model radius, height and trunk radius. The file also lists the location objects inside the rectangle, footprints, water bodies and the terrain-to-content transform. The existing `--probe x,z;x,z` still prints single points.

| Command | Parameters and result |
|---|---|
| `terrain.cover.sample` | Read-only placement measurement. Supply `world`, terrain-local `x` and `z`, and optional square `size` (1–100 m, default 100). Returns counts and scale percentiles per model and scatter profile, plus elapsed time. Optional `composition` evaluates another authored biome composition against the live raster and must carry the active biome map `Id`. No native cells are published. |
| `terrain.cover.refresh` | Requires `world` and accepts an optional attached `species` ID. Rereads biome compositions and the land, water and exclusion images, including authored beach pixels in the blue channel. Reports `updated_sessions`, `refreshed_profiles` and `replaced_cells`. With the same model palette and scatter properties, resident cells whose placements match keep their native buffers. A changed palette or scatter contract uses the species replacement path. |
| `terrain.material.refresh` | Requires `world`. Rereads material parameters and textures, then rebinds `rebound_patches` on ready sessions that own their material. Collision, mesh and scene identities are retained. Streamed sessions with a shared external material require their material owner to rebind it. |
| `terrain.species.refresh` | Requires `world` and `species`, where `species` is the attached scatter profile. Without `model`, it stages the profile and its plant dependencies before replacement. Optional `model` selects an already loaded single-part mesh-only cover variant. Its cells keep their placement buffers, and only its groups are rebound. Pass the group’s material donor to update a shared atlas across its variants. This path requires the mesh layout and far-band shape to stay compatible. Reports `updated_sessions`, `refreshed_profiles`, `replaced_cells` and `rebound_groups`. |
| `water.presentation.refresh` | Requires `location`. Rebuilds the authored water bodies and material parameters in the current scene. Reports `replaced_bodies` and `water_time`. Locations with bound floating supports or dry volumes use `mod.reload` with a checkpoint. |
| `aquatic.placement.refresh` | Requires `location` and a settled aquatic field. Rereads habitat definitions and stages the changed patches before replacing them. Reports `replaced_patches`, `resident_patches` and `resident_instances`. |
| `graphics3d.presets.refresh` | Accepts optional `preset`. Rereads the preset catalogue and applies the current requests or the selected temporary preset without persisting it. The selected grass tier reads its fade and shadow ranges from `terrain_base/definitions/grass_bands.json`. Reports `preset` and `effective_terrain_values`. |

```jsonl
{"provider":"terrain_base","command":"terrain.cover.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.cover.sample","world":"ognishchanin/wilderness","x":40,"z":110,"size":100}
{"provider":"terrain_base","command":"terrain.material.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"command":"assets.refresh","mod":"temperate_plants_pack","path":"models3d/temperate_plants/cornflower.plant","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.species.refresh","world":"ognishchanin/wilderness","species":"ognishchanin/wilderness/biome_flowers","model":"temperate_plants/cornflower","operation_id":"<UUID>"}
{"provider":"water3d_base","command":"water.presentation.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"vegetation3d_base__water","command":"aquatic.placement.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"graphics3d_base","command":"graphics3d.presets.refresh","preset":"graphics3d/high","operation_id":"<UUID>"}
```

For entry experiments, keep the same PID and use `scene.switch` to leave the location and return. A scene-switch reply can precede gameplay readiness. Wait for the new host to become playable, verify frame advancement, then compare the loading spans for the two host instances. A code edit that releases assemblies owning scene nodes needs `mod.reload` with `checkpoint=true`. The process stays alive while the checkpoint reconstructs the scene. The reply reports `applied`, `elapsed_ms`, the affected mod sets and any leaked contexts. Check playability again before sampling the next variant.

For a shore or meadow review, use [the named terrain view recipe](terrain-review.md). It settles the live camera window and returns frame statistics and a `ViewportCapture` path in one `script.run` request.

[Measure the wilderness route and stage budgets](wilderness-route.md). The route command uses the existing PID for re-entry, all four quality presets, pinned captures and frame statistics.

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

## Inspect journal and test results

Use the [in-process journal](debug-host-log.md) for a summary or selected records. Read batches of report data over a [reusable local pipe](debug-host-tests.md#read-over-a-reusable-local-connection). [Test runs](debug-host-tests.md) provide progress, outcome pages and a separate [typed evidence channel](debug-host-test-data.md) for metrics and attachments.

For a failed scene transition, script reference or cache lookup, use the [structured startup diagnostics](debug-host-log.md#diagnose-a-failed-scene-or-script). Filter by `code`, `mod` and the missing identifier.

## Close the application

`app.quit` requests the same application shutdown as closing the game window. Send a new `operation_id` UUID. The local development pipe and the `debug_client` MCP `run` tool send the reply before starting shutdown. A successful acknowledgement has `result.accepted=true` and `result.code="shutdown_accepted"`. The endpoint then goes away and the process normally exits with code 0. Check the process separately for completion, cleanup failures or a timeout. The command never terminates the process forcibly.

```json
{"command":"app.quit","operation_id":"96753f52-b676-41a3-aea3-91463a52713f"}
```

If a registered document is dirty or a live gameplay scene holds volatile state, the reply has `ok=false`, `result.code="unsaved_state"` and the descriptions in `result.unsaved`. The process and its documents stay open. The plant workshop registers the recipe, seed and draft photos. Gameplay uses the same loss descriptions as a reload without a checkpoint. Other editors must register their own state before the command can report it.

An explicit `destroy_unsaved_data_and_accept_loss=true` in this request authorizes closing and lists the discarded state in `result.lost`. Use the flag only with explicit human consent for this request. Close a process you did not start only at the owner's direct request. The flag is never inferred from environment variables, launch arguments or settings.

The command declares `RequiresConfirmedReply`, so the dispatcher requires a transport that confirms its write (`reply_confirmation_required` otherwise). A timeout or disconnect before a confirmed reply leaves the process open. If the command is still needed after such a failure, first verify the process is still running, then use a new operation ID. The acknowledgement describes acceptance, not finished exit. `--no-development-control` disables the command.

For shutdown diagnostics, the `BOOT` category at debug level records each preparation handler and the boundaries before finalizer draining and the scene-tree exit request. Enable a temporary diagnostic log if these lines are needed after the endpoint closes. Confirm the owned PID has exited separately, even after the last stage is logged.

## Reload a scene and discard unsaved data

Use only with explicit human consent for this request. An agent must never set the flag on its own. `mod.reload` accepts the optional JSON boolean `destroy_unsaved_data_and_accept_loss` only from the current request. Omit it or use `false` for the usual refusal when the scene owns nodes from the affected assembly. `true` is accepted only when the reload replaces a live gameplay scene, and cannot be combined with `checkpoint=true` or used for `mod.attach`.

Once the new assemblies are installed, the game resets its unsaved runtime and scene-local state and enters the same logical scene again (the game entry if that scene was removed). Existing save files are retained. The response adds `lost`, a list of the discarded state categories and owners. The MCP `run` result includes `human_consent_warning` for the destructive request. As with other transitions, wait for gameplay readiness separately.

```json
{"command":"mod.reload","mod":"terrain_base","destroy_unsaved_data_and_accept_loss":true,"operation_id":"<UUID>"}
```

## Transfer compatible scene state in memory

Pass `transfer_live_state: true` to `mod.reload` while it replaces a gameplay scene. This mode is exclusive with `checkpoint=true` and the destructive flag. Every unloaded mod must declare `[assembly: AssemblyMetadata("Cthangover.LiveSceneTransfer", "1")]` once, with the same version in its staged replacement. The engine reads the staged DLL metadata without activating it. Missing, duplicate or incompatible versions refuse the command before the scene is dismissed.

The core owns a temporary JSON package up to 128 MiB and writes no save file. Mod owners collect and restore data through `IModSaveable`. They may add scene-only values when `ModLiveSceneTransfer.IsTransferring` is true. The same logical scene is rebuilt, so native node IDs change on success. A kept runtime camera or terrain requires opt-in owners to capture their transient data. The reply returns `transferred_state_owners` and the usual operation fields. Wait for playable separately.

```json
{"command":"mod.reload","mod":"my_state_provider","transfer_live_state":true,"operation_id":"<UUID>"}
```

In Ognishchanin Wilderness, target `ognishchanin_game` while the gameplay orbit camera is active. The game keeps the orbit angles, zoom and lens, verifies the terrain's source signature, and prepares terrain coverage for the transferred view under the loading cover. Exit free flight or photo mode before requesting the transfer. Wait for Wilderness to become playable before comparing the view. This example replaces the game's assembly and supports a code-only iteration with unchanged terrain inputs.

```json
{"command":"mod.reload","mod":"ognishchanin_game","transfer_live_state":true,"operation_id":"<UUID>"}
```
