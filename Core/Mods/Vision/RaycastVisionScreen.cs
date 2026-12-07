namespace Cthangover.Core.Mods.Vision
{
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using System.Threading;
    using Cthangover.Core.Bootstrap;
    using Cthangover.Core.UI;
    using Godot;

    /// <summary>Reads screen-space canvas geometry and visible UI in the selected area.</summary>
    internal static class RaycastVisionScreen
    {
        internal static bool Collect(Viewport viewport, RaycastVisionScreenArea area, RaycastVisionProbe probe, bool includeControls,
            CancellationToken token, WorldSurface surface = null)
        {
            var root = (Node)viewport;
            var embedded = LastModal(viewport);
            if (embedded != null)
            {
                root = embedded;
            }
            else if (surface == null && TopPanel(viewport) is { } top)
            {
                root = top;
            }
            var begin = viewport.GetVisibleRect();
            var camera = viewport.GetCamera2D();
            var pending = new Stack<(Node Node, int Child, Rect2 Clip)>();
            var next = root;
            var clip = begin;
            var found = false;
            while (next != null)
            {
                token.ThrowIfCancellationRequested();
                if (!probe.TryDiscover(canvas: true)) return found;
                if ((next == root || next is not Viewport) && Visible(next)
                    && (surface != null || !probe.InvokeProvider(next, area, token)))
                {
                    if (next is CanvasItem item && item != camera && item.SelfModulate.A > 0
                        && (includeControls || item is not Control))
                    {
                        var local = LocalBounds(item);
                        var rect = RaycastVisionScreenArea.TransformRect(item.GetGlobalTransformWithCanvas(), local);
                        if (surface == null) rect.Position += RaycastVisionProbe.WindowOffset(item);
                        if (Clip(rect, clip) is { } visible && area.TryHit(visible, out var distance, out var point))
                        {
                            var sortDistance = surface?.Distance ?? probe.CanvasDistance(distance);
                            var rank = !local.HasArea() && item is not Control && item.GetChildCount() > 0 ? 1 : 0;
                            probe.EstimateNode(item);
                            if (item is MultiMeshInstance2D { Multimesh: { } batch })
                                probe.EstimateInstances(item.GetInstanceId(), 0, RaycastVisionBatch.VisibleCount(batch));
                            probe.Enqueue(sortDistance, new Hit(probe, item, sortDistance, point, visible,
                                local.HasArea(), surface).Record, rank);
                            found = true;
                        }
                    }
                    if (next is Control { ClipContents: true } control)
                    {
                        var rectangle = RaycastVisionScreenArea.TransformRect(control.GetGlobalTransformWithCanvas(), new Rect2(Vector2.Zero, control.Size));
                        if (surface == null) rectangle.Position += RaycastVisionProbe.WindowOffset(control);
                        clip = clip.Intersection(rectangle);
                    }
                    if (clip.HasArea()) pending.Push((next, 0, clip));
                }

                next = null;
                while (pending.TryPop(out var parent))
                {
                    if (parent.Child >= parent.Node.GetChildCount()) continue;
                    // Topmost siblings are offered first for hits tied at the same distance.
                    next = parent.Node.GetChild(parent.Node.GetChildCount() - 1 - parent.Child);
                    clip = parent.Clip;
                    pending.Push((parent.Node, parent.Child + 1, parent.Clip));
                    break;
                }
            }
            return found;
        }

        internal static bool Visible(Node node) => node switch
        {
            RaycastVisionOverlay => false,
            Window window => window.Visible,
            CanvasLayer layer => layer.Visible,
            Node3D spatial => spatial.IsVisibleInTree(),
            CanvasItem item => item.IsVisibleInTree() && item.Modulate.A > 0,
            _ => true
        };

        internal static bool VisibleWithAncestors(Node node)
        {
            for (var ancestor = node; ancestor != null; ancestor = ancestor.GetParent())
                if (!Visible(ancestor)) return false;
            return true;
        }

        private static Rect2? Clip(Rect2 rectangle, Rect2 clip)
        {
            var start = rectangle.Position.Max(clip.Position);
            var end = rectangle.End.Min(clip.End);
            return start.X <= end.X && start.Y <= end.Y ? new Rect2(start, end - start) : null;
        }

        private static Rect2 LocalBounds(CanvasItem item) => item switch
        {
            Control control => new Rect2(Vector2.Zero, control.Size),
            Sprite2D { Texture: not null } sprite => sprite.GetRect(),
            AnimatedSprite2D animated => AnimatedBounds(animated),
            MultiMeshInstance2D { Multimesh: { } batch } => PlanarBounds(
                batch.CustomAabb.HasSurface() ? batch.CustomAabb : batch.GetAabb()),
            GpuParticles2D particles => particles.VisibilityRect,
            _ => default
        };

        private static Rect2 PlanarBounds(Aabb bounds) => new(new Vector2(bounds.Position.X, bounds.Position.Y),
            new Vector2(bounds.Size.X, bounds.Size.Y));

        private static Rect2 AnimatedBounds(AnimatedSprite2D node)
        {
            var texture = node.SpriteFrames?.GetFrameTexture(node.Animation, node.Frame);
            if (texture == null) return default;
            var size = texture.GetSize();
            return new Rect2(node.Centered ? node.Offset - size * .5f : node.Offset, size);
        }

        private static Window LastModal(Viewport viewport)
        {
            var windows = viewport.GetEmbeddedSubwindows();
            for (var index = windows.Count - 1; index >= 0; index--)
                if (windows[index] is { Visible: true, Exclusive: true } window) return window;
            return null;
        }

        private static Control TopPanel(Viewport viewport)
        {
            var host = UiHost.Instance;
            if (host == null || !host.IsInsideTree() || host.GetViewport() != viewport) return null;
            Control top = null;
            foreach (var entry in AppServices.Current.Ui.AllPanels)
                if (host.TryGetInstance(entry.Id, out var panel) && panel.IsVisibleInTree() && panel.Modulate.A > 0
                    && (top == null || panel.ZIndex > top.ZIndex || panel.ZIndex == top.ZIndex && panel.GetIndex() > top.GetIndex()))
                    top = panel;
            return top;
        }

        private static JsonObject Describe(CanvasItem item)
        {
            var details = new JsonObject();
            if (item is Control)
            {
                details["visible"] = true;
                details["disabled"] = item switch
                {
                    BaseButton button => button.Disabled,
                    LineEdit line => !line.Editable,
                    TextEdit editor => !editor.Editable,
                    Slider slider => !slider.Editable,
                    _ => false
                };
            }
            var text = item switch
            {
                Label label => label.Text,
                RichTextLabel rich => rich.GetParsedText(),
                Button caption => caption.Text,
                LineEdit line when !line.Secret => line.Text,
                TextEdit editor => editor.Text,
                _ => null
            };
            if (text != null) details["text"] = text.Length <= 200 ? text : text[..200];
            if (item is Sprite2D { Texture: { } texture }) details["texture"] = texture.ResourcePath;
            if (item is MultiMeshInstance2D { Multimesh: { } batch })
            {
                details["instance_count"] = batch.InstanceCount;
                details["visible_instance_count"] = RaycastVisionBatch.VisibleCount(batch);
            }
            return details;
        }

        internal sealed record WorldSurface(Node3D Node, float Distance, Vector3 Point);

        private sealed record Hit(RaycastVisionProbe Probe, CanvasItem Item, float Distance, Vector2 Point, Rect2 Rect,
            bool HasBounds, WorldSurface Surface)
        {
            internal void Record(CancellationToken token)
            {
                if (!Probe.TryVisit()) return;
                var details = Describe(Item);
                if (Surface != null)
                {
                    details["screen_rect"] = RaycastVisionProbe.Rect(Rect);
                    details["surface"] = Surface.Node.GetPath().ToString();
                    Probe.AddWorldHit(Item, Surface.Node, "world_ui", Distance, Surface.Point, details);
                }
                else Probe.AddCanvas(Item, Item is Control ? "screen_ui" : HasBounds ? "canvas_bounds" : "canvas_position",
                    Distance, Point, Rect, details);
            }
        }
    }
}
