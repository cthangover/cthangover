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

        private static bool warmed;

        public static JsonObject Cast(SceneTree tree, RaycastVisionRequest request, out bool overlayChanged,
            CancellationToken token = default)
        {
            var response = CastOnce(tree, request, out overlayChanged, token);
            if (warmed) return response;
            warmed = true;
            // The first query of a process also compiles the vision path. If that alone used up the search
            // deadline, repeat the query once on the now compiled path instead of returning an empty result.
            if (response["stopped_by"]?.GetValue<string>() != "time_limit") return response;
            var first = response["elapsed_ms"]?.GetValue<double>() ?? 0;
            response = CastOnce(tree, request, out overlayChanged, token);
            response["warm_up_ms"] = first;
            return response;
        }

        private static JsonObject CastOnce(SceneTree tree, RaycastVisionRequest request, out bool overlayChanged,
            CancellationToken token)
        {
            if (tree?.Root is not { } viewport)
                throw new InvalidOperationException("Raycast vision requires an active viewport.");

            using var budget = new RaycastVisionBudget(token);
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
            RaycastVisionProbe screenProbe = null;
            JsonObject response;
            if (use3D)
            {
                if (camera == null) throw new InvalidOperationException("3D raycast vision requires an active Camera3D.");
                var depth = InRange(request.Depth, .01f, 100, "depth");
                var radius = InRange(request.Radius, 0, 8, "radius");
                var screenCentre = viewport.GetVisibleRect().GetCenter();
                var direction = camera.ProjectRayNormal(screenCentre);
                var volume = new RaycastVisionVolume(camera.ProjectRayOrigin(screenCentre), direction, depth, radius);
                probe = new RaycastVisionProbe(camera, volume, max, scan, budget);
                try
                {
                    RaycastVisionVisuals.Collect(viewport, probe, budget.Token);
                    probe.Run(budget.Token);
                }
                catch (RaycastVisionBudget.Expired) { }
                catch (OperationCanceledException) when (budget.DeadlineCancelled) { budget.MarkExpired(); }
                if (request.Ui && !budget.TimedOut)
                {
                    var uiMax = InRange(request.UiMax, 1, 20, "ui_max");
                    screenProbe = new RaycastVisionProbe(null, default, uiMax, Math.Min(scan, 32), budget, float.PositiveInfinity);
                    ReadScreen(viewport, area, screenProbe, true, budget, drawnOnly: true);
                }
                response = new JsonObject
                {
                    ["dimension"] = "3d", ["camera"] = camera.GetPath().ToString(),
                    ["origin"] = RaycastVisionProbe.Vector(volume.Origin), ["direction"] = RaycastVisionProbe.Vector(volume.Direction),
                    ["depth"] = depth, ["radius"] = radius
                };
            }
            else
            {
                probe = new RaycastVisionProbe(null, default, max, scan, budget, float.PositiveInfinity);
                ReadScreen(viewport, area, probe, request.Ui, budget);
                var inverse = viewport.GetCanvasTransform().AffineInverse();
                response = new JsonObject
                {
                    ["dimension"] = "2d", ["camera"] = viewport.GetCamera2D()?.GetPath().ToString(),
                    ["origin"] = RaycastVisionProbe.Vector(inverse * area.Centre),
                    ["distance_unit"] = "logical_pixels"
                };
            }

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
            if (use3D)
            {
                response["ui_shown"] = screenProbe?.Shown ?? 0;
                response["ui_visited"] = screenProbe?.Visited ?? 0;
                response["ui"] = new JsonArray();
                if (screenProbe != null)
                {
                    response["ui"] = screenProbe.ReadHits(out var screenMarks);
                    var worldCount = marks.Length;
                    Array.Resize(ref marks, worldCount + screenMarks.Length);
                    Array.Copy(screenMarks, 0, marks, worldCount, screenMarks.Length);
                }
            }
            if (request.Labels)
            {
                response["overlay"] = RaycastVisionOverlay.Show(tree, marks);
                overlayChanged = true;
            }
            else overlayChanged = Clear(tree);
            response["elapsed_ms"] = budget.ElapsedMilliseconds;
            return response;
        }

        private static void ReadScreen(Viewport viewport, RaycastVisionScreenArea area, RaycastVisionProbe probe,
            bool ui, RaycastVisionBudget budget, bool drawnOnly = false)
        {
            try
            {
                RaycastVisionScreen.Collect(viewport, area, probe, ui, budget.Token, drawnOnly: drawnOnly);
                probe.Run(budget.Token);
            }
            catch (RaycastVisionBudget.Expired) { }
            catch (OperationCanceledException) when (budget.DeadlineCancelled) { budget.MarkExpired(); }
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
