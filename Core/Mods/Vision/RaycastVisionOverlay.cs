namespace Cthangover.Core.Mods.Vision
{
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using Godot;

    /// <summary>Shares the selected hit names with the player without intercepting ordinary gameplay input.</summary>
    internal sealed partial class RaycastVisionOverlay : CanvasLayer
    {
        private const string NodeName = "RaycastVisionOverlay";
        private const string DismissHint = "Нажмите Esc, чтобы выйти из помощника рейкаст-зрения";
        private const int OverlayLayer = 1025;
        private const float Margin = 12f;
        private readonly List<(RaycastVisionMark Mark, Label Label, Line2D Leader)> labels = new();
        private readonly List<Rect2> placed = new();
        private Label hint;
        private ulong scene;

        internal static bool Clear(SceneTree tree)
        {
            var overlay = tree?.Root.GetNodeOrNull<RaycastVisionOverlay>(NodeName);
            if (overlay == null) return false;
            overlay.Dismiss();
            return true;
        }

        internal static JsonObject Show(SceneTree tree, RaycastVisionMark[] marks)
        {
            Clear(tree);
            var overlay = new RaycastVisionOverlay
            {
                Name = NodeName, Layer = OverlayLayer, ProcessMode = ProcessModeEnum.Always,
                scene = tree.CurrentScene?.GetInstanceId() ?? 0
            };
            foreach (var mark in marks)
            {
                var label = CreateLabel(mark.Text);
                var leader = new Line2D { DefaultColor = new Color(.93f, .93f, .93f, .85f), Width = 1.5f, ZIndex = -1 };
                leader.AddPoint(Vector2.Zero);
                leader.AddPoint(Vector2.Zero);
                overlay.AddChild(leader);
                overlay.AddChild(label);
                overlay.labels.Add((mark, label, leader));
            }
            overlay.hint = CreateLabel(DismissHint);
            overlay.AddChild(overlay.hint);
            // The last root child receives _Input before the gameplay shell. This consumes Esc before
            // its pause/free-camera handlers can also act on the same event.
            tree.Root.AddChild(overlay);
            overlay.UpdatePositions();
            return overlay.DescribeLayout();
        }

        public override void _Input(InputEvent input)
        {
            if (input is InputEventKey { Pressed: true, Echo: false } key
                && (key.Keycode == Key.Escape || key.PhysicalKeycode == Key.Escape))
            {
                GetViewport().SetInputAsHandled();
                Dismiss();
            }
        }

        public override void _Process(double delta)
        {
            if ((GetTree().CurrentScene?.GetInstanceId() ?? 0) != scene) Dismiss();
            else UpdatePositions();
        }

        private void UpdatePositions()
        {
            var viewport = GetViewport();
            var view = viewport.GetVisibleRect();
            var area = view.Grow(-Margin);
            var camera = viewport.GetCamera3D();
            placed.Clear();

            hint.Hide();
            var bottom = area.End - hint.Size;
            if (area.HasArea() && bottom.X >= area.Position.X && bottom.Y >= area.Position.Y)
            {
                hint.Position = new Vector2(area.GetCenter().X - hint.Size.X * .5f, bottom.Y);
                hint.Show();
                placed.Add(hint.GetRect());
            }

            foreach (var (mark, label, leader) in labels)
            {
                label.Hide();
                leader.Hide();
                var target = GodotObject.InstanceFromId(mark.NodeId);
                Vector2 screen;
                if (mark.OnCanvas && target is CanvasItem { SelfModulate.A: > 0 } item && RaycastVisionScreen.VisibleWithAncestors(item))
                {
                    var local = new Vector2(mark.LocalPoint.X, mark.LocalPoint.Y);
                    screen = item.GetGlobalTransformWithCanvas() * local + RaycastVisionProbe.WindowOffset(item);
                }
                else if (camera != null && target is Node3D spatial && RaycastVisionScreen.VisibleWithAncestors(spatial))
                {
                    var point = spatial.ToGlobal(mark.LocalPoint);
                    if (camera.IsPositionBehind(point)) continue;
                    screen = camera.UnprojectPosition(point);
                }
                else continue;
                if (!screen.IsFinite() || !TryPlace(area, screen, label.Size, out var rectangle)) continue;
                label.Position = rectangle.Position;
                label.Show();
                placed.Add(rectangle);
                leader.SetPointPosition(0, screen.Clamp(area.Position, area.End));
                leader.SetPointPosition(1, screen.Clamp(rectangle.Position, rectangle.End));
                leader.Show();
            }
        }

        private bool TryPlace(Rect2 area, Vector2 anchor, Vector2 size, out Rect2 result)
        {
            result = default;
            var max = area.End - size;
            if (!area.HasArea() || max.X < area.Position.X || max.Y < area.Position.Y) return false;

            var origin = new Vector2(anchor.X - size.X * .5f, anchor.Y - size.Y - 6).Clamp(area.Position, max);
            // Search up and down before trying adjacent columns. Prefer the order of the result list.
            var step = size.Y + 6;
            for (var column = 0; column < 3; column++)
            {
                var x = Mathf.Clamp(origin.X + (column == 1 ? -1 : column == 2 ? 1 : 0) * (size.X + 8),
                    area.Position.X, max.X);
                for (var offset = 0; offset <= placed.Count; offset++)
                {
                    if (Unoccupied(new Rect2(x, Mathf.Max(area.Position.Y, origin.Y - offset * step), size.X, size.Y), out result))
                        return true;
                    if (offset > 0 && Unoccupied(new Rect2(x, Mathf.Min(max.Y, origin.Y + offset * step), size.X, size.Y), out result))
                        return true;
                }
            }
            return false;
        }

        private bool Unoccupied(Rect2 rectangle, out Rect2 result)
        {
            result = rectangle;
            foreach (var other in placed)
                if (other.Grow(3).Intersects(rectangle)) return false;
            return true;
        }

        private JsonObject DescribeLayout()
        {
            var visible = new JsonArray();
            foreach (var (mark, label, _) in labels)
                if (label.Visible)
                    visible.Add(new JsonObject { ["label"] = mark.Text, ["rect"] = RaycastVisionProbe.Rect(label.GetRect()) });
            return new JsonObject
            {
                ["viewport"] = RaycastVisionProbe.Rect(GetViewport().GetVisibleRect()),
                ["layer"] = Layer,
                ["visible_labels"] = visible,
                ["hidden_labels"] = labels.Count - visible.Count,
                ["hint"] = hint.Visible
                    ? new JsonObject { ["text"] = hint.Text, ["rect"] = RaycastVisionProbe.Rect(hint.GetRect()) } : null
            };
        }

        private void Dismiss()
        {
            SetProcessInput(false);
            SetProcess(false);
            Hide();
            // Unpublish the old name immediately so successive commands can replace it within one frame.
            GetParent()?.RemoveChild(this);
            QueueFree();
        }

        private static Label CreateLabel(string text)
        {
            var label = new Label { Text = text, MouseFilter = Control.MouseFilterEnum.Ignore };
            label.AddThemeColorOverride("font_color", Colors.White);
            label.AddThemeColorOverride("font_outline_color", Colors.Black);
            label.AddThemeConstantOverride("outline_size", 6);
            label.AddThemeFontSizeOverride("font_size", 18);
            label.Size = label.GetMinimumSize();
            return label;
        }
    }
}
