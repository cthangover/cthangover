# Review a named terrain view

Use this recipe in a playable Ognishchanin wilderness session started with `--allow-debug-scripts`. It creates a temporary review camera, waits for 24 consecutive frames with settled scatter, samples 90 frames, and saves through `ViewportCapture`. It restores the gameplay camera even if the request times out. The reply returns the capture path, PID, frame count, mean, p95 and peak. `meadow-walk` also records a 42 m route with the peak position, frames over 50 ms whether scatter or a terrain view swap coincided with the peak, and the managed GC pause in that interval.

Views are `river-east-eye`, `river-west-eye`, `river-top`, `lake-top`, `lake-shore-eye`, `lake-beach-eye`, `meadow-eye` and `meadow-walk`. Keep the camera, preset and weather comparable across variants. The output directory must already exist and be accessible to the game. Allow up to 30 seconds per view.

Save the C# below as `TerrainReview.cs` outside the game repository. Run from the repository root in PowerShell, replacing the PID and output directory for your session.

```powershell
$gamePid = 20272
$view = 'river-east-eye'
$output = 'C:\captures\shore'
$source = (Get-Content .\TerrainReview.cs -Raw).Replace('__VIEW__', $view).Replace('__OUTPUT__', $output)
@{command='script.run'; mods=@('terrain_base','ui_base'); source=$source; timeout_ms=30000;
  operation_id=[guid]::NewGuid().ToString()} | ConvertTo-Json -Compress |
    py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
```

```csharp
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.Host;
using Cthangover.Mods.Interface.View;
using Cthangover.Mods.Terrain;
using Godot;

public sealed class TerrainReview : IDebugRuntimeScript
{
    private const string ViewName = "__VIEW__";
    private const string Output = @"__OUTPUT__";

    public async Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token)
    {
        var tree = context.Tree;
        var terrain = TerrainLifetime.LiveSessions.Single(t => t.Ready && t.Data.World.ID == "ognishchanin/wilderness");
        var original = tree.Root.GetCamera3D() ?? throw new InvalidOperationException("A playable camera is required");
        (Vector2 eye, float height, Vector2 target, float aim) = ViewName switch
        {
            "river-east-eye" => (new Vector2(237, -259), 1.65f, new Vector2(207, -267), 2f),
            "river-west-eye" => (new Vector2(209, -270), 1.65f, new Vector2(240, -262), 2f),
            "river-top" => (new Vector2(229, -268), 84f, new Vector2(229, -268), 0f),
            "lake-top" => (new Vector2(38, -118), 72f, new Vector2(38, -118), 0f),
            "lake-shore-eye" => (new Vector2(47, -135), 1.65f, new Vector2(30, -117), .3f),
            "lake-beach-eye" => (new Vector2(30, -136), 1.65f, new Vector2(29, -128), .2f),
            "meadow-eye" or "meadow-walk" => (new Vector2(40, 110), 1.65f, new Vector2(49, 90), 1.4f),
            _ => throw new ArgumentException("Unknown view " + ViewName)
        };
        var camera = new Camera3D { Near = .04f, Far = original.Far, Fov = original.Fov };
        terrain.AddChild(camera);
        camera.MakeCurrent();
        try
        {
            Place(camera, terrain, eye, height, target, aim);
            var steady = 0;
            while (steady < 24)
            {
                await Frame(tree, token);
                steady = terrain.Scatter.Any(profile => profile.Updating) ? 0 : steady + 1;
            }
            var frames = new double[90];
            var watch = Stopwatch.StartNew();
            var samples = Stopwatch.GetTimestamp();
            for (var index = 0; index < frames.Length; index++)
            {
                await Frame(tree, token);
                frames[index] = Stopwatch.GetElapsedTime(samples).TotalMilliseconds;
                samples = Stopwatch.GetTimestamp();
            }
            await tree.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            token.ThrowIfCancellationRequested();
            var path = Path.Combine(Output, ViewName + ".png");
            if (!ViewportCapture.SavePng(tree.Root, path)) throw new IOException(path);
            Array.Sort(frames);
            var result = new JsonObject
            {
                ["view"] = ViewName, ["path"] = path, ["pid"] = System.Environment.ProcessId,
                ["frames"] = frames.Length, ["mean_ms"] = frames.Average(), ["p95_ms"] = frames[85], ["max_ms"] = frames[^1],
                ["sample_wall_ms"] = watch.Elapsed.TotalMilliseconds
            };
            if (ViewName == "meadow-walk")
                result["walk"] = await Walk(tree, camera, terrain, eye, token);
            return result;
        }
        finally
        {
            if (GodotObject.IsInstanceValid(original)) original.MakeCurrent();
            if (GodotObject.IsInstanceValid(camera)) camera.QueueFree();
        }
    }

    private static async Task<JsonObject> Walk(SceneTree tree, Camera3D camera, TerrainSession terrain,
        Vector2 anchor, CancellationToken token)
    {
        var times = new System.Collections.Generic.List<double>();
        var previous = Stopwatch.GetTimestamp();
        var step = 0f;
        var above50 = 0;
        var peakAt = 0f;
        var peakWhileUpdating = false;
        var peak = 0d;
        var peakGcMs = 0d;
        var peakPatchSwap = false;
        var patchPrepare = terrain.LastPrepareMs;
        var previousPause = GC.GetTotalPauseDuration();
        while (step < 42)
        {
            await Frame(tree, token);
            var sample = Stopwatch.GetElapsedTime(previous).TotalMilliseconds;
            previous = Stopwatch.GetTimestamp();
            var pause = GC.GetTotalPauseDuration();
            var prepare = terrain.LastPrepareMs;
            times.Add(sample);
            if (sample > 50) above50++;
            if (sample > peak)
            {
                peak = sample;
                peakAt = step;
                peakWhileUpdating = terrain.Scatter.Any(profile => profile.Updating);
                peakGcMs = (pause - previousPause).TotalMilliseconds;
                peakPatchSwap = prepare != patchPrepare;
            }
            previousPause = pause;
            patchPrepare = prepare;
            step += Math.Min(.15f, (float)sample * .0035f);
            var point = anchor + new Vector2(.42f, -.9075f) * step;
            Place(camera, terrain, point, 1.65f, point + new Vector2(9, -20), 1.4f);
        }
        times.Sort();
        return new JsonObject
        {
            ["frames"] = times.Count, ["mean_ms"] = times.Average(), ["p95_ms"] = times[(int)Math.Ceiling(times.Count * .95) - 1],
            ["max_ms"] = peak, ["above_50_ms"] = above50, ["peak_at_m"] = peakAt,
            ["scatter_busy_at_peak"] = peakWhileUpdating, ["patch_swap_at_peak"] = peakPatchSwap,
            ["gc_pause_at_peak_ms"] = peakGcMs
        };
    }

    private static void Place(Camera3D camera, TerrainSession terrain, Vector2 eye, float height, Vector2 target, float aim)
    {
        camera.GlobalPosition = terrain.ToGlobal(new Vector3(eye.X, terrain.Data.Sample(eye.X, eye.Y) + height, eye.Y));
        camera.LookAt(terrain.ToGlobal(new Vector3(target.X, terrain.Data.Sample(target.X, target.Y) + aim, target.Y)),
            eye == target ? Vector3.Forward : Vector3.Up);
    }

    private static async Task Frame(SceneTree tree, CancellationToken token)
    {
        await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        token.ThrowIfCancellationRequested();
    }
}
```

[DebugHost](debug-host.md)
