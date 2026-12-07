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

    /// <summary>Raycast vision for a 3D camera or a canvas area, with optional player labels.</summary>
    public sealed class ModDevelopmentCameraCast : IModDevelopmentCommand
    {
        public IReadOnlyCollection<string> Commands { get; } = new[] { "camera.cast", "camera.cast.clear" };
        public string Description => "Raycast vision: identify what is in the view without a frame. "
            + "3D depth 10 m, radius 0 m (ray; positive, swept sphere). 2D and screen UI use area=point/circle/rect/screen, "
            + "at=center/cursor, screen_radius or size. Shared scan=100 and max=10. "
            + "Results include matching player labels (labels=false to suppress). Esc or camera.cast.clear dismisses them.";

        public Task<JsonNode> ExecuteAsync(ModDevelopmentContext context, string command, CancellationToken token)
        {
            if (command == "camera.cast.clear")
            {
                var removed = CameraCastOverlay.Clear(context.Tree);
                if (removed) context.MarkChanged();
                return Task.FromResult<JsonNode>(new JsonObject { ["cleared"] = removed });
            }
            if (!GameEnvironment.IsRuntime || context.Tree?.Root is not { } viewport)
                throw new InvalidOperationException("camera.cast requires an active viewport.");

            var labels = context.Request["labels"]?.GetValue<bool>() ?? true;
            var scan = ReadLimit(context.Request, "scan", 100, 256);
            var max = ReadLimit(context.Request, "max", 10, 64);
            var camera = viewport.GetCamera3D();
            var use3D = (context.Request["dimension"]?.GetValue<string>() ?? "auto") switch
            {
                "auto" => camera != null,
                "3d" => true,
                "2d" => false,
                _ => throw new ArgumentException("dimension must be auto, 2d, or 3d.")
            };
            var area = CameraCastScreen.ReadArea(viewport, context.Request);
            CameraCastProbe probe;
            JsonObject response;
            if (use3D)
            {
                if (camera?.GetWorld3D()?.DirectSpaceState is not { } space)
                    throw new InvalidOperationException("3D raycast vision requires an active Camera3D and physics world.");
                var depth = ReadDistance(context.Request, "depth", 10, .01f, 60);
                var radius = ReadDistance(context.Request, "radius", 0, 0, 8);
                var pose = camera.GetCameraTransform();
                var volume = new CameraCastVolume(pose.Origin, -pose.Basis.Z.Normalized(), depth, radius);
                probe = new CameraCastProbe(camera, volume, max, scan);
                Read3D(context, probe, area, space, token);
                response = new JsonObject
                {
                    ["dimension"] = "3d", ["camera"] = camera.GetPath().ToString(),
                    ["origin"] = CameraCastProbe.Vector(volume.Origin), ["direction"] = CameraCastProbe.Vector(volume.Direction),
                    ["depth"] = depth, ["radius"] = radius
                };
            }
            else
            {
                probe = new CameraCastProbe(null, default, max, scan, float.PositiveInfinity);
                foreach (var provider in ModDevelopmentCommands.CameraCastProviders())
                    provider.CollectCameraCast2D(probe, area, token);
                CameraCastScreen.Collect(viewport, area, probe, includeWorld: true, token);
                probe.Run(token);
                var camera2D = viewport.GetCamera2D();
                var inverse = viewport.GetCanvasTransform().AffineInverse();
                response = new JsonObject
                {
                    ["dimension"] = "2d", ["camera"] = camera2D?.GetPath().ToString(),
                    ["origin"] = CameraCastProbe.Vector(inverse * area.Centre),
                    ["distance_unit"] = "logical_pixels"
                };
            }

            var ahead = probe.EstimateAhead();
            response["screen_origin"] = CameraCastProbe.Vector(area.Centre);
            response["screen_bounds"] = CameraCastProbe.Rect(area.Bounds);
            response["scan"] = scan;
            response["max"] = max;
            response["shown"] = probe.Shown;
            response["visited"] = probe.Visited;
            response["work_visited"] = probe.WorkVisited;
            response["stopped_by"] = probe.StoppedBy;
            response["truncated"] = probe.Incomplete || probe.StoppedBy != "distance";
            response["estimated_ahead"] = ahead;
            response["estimate_scope"] = "intersecting indexed group bounds";
            response["hint"] = probe.Hint(ahead);
            response["hits"] = probe.ReadHits(out var marks);
            response["terrain"] = probe.Terrain;
            response["labels"] = labels;
            if (labels)
            {
                CameraCastOverlay.Show(context.Tree, marks);
                context.MarkChanged();
            }
            else if (CameraCastOverlay.Clear(context.Tree)) context.MarkChanged();
            return Task.FromResult<JsonNode>(response);
        }

        private static void Read3D(ModDevelopmentContext context, CameraCastProbe probe, CameraCastScreenArea area,
            PhysicsDirectSpaceState3D space, CancellationToken token)
        {
            var providers = ModDevelopmentCommands.CameraCastProviders().ToArray();
            using var physics = new CameraCastPhysics(space, probe, centreRay: false);
            using var centre = probe.Volume.Radius > 0 && providers.Length > 0
                ? new CameraCastPhysics(space, probe, centreRay: true) : null;
            if (context.Request["ui"]?.GetValue<bool>() ?? true)
                CameraCastScreen.Collect(context.Tree.Root, area, probe, includeWorld: false, token);
            foreach (var provider in providers) provider.CollectCameraCast(probe, token);
            CameraCastVisuals.Collect(context.Tree.CurrentScene, probe, token);
            probe.Run(token);
            foreach (var provider in providers) provider.DescribeCameraCastTerrain(probe, token);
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
