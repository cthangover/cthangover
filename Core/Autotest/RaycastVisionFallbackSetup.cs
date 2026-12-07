#if TOOLS
namespace Cthangover.Core.Autotest
{
    using System;
    using System.Diagnostics;
    using System.Linq;
    using System.Text.Json.Nodes;
    using Cthangover.Core.Mods.Vision;
    using Godot;

    public partial class RaycastVisionFallbackSetup : Node
    {
        private int passed;
        private int failed;
        private int gameplayEscPresses;

        public override void _Input(InputEvent input)
        {
            if (input is InputEventKey { Pressed: true, Keycode: Key.Escape }) gameplayEscPresses++;
        }

        public override async void _Ready()
        {
            try
            {
                var window = GetWindow();
                if (window.GetVisibleRect().Size.X < 640)
                {
                    // Godot's dummy display can start with a 64-pixel window.
                    window.ContentScaleMode = Window.ContentScaleModeEnum.CanvasItems;
                    window.ContentScaleAspect = Window.ContentScaleAspectEnum.Ignore;
                    window.ContentScaleSize = new Vector2I(1152, 648);
                }
                BuildWorld();
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                CheckWorld();
                CheckDenseSphere();
                CheckProviderDeadline();

                BuildCanvas();
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                CheckCanvas();
            }
            catch (Exception exception)
            {
                failed++;
                GD.PushError(exception.ToString());
            }
            GD.Print($"[TEST_RESULT] name=raycast_vision_fallback passed={passed} failed={failed}");
            GetTree().Quit(failed == 0 ? 0 : 1);
        }

        private void BuildWorld()
        {
            var cameraOwner = new CharacterBody3D { Name = "CameraOwner", Position = new Vector3(0, 0, -.5f) };
            AddChild(cameraOwner);
            cameraOwner.AddChild(new Camera3D { Name = "CastCamera", Current = true, Position = new Vector3(0, 0, .5f) });
            cameraOwner.AddChild(new MeshInstance3D { Name = "CameraOwnerMesh", Mesh = new BoxMesh() });

            var hud = new CanvasLayer { Name = "Hud", Layer = 1000 };
            AddChild(hud);
            var layout = new Control { Name = "EmptyShell", Size = GetViewport().GetVisibleRect().Size };
            hud.AddChild(layout);
            var transparent = new ColorRect
            {
                Name = "TransparentPanel", Color = Colors.Transparent, Size = layout.Size
            };
            layout.AddChild(transparent);
            transparent.AddChild(new Control { Name = "TransparentLeaf", Size = layout.Size });
            var centre = GetViewport().GetVisibleRect().GetCenter();
            var badge = new Label { Name = "VisibleHud", Text = "HUD", Position = centre - new Vector2(12, 12) };
            layout.AddChild(badge);
            layout.AddChild(new Label { Name = "CornerText", Text = "Corner", Size = layout.Size });
            var group = new CustomSpatial { Name = "Group", Position = new Vector3(0, 0, -2) };
            AddChild(group);
            group.AddChild(new CustomSpatial { Name = "Leaf" });
            AddChild(new CustomSpatial { Name = "Hidden3D", Visible = false, Position = new Vector3(0, 0, -1) });
            AddChild(new CustomSpatial { Name = "OutOfRange", Position = new Vector3(0, 0, -11) });

            var batch = new MultiMesh
            {
                TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = new BoxMesh(),
                InstanceCount = 512, VisibleInstanceCount = 500,
                CustomAabb = new Aabb(new Vector3(-.5f, -.5f, -3), new Vector3(1, 1, 11))
            };
            var transforms = Enumerable.Repeat(new Transform3D(Basis.Identity, new Vector3(3, 0, 0)), batch.InstanceCount).ToArray();
            transforms[0] = new Transform3D(Basis.Identity, new Vector3(0, 0, 7));
            transforms[7] = Transform3D.Identity;
            transforms[15] = new Transform3D(Basis.Identity, Vector3.Forward);
            RaycastVisionBatch.Publish(batch, transforms, batch.Mesh.GetAabb(),
                new Aabb(new Vector3(-.5f,-.5f,-3), new Vector3(4, 1, 11)));
            AddChild(new MultiMeshInstance3D { Name = "Batch", Multimesh = batch, Position = new Vector3(0, 0, -5) });
        }

        private void CheckWorld()
        {
            var tree = GetTree();
            var response = CastWarm(new RaycastVisionRequest());
            var hits = response["hits"].AsArray();
            Assert(hits.Count == 4 && Label(hits[0]) == "Leaf" && Label(hits[1]) == "Group",
                "3D leaf outranks a group at equal distance; invisible and distant nodes are absent");
            Assert(hits[0]["source"].GetValue<string>() == "node_position", "custom 3D type uses its position");
            var batch = hits.Single(hit => Label(hit) == "Batch#7");
            Assert(Int(batch, "visible_instance_count") == 500 && Int(response, "estimated_ahead") >= 480,
                "CPU snapshots report the instance count without scanning the renderer buffer");
            Assert(batch["distance"].GetValue<float>() > 4 && hits.All(hit => Label(hit) != "Batch#0"),
                "camera inside batch bounds still returns concrete forward instances at positive distances");
            var ui = response["ui"].AsArray();
            Assert(ui.Count == 1 && Label(ui[0]) == "VisibleHud" && Int(response, "ui_visited") == 2,
                "transparent layouts are skipped while painted controls outside the screen query still count");
            Assert(hits.All(hit => !Label(hit).StartsWith("CameraOwner", StringComparison.Ordinal)),
                "the third-person camera owner and its meshes are excluded");
            CheckLabels(response, hits.Concat(ui));

            response = CastWarm(new RaycastVisionRequest { Scan = 1, Labels = false });
            Assert(Int(response, "visited") == 1 && response["stopped_by"].GetValue<string>() == "scan_limit"
                && tree.Root.GetNodeOrNull("RaycastVisionOverlay") == null, "scan limit and no-label mode");

            response = CastWarm(new RaycastVisionRequest { Max = 1, Labels = false });
            Assert(Int(response, "shown") == 1 && Label(response["hits"][0]) == "Leaf"
                && response["stopped_by"].GetValue<string>() == "result_limit", "result limit preserves leaf priority");
        }

        private JsonObject CastWarm(RaycastVisionRequest request)
        {
            // The first pass in a new CLR may JIT the search itself. A deadline still returns a partial answer.
            JsonObject response = null;
            for (var attempt = 0; attempt < 8; attempt++)
            {
                response = RaycastVisionService.Cast(GetTree(), request, out _);
                if (response["stopped_by"].GetValue<string>() != "time_limit") break;
            }
            return response;
        }

        private void CheckDenseSphere()
        {
            const int count = 1_000_000;
            var multi = new MultiMesh
            {
                TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                Mesh = new BoxMesh { Size = new Vector3(.3f,.3f,.3f) },
                InstanceCount = count
            };
            var transforms = new Transform3D[count];
            Array.Fill(transforms, new Transform3D(Basis.Identity, new Vector3(1,0,-1)));
            transforms[0] = new Transform3D(Basis.Identity, new Vector3(0,0,-1.8f));
            var bounds = new Aabb(new Vector3(-.3f,-.3f,-2), new Vector3(1.6f,.6f,1.3f));
            var buffer = new float[count * 12];
            for (var index = 0; index < count; index++)
            {
                var start = index * 12;
                buffer[start] = buffer[start + 5] = buffer[start + 10] = 1;
                buffer[start + 3] = transforms[index].Origin.X;
                buffer[start + 11] = transforms[index].Origin.Z;
            }
            multi.CustomAabb = bounds;
            multi.Buffer = buffer;
            RaycastVisionBatch.Publish(multi, transforms, multi.Mesh.GetAabb(), bounds);
            var dense = new MultiMeshInstance3D { Name = "Dense", Multimesh = multi };
            AddChild(dense);
            var request = new RaycastVisionRequest { Radius = 1.5f, Depth = 15, Labels = false, Ui = false };
            var started = Stopwatch.GetTimestamp();
            var first = RaycastVisionService.Cast(GetTree(), request, out _);
            var elapsed = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            Assert(elapsed < RaycastVisionBudget.RequestMilliseconds && first["truncated"].GetValue<bool>(),
                "a million placements return a bounded partial sphere cast, including the first call");
            var warm = CastWarm(request);
            Assert(warm["stopped_by"].GetValue<string>() is "batch_limit" or "result_limit" or "time_limit" or "scan_limit"
                && Int(warm, "visited") <= 100 && Int(warm, "work_visited") < 2048,
                "the sphere respects the instance and discovery budgets");
            Assert(Int(warm, "shown") == 10 && Label(warm["hits"][0]) == "Dense#0",
                "a centre instance comes first while the sphere fills the other slots with closer side hits");
            GD.Print($"[VISION_DENSE] first_ms={elapsed:F2} warm_ms={warm["elapsed_ms"]} visited={warm["visited"]} stopped_by={warm["stopped_by"]}");
            RemoveChild(dense);
            dense.QueueFree();
        }

        private void CheckProviderDeadline()
        {
            var provider = new DeadlineProvider();
            AddChild(provider);
            var started = Stopwatch.GetTimestamp();
            var response = RaycastVisionService.Cast(GetTree(), new RaycastVisionRequest { Labels = false }, out _);
            Assert(response["stopped_by"].GetValue<string>() == "time_limit"
                && Stopwatch.GetElapsedTime(started).TotalMilliseconds < RaycastVisionBudget.RequestMilliseconds,
                "provider work is interrupted at the request deadline and preserves a partial response");
            RemoveChild(provider);
            provider.QueueFree();
        }

        private void BuildCanvas()
        {
            GetNode<CharacterBody3D>("CameraOwner").QueueFree();
            GetNode<CanvasLayer>("Hud").QueueFree();
            GetNode<MultiMeshInstance3D>("Batch").QueueFree();
            var centre = GetViewport().GetVisibleRect().GetCenter();
            AddChild(new CustomCanvas { Name = "CustomCanvas", Position = centre });
            AddChild(new CustomControl
            {
                Name = "CustomControl", Position = centre - new Vector2(30, 10), Size = new Vector2(60, 20)
            });
            var hidden = new Control { Name = "HiddenCanvas", Visible = false, Position = centre };
            AddChild(hidden);
            hidden.AddChild(new CustomCanvas { Name = "HiddenDescendant" });
        }

        private void CheckCanvas()
        {
            var tree = GetTree();
            var response = CastWarm(new RaycastVisionRequest());
            var hits = response["hits"].AsArray();
            Assert(response["dimension"].GetValue<string>() == "2d" && hits.Count == 2,
                "2D automatically uses canvas and skips hidden children");
            Assert(hits.Any(hit => Label(hit) == "CustomCanvas" && hit["source"].GetValue<string>() == "canvas_position"),
                "custom Node2D is selectable by position");
            Assert(hits.Any(hit => Label(hit) == "CustomControl" && hit["screen_rect"][2].GetValue<float>() == 60),
                "custom Control is selectable by size");
            CheckLabels(response, hits);

            response = CastWarm(new RaycastVisionRequest { Max = 1 });
            Assert(Int(response, "estimated_ahead") == 1, "2D estimate includes the remaining node");
            CheckLabels(response, response["hits"].AsArray());
            using var esc = new InputEventKey { Pressed = true, Keycode = Key.Escape };
            GetViewport().PushInput(esc);
            Assert(tree.Root.GetNodeOrNull("RaycastVisionOverlay") == null && gameplayEscPresses == 0,
                "Esc dismisses the overlay without reaching gameplay");
            GetViewport().PushInput(esc);
            Assert(gameplayEscPresses == 1, "the next Esc reaches gameplay");
        }

        private void CheckLabels(JsonObject response, System.Collections.Generic.IEnumerable<JsonNode> hits)
        {
            var overlay = GetTree().Root.GetNode<CanvasLayer>("RaycastVisionOverlay");
            var labels = overlay.GetChildren().OfType<Label>().Where(label => label.Visible).ToArray();
            var rectangles = labels.Select(label => label.GetRect()).ToArray();
            var area = GetViewport().GetVisibleRect();
            var expected = hits.Select(Label).ToArray();
            Assert(labels.Length == expected.Length + 1 && expected.All(name => labels.Any(label => label.Text == name)),
                "visible overlay labels exactly match the hit names and include the help prompt");
            Assert(rectangles.All(area.Encloses) && rectangles.SelectMany((rectangle, i) => rectangles.Skip(i + 1)
                .Select(other => rectangle.Intersects(other))).All(intersects => !intersects), "label rectangles fit and do not overlap");
            Assert(overlay.Layer > 1000 && Int(response["overlay"], "hidden_labels") == 0,
                "the overlay draws above the authored HUD and reports its layout");
        }

        private static string Label(JsonNode hit) => hit["label"].GetValue<string>();
        private static int Int(JsonNode row, string key) => row[key].GetValue<int>();

        private void Assert(bool condition, string message)
        {
            if (condition) passed++;
            else
            {
                failed++;
                GD.PushError(message);
            }
        }

        private partial class CustomSpatial : Node3D;
        private partial class CustomCanvas : Node2D;
        private partial class CustomControl : Panel;

        private partial class DeadlineProvider : Node3D, IRaycastVisionProvider
        {
            public void CollectRaycastVision(RaycastVisionProbe probe, RaycastVisionScreenArea? area,
                System.Threading.CancellationToken token)
            {
                var started = Stopwatch.GetTimestamp();
                while (Stopwatch.GetElapsedTime(started).TotalMilliseconds < 30)
                    probe.Checkpoint();
            }
        }
    }
}
#endif
