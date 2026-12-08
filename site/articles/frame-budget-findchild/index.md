---
title: A 24,000-node search inside the physics step
summary: A 3D location ran at 58 ms per frame on an RTX 4070 Ti. The cause was one recursive name lookup called from the player's fixed step, and the fixed timestep multiplied its cost. How we found it through DebugHost probes, and the small cache that fixed it.
date: 2026-12-04
topic: 3d/performance
tags: profiling, physics, debughost, godot
mods: ui_base, actor3d_base
---

> Draft article. It exists to exercise the article format: text, a chart, a diagram, a screenshot, an animation,
> code and verified references. All numbers are real measurements taken on 4 December 2026.

## The symptom

The valley of the `ognishchanin` game is a streamed 3D location: 24,419 nodes, 6,149 draw calls and 8.1 million
primitives at the entry point. On an RTX 4070 Ti with an i7-11700F it held a 58 ms frame in a 1440×900 window,
with the player standing still and no battle running.

![The valley at eye level](valley.jpg "The measured location, eye-level capture of 5 December 2026. Window 1440 px wide, medium quality tier.")

A frame that long on that hardware suggests an overloaded GPU. It was not one.

## Measuring in the running game

Every number below comes from the same harness. A host script starts the game with a warm isolated profile, waits
for the location to finish loading, and then runs C# probes inside the live process through
[DebugHost](/docs/core/debug-host.md) `script.run`. A probe is an ordinary class compiled at run time:

```csharp
public sealed class ActorStageProbe : IDebugRuntimeScript
{
    public async Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token)
    {
        var tree = context.Tree;
        var body = Actor3dSession.Current.SnapshotActors().Single(actor => actor.Definition.Player);
        var stages = new Dictionary<string, (double Sum, double Max, int Count)>();
        Action<string, double> onStage = (name, ms) =>
        {
            stages.TryGetValue(name, out var value);
            stages[name] = (value.Sum + ms, Math.Max(value.Max, ms), value.Count + 1);
        };
        body.FixedStageMeasured += onStage;
        try
        {
            for (var index = 0; index < 90; index++)
                await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }
        finally
        {
            body.FixedStageMeasured -= onStage;
        }
        // ... format the per-stage sums into the JSON reply
    }
}
```

`FixedStageMeasured` is an opt-in event of `Actor3dBody` (`actor3d_base`). With no subscriber the body reads no
timestamps, so the instrumentation costs nothing in normal play.

![A DebugHost session driving the running game](/img/demos/host-debug.gif "The same transport in use: commands are sent to the running game window and their results read back, without restarting it.")

## Narrowing it down

Each step is one probe run against the same scene.

| Step | Experiment | Result |
| --- | --- | --- |
| 1 | Hide all vegetation: 228 draw calls instead of 6,112 | frame stays at 42 ms |
| 2 | Halve the render scale | frame does not change |
| 3 | Split the frame | render 5.0 ms CPU and 16.5 ms GPU; **3.27 physics steps per frame** |
| 4 | Disable `_physics_process` on the player's `Actor3dBody` | frame drops to 25 ms |
| 5 | Time the stages of the body step | step 7.36 ms, of which `prepare` 5.77 ms |
| 6 | Read `prepare` | it calls `ShellSession.Refresh()`, which calls `FindChild("DialogBox", true, false)` |

Steps 1 and 2 rule the GPU out. Step 3 points at the fixed step: at 60 physics ticks per second a 54.5 ms frame
has to run 3.27 ticks, and that is exactly what the probe counted. Steps 4 to 6 find the tick's cost.

```mermaid
flowchart TD
    F[Rendered frame, 54.5 ms] -->|3.27 ticks at 60 Hz| P[_physics_process of Actor3dBody, 7.36 ms]
    P --> PR[prepare, 5.77 ms]
    P --> AN[presentation, 1.45 ms]
    P --> OT[slide, support, facing, intent: 0.12 ms]
    PR --> R[ShellSession.Refresh]
    R --> M[ExternalModalVisible]
    M --> FC["FindChild('DialogBox', recursive)"]
    FC --> T[(24,419 nodes visited)]
```

The shell asks "is a dialog running?" to decide whether input is allowed. In a 2D scene of a few hundred nodes the
recursive search was invisible. The 3D location grew the tree to 24 thousand nodes, and the same line became
5.77 ms. The engine documentation says as much about this method: "This method can be very slow. Consider storing
a reference to the found node in a variable." [@godot-node]

## Why 6 ms became 20

The lookup ran in the fixed step, and a fixed step is not paid once per frame. Fiedler's description of the
fixed-timestep loop names the hazard: "being behind causes your update to simulate more steps to catch up, which
causes you to fall further behind" [@fiedler-timestep]. A slow tick lengthens the frame, a longer frame needs more
ticks, and each of them is slow.

Godot caps this loop at 8 steps per rendered frame by default, because otherwise it "snowballs into a situation
where framerate keeps dropping until it reaches a very low framerate (typically 1-2 FPS) and is called the physics
spiral of death" [@godot-project-settings]. We were below the cap, so the game did not slow down in game time. It
settled at a stable but expensive point: 3.27 ticks of 7.36 ms each, about 24 ms of every frame spent in one
body's step, 20 ms of that in the lookup.

This model explains the direction of the effect, not the whole gap. Measured GPU time also fell from 16.5 ms to
5.1 ms after the fix, and we have not explained that part.

## The fix

The node is now resolved once and kept while it stays below the root. A missing node is searched again at most
every 500 ms; a freed or reparented node is searched again at once. From `ui_base`, `ShellNodeCache`:

```csharp
public Node Find(Node root)
{
    if (GodotObject.IsInstanceValid(node) && root.IsAncestorOf(node)) return node;
    var lost = node != null;
    node = null;
    var now = clock();
    if (!lost && missed && now - missedAt < RetryMsec) return null;
    Searches++;
    node = root.FindChild(name, true, false);
    missed = node == null;
    missedAt = now;
    return node;
}
```

The negative result needs the retry interval: before the first dialog opens there is no `DialogBox` at all, and
that is the common case in the open world. Without it the cache would search on every call and change nothing.
`Searches` is exposed so a test can assert the cost, and the clock is injected so the test does not wait.

## Result

Same scene, same machine, 240 frames per run. Bars are the build before the fix (run `warm-c`), the line is the
build after it (run `warm-l`).

```mermaid
xychart-beta
    title "Frame time at the entry point, ms"
    x-axis ["mean", "p50", "p95", "p99", "max"]
    y-axis "ms" 0 --> 130
    bar [58.3, 55.7, 83.9, 104.6, 120.3]
    line [13.5, 11.8, 23.9, 28.5, 35.6]
```

| Metric | Before | After |
| --- | ---: | ---: |
| Frame, mean | 58.3 ms | 13.5 ms |
| Frame, p95 | 83.9 ms | 23.9 ms |
| Frame, p99 | 104.6 ms | 28.5 ms |
| Physics steps per frame | 3.27 | 0.81 |
| Body step, mean | 7.36 ms | 1.68 ms |
| `prepare` stage, mean | 5.77 ms | 0.06 ms |
| GPU time | 16.5 ms | 5.1 ms |

The scene itself did not change between the runs: the same 6,149 draw calls, 8.1 million primitives and 24,419
nodes. Of the remaining 1.68 ms body step, 1.5 ms is animation.

## What we took from it

- Measure before blaming the renderer. Two cheap ablations (hide the vegetation, halve the render scale) removed
  the GPU from the suspects in two runs.
- Count physics steps per frame. A value above 1 means every millisecond in a fixed step is paid several times.
- A recursive tree search is a per-scene cost. Code that was fine in a small 2D scene inherits the size of
  whatever scene it is later mounted in.
- Godot's `TIME_PROCESS` monitor reported values larger than the frame in these probes; we did not use it for
  any conclusion.
