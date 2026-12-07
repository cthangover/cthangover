namespace Cthangover.Core.Mods.Vision
{
    using System.Collections.Generic;
    using Godot;

    /// <summary>Shares the selected hit names with the player without intercepting ordinary gameplay input.</summary>
    internal sealed partial class RaycastVisionOverlay : CanvasLayer
    {
        private const string NodeName = "RaycastVisionOverlay";
        private const string DismissHint = "Нажмите Esc, чтобы выйти из помощника рейкаст-зрения";
        private readonly List<(RaycastVisionMark Mark, Label Label)> labels = new();
        private Label hint;
        private ulong scene;

        internal static bool Clear(SceneTree tree)
        {
            var overlay = tree?.Root.GetNodeOrNull<RaycastVisionOverlay>(NodeName);
            if (overlay == null) return false;
            overlay.Dismiss();
            return true;
        }

        internal static void Show(SceneTree tree, RaycastVisionMark[] marks)
        {
            Clear(tree);
            var overlay = new RaycastVisionOverlay
            {
                Name = NodeName, Layer = 100, ProcessMode = ProcessModeEnum.Always,
                scene = tree.CurrentScene?.GetInstanceId() ?? 0
            };
            foreach (var mark in marks)
            {
                var label = CreateLabel(mark.Text);
                overlay.AddChild(label);
                overlay.labels.Add((mark, label));
            }
            overlay.hint = CreateLabel(DismissHint);
            overlay.AddChild(overlay.hint);
            // The last root child receives _Input before the gameplay shell. This consumes Esc before
            // its pause/free-camera handlers can also act on the same event.
            tree.Root.AddChild(overlay);
            overlay.UpdatePositions();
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
            var area = viewport.GetVisibleRect();
            var camera = viewport.GetCamera3D();
            foreach (var (mark, label) in labels)
            {
                label.Hide();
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
                if (!area.HasPoint(screen)) continue;
                label.Position = screen - new Vector2(label.Size.X * .5f, label.Size.Y + 4);
                label.Show();
            }
            hint.Position = area.Position + new Vector2((area.Size.X - hint.Size.X) * .5f, area.Size.Y - hint.Size.Y - 20);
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
