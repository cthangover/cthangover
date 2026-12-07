namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Utils;
    using Godot;

    /// <summary>Read-only raycast vision from the active gameplay camera.</summary>
    public sealed class ModDevelopmentCameraCast : IModDevelopmentCommand
    {
        public IReadOnlyCollection<string> Commands { get; } = new[] { "camera.cast", "camera.cast.clear" };
        public string Description => "Raycast vision: identify what is in front of the active camera without a frame. "
            + "depth 10 m, radius 0 m (ray; positive, swept sphere), scan 100 candidates, max 10 shown. "
            + "Returns ordered contacts, vegetation recipes, materials, wind, terrain and the search limits reached. "
            + "Matching player labels are enabled by default (labels=false to suppress). Esc or camera.cast.clear dismisses them.";

        public Task<JsonNode> ExecuteAsync(ModDevelopmentContext context, string command, CancellationToken token)
        {
            if (command == "camera.cast.clear")
            {
                var removed = CameraCastOverlay.Clear(context.Tree);
                if (removed) context.MarkChanged();
                return Task.FromResult<JsonNode>(new JsonObject { ["cleared"] = removed });
            }
            var labels = context.Request["labels"]?.GetValue<bool>() ?? true;
            var depth = ReadDistance(context.Request, "depth", 10, .01f, 60);
            var radius = ReadDistance(context.Request, "radius", 0, 0, 8);
            var scan = ReadLimit(context.Request, "scan", 100, 256);
            var max = ReadLimit(context.Request, "max", 10, 64);
            if (!GameEnvironment.IsRuntime || context.Tree?.Root.GetCamera3D() is not { } camera
                || camera.GetWorld3D()?.DirectSpaceState is not { } space)
                throw new InvalidOperationException("camera.cast requires an active 3D camera and a physics world.");

            var pose = camera.GetCameraTransform();
            var volume = new CameraCastVolume(pose.Origin, -pose.Basis.Z.Normalized(), depth, radius);
            var probe = new CameraCastProbe(camera, volume, max, scan);
            using var physics = new CameraCastPhysics(space, probe, centreRay: false);
            var providers = ModDevelopmentCommands.CameraCastProviders().ToArray();
            using var centre = radius > 0 && providers.Length > 0 ? new CameraCastPhysics(space, probe, centreRay: true) : null;
            foreach (var provider in providers) provider.CollectCameraCast(probe, token);
            CameraCastVisuals.Collect(context.Tree.CurrentScene, probe, token);
            probe.Run(token);
            foreach (var provider in providers) provider.DescribeCameraCastTerrain(probe, token);
            var ahead = probe.EstimateAhead();
            var shown = probe.Shown;
            var hint = probe.Hint(ahead);
            var hits = probe.ReadHits(out var marks);
            if (labels)
            {
                CameraCastOverlay.Show(context.Tree, marks);
                context.MarkChanged();
            }
            else if (CameraCastOverlay.Clear(context.Tree)) context.MarkChanged();
            return Task.FromResult<JsonNode>(new JsonObject
            {
                ["camera"] = camera.GetPath().ToString(),
                ["origin"] = CameraCastProbe.Vector(volume.Origin),
                ["direction"] = CameraCastProbe.Vector(volume.Direction),
                ["depth"] = depth,
                ["radius"] = radius,
                ["scan"] = scan,
                ["max"] = max,
                ["shown"] = shown,
                ["visited"] = probe.Visited,
                ["work_visited"] = probe.WorkVisited,
                ["stopped_by"] = probe.StoppedBy,
                ["truncated"] = probe.Incomplete || probe.StoppedBy != "distance",
                ["estimated_ahead"] = ahead,
                ["estimate_scope"] = "intersecting indexed group bounds",
                ["hint"] = hint,
                ["hits"] = hits,
                ["labels"] = labels,
                ["terrain"] = probe.Terrain
            });
        }

        private static int ReadLimit(JsonObject request, string key, int fallback, int cap)
        {
            var value = request[key]?.GetValue<int>() ?? fallback;
            return value >= 1 && value <= cap ? value : throw new ArgumentException($"{key} must be from 1 to {cap}.");
        }

        private static float ReadDistance(JsonObject request, string key, float fallback, float low, float high)
        {
            var number = request[key]?.GetValue<float>() ?? fallback;
            return float.IsFinite(number) && number >= low && number <= high
                ? number : throw new ArgumentException($"{key} must be from {low:g} to {high:g} metres.");
        }
    }
}
