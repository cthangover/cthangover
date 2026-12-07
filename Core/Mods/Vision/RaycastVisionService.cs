namespace Cthangover.Core.Mods.Vision
{
    using System;
    using System.Text.Json.Nodes;
    using System.Threading;
    using Godot;

    /// <summary>Queries the active world and canvas on the scene thread and updates the player overlay.</summary>
    public static class RaycastVisionService
    {
        public static bool Clear(SceneTree tree) => RaycastVisionOverlay.Clear(tree);

        public static JsonObject Cast(SceneTree tree, RaycastVisionRequest request, out bool overlayChanged,
            CancellationToken token = default)
        {
            if (tree?.Root is not { } viewport)
                throw new InvalidOperationException("Raycast vision requires an active viewport.");

            var scan = InRange(request.Scan, 1, 256, "scan");
            var max = InRange(request.Max, 1, 64, "max");
            var camera = viewport.GetCamera3D();
            var use3D = request.Dimension switch
            {
                "auto" => camera != null,
                "3d" => true,
                "2d" => false,
                _ => throw new ArgumentException("dimension must be auto, 2d, or 3d.")
            };
            var area = ReadArea(viewport, request);
            RaycastVisionProbe probe;
            JsonObject response;
            if (use3D)
            {
                if (camera == null) throw new InvalidOperationException("3D raycast vision requires an active Camera3D.");
                var depth = InRange(request.Depth, .01f, 60, "depth");
                var radius = InRange(request.Radius, 0, 8, "radius");
                var pose = camera.GetCameraTransform();
                var volume = new RaycastVisionVolume(pose.Origin, -pose.Basis.Z.Normalized(), depth, radius);
                probe = new RaycastVisionProbe(camera, volume, max, scan);
                Read3D(viewport, probe, area, request.Ui, token);
                response = new JsonObject
                {
                    ["dimension"] = "3d", ["camera"] = camera.GetPath().ToString(),
                    ["origin"] = RaycastVisionProbe.Vector(volume.Origin), ["direction"] = RaycastVisionProbe.Vector(volume.Direction),
                    ["depth"] = depth, ["radius"] = radius
                };
            }
            else
            {
                probe = new RaycastVisionProbe(null, default, max, scan, float.PositiveInfinity);
                RaycastVisionScreen.Collect(viewport, area, probe, request.Ui, token);
                probe.Run(token);
                var inverse = viewport.GetCanvasTransform().AffineInverse();
                response = new JsonObject
                {
                    ["dimension"] = "2d", ["camera"] = viewport.GetCamera2D()?.GetPath().ToString(),
                    ["origin"] = RaycastVisionProbe.Vector(inverse * area.Centre),
                    ["distance_unit"] = "logical_pixels"
                };
            }

            // Optional instance metadata must leave the main near-first candidate search its full budget.
            probe.EnrichBatches(token);
            var ahead = probe.EstimateAhead();
            response["screen_origin"] = RaycastVisionProbe.Vector(area.Centre);
            response["screen_bounds"] = RaycastVisionProbe.Rect(area.Bounds);
            response["scan"] = scan;
            response["max"] = max;
            response["shown"] = probe.Shown;
            response["visited"] = probe.Visited;
            response["work_visited"] = probe.WorkVisited;
            response["stopped_by"] = probe.StoppedBy;
            response["truncated"] = probe.Incomplete || probe.StoppedBy != "distance";
            response["estimated_ahead"] = ahead;
            response["estimate_scope"] = "discovered node and intersecting group bounds";
            response["hint"] = probe.Hint(ahead);
            response["hits"] = probe.ReadHits(out var marks);
            response["terrain"] = probe.Terrain;
            response["labels"] = request.Labels;
            if (request.Labels)
            {
                RaycastVisionOverlay.Show(tree, marks);
                overlayChanged = true;
            }
            else overlayChanged = Clear(tree);
            return response;
        }

        private static void Read3D(Viewport viewport, RaycastVisionProbe probe, RaycastVisionScreenArea area,
            bool ui, CancellationToken token)
        {
            var space = probe.Camera.GetWorld3D()?.DirectSpaceState;
            using var physics = space == null ? null : new RaycastVisionPhysics(space, probe, centreRay: false);
            if (ui) RaycastVisionScreen.Collect(viewport, area, probe, true, token);
            RaycastVisionVisuals.Collect(viewport, probe, token);
            using var centre = space != null && probe.Volume.Radius > 0 && probe.HasProviders
                ? new RaycastVisionPhysics(space, probe, centreRay: true) : null;
            probe.Run(token);
            probe.DescribeSurfaces(token);
        }

        private static RaycastVisionScreenArea ReadArea(Viewport viewport, RaycastVisionRequest request)
        {
            var screen = viewport.GetVisibleRect();
            var centre = request.At switch
            {
                "center" => screen.GetCenter(),
                "cursor" => viewport.GetMousePosition(),
                _ => throw new ArgumentException("at must be center or cursor.")
            };
            return request.Area switch
            {
                "screen" => new RaycastVisionScreenArea(centre, screen),
                "point" => new RaycastVisionScreenArea(centre, new Rect2(centre, Vector2.Zero)),
                "circle" => Circle(centre, InRange(request.ScreenRadius, 1, 4096, "screen_radius")),
                "rect" when request.ScreenSize is { } size => new RaycastVisionScreenArea(centre,
                    new Rect2(centre - size * .5f, new Vector2(InRange(size.X, 1, 4096, "width"), InRange(size.Y, 1, 4096, "height")))),
                _ => throw new ArgumentException("area must be point, circle, rect (with size [width,height]), or screen.")
            };
        }

        private static RaycastVisionScreenArea Circle(Vector2 centre, float radius)
            => new(centre, new Rect2(centre - Vector2.One * radius, Vector2.One * (2 * radius)), radius);

        private static T InRange<T>(T value, T low, T high, string name) where T : IComparable<T>
            => value.CompareTo(low) >= 0 && value.CompareTo(high) <= 0
                ? value : throw new ArgumentException($"{name} must be from {low:g} to {high:g}.");
    }
}
