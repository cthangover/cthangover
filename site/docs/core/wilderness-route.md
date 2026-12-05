# Measure the wilderness route

Run against a playable `ognishchanin/wilderness` PID started with `--allow-debug-scripts`. For re-entry metrics, start the work-block process with `CTHANGOVER_LOAD_PROFILE=1` and `CTHANGOVER_ENTRY_FRAMES=1`.

```powershell
py -3 -B DebugClient/wilderness_route.py --pid $gamePid --output C:\captures\wilderness --log C:\captures\godot.log --reenter
```

The command keeps the process alive. With `--reenter`, it switches scenes and waits for the entry and background scatter spans. To measure all four presets with their own in-process entry, pass `--tiers low,medium,high,ultra --reenter-per-tier --log <log>`. The matrix records each preset's effective values, adapter, resolution, viewport CPU/GPU, process memory, VRAM and entry spans. It restores the previous graphics settings when finished.

Every camera sample holds the game clock at 12:00 and forces the clear-weather preset for the location. The capture scope restores the preceding clock and releases its weather override. The route restores the gameplay camera after each pass and uses `ViewportCapture`. `--views` accepts comma-separated station names and semicolons between separate script invocations. The extended names include `meadow-along`, `meadow-across`, `meadow-top`, `meadow-scale`, `meadow-verge`, `river-east`, `river-west`, `river-top`, `slope-roots`, `lake-top`, `marsh-top`, `conifer-floor` and `deciduous-floor`. The default route remains `arrival,forest-edge,lake,marsh`.

The `settled` field says whether the ground-cover queues cleared before sampling. The wait is capped at three seconds per station. The saved JSON includes p50, p95 and p99 wall and viewport times, physics monitor values, managed bytes allocated per frame and pipeline/GC indicators for slow frames. The simulation monitors report engine-wide sampling windows. `--baseline <json>` compares matching p95 values from a previous pass. Set `--repeat-tolerance-percent` if your test has an agreed tolerance.

| Stage | Threshold | Evidence in this command |
| --- | --- | --- |
| Cold process to menu | Owner threshold pending | Requires a separate isolated process measurement |
| High entry to control | 20 s regression guard on clean warm runs | The live re-entry span is the iteration proxy |
| Background delivery | Owner threshold pending | The terrain publication span, including frame budget refusals |
| Simulation | Measure physics and managed allocation | Route captures the Godot physics monitor and tick count |
| Complete frame | 33.33 ms p95 on High | Wall and viewport p50, p95 and p99 |
| Memory | Owner threshold pending | Sampled process RAM and Godot VRAM through the route |
| Hitches | 50 ms maximum in the first 20 s and on the meadow walk | Entry counters and per-frame route observations above 33.33 ms |

Use the [named terrain view recipe](terrain-review.md) for the separate 42 m meadow walk. Compare repeats on the same renderer, resolution, preset and weather. The route does not launch a cold process or start the battle fixture. Those measurements belong in their own rows when comparing the full card.

## Check checkpoint reloads

```powershell
py -3 -B DebugClient/wilderness_reload.py --pid $gamePid --log C:\captures\godot.log --output C:\captures\reloads.json --rebuild
```

The check runs three checkpoint reloads each for `vegetation3d_base`, `terrain_base` and `water3d_base`. It waits for the reconstructed wilderness to become playable in the same process, checks frame advancement, and reads only the new renderer log. Each iteration records the operation ID, reply, follow-up state, elapsed time and renderer errors. Use `--mods` to select specific mods or `--repeat` to change the number of cycles.

`--rebuild` temporarily adds a comment to one C# source in each selected mod and restores the original contents after each request. It exercises real assembly replacement. Run it in a writable development workspace with no concurrent edits to those source files. Without `--rebuild`, unchanged assemblies may be retained and the check exercises checkpoint re-entry.

[DebugHost](debug-host.md)
