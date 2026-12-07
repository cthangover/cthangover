namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using System.Threading;
    using Cthangover.Core.Bootstrap;
    using Cthangover.Core.UI;
    using Godot;

    /// <summary>Reads screen-space canvas geometry and visible UI in the selected area.</summary>
    internal static class CameraCastScreen
    {
        internal static CameraCastScreenArea ReadArea(Viewport viewport, JsonObject request)
        {
            var screen = viewport.GetVisibleRect();
            var centre = (request["at"]?.GetValue<string>() ?? "center") switch
            {
                "center" => screen.GetCenter(),
                "cursor" => viewport.GetMousePosition(),
                _ => throw new ArgumentException("at must be center or cursor.")
            };
            var shape = request["area"]?.GetValue<string>() ?? "point";
            if (shape == "screen") return new CameraCastScreenArea(centre, screen);
            if (shape == "point") return new CameraCastScreenArea(centre, new Rect2(centre, Vector2.Zero));
            if (shape == "circle")
            {
                var radius = Size(request["screen_radius"], 32);
                return new CameraCastScreenArea(centre, new Rect2(centre - Vector2.One * radius, Vector2.One * (2 * radius)), radius);
            }
            if (shape == "rect" && request["size"] is JsonArray { Count: 2 } sides)
            {
                var size = new Vector2(Size(sides[0]), Size(sides[1]));
                return new CameraCastScreenArea(centre, new Rect2(centre - size * .5f, size));
            }
            throw new ArgumentException("area must be point, circle, rect (with size [width,height]), or screen.");
        }

        private static float Size(JsonNode input, float fallback = 128)
        {
            var value = input?.GetValue<float>() ?? fallback;
            return float.IsFinite(value) && value is >= 1 and <= 4096
                ? value : throw new ArgumentException("Canvas sizes must be from 1 to 4096 logical pixels.");
        }

        internal static bool Collect(Viewport viewport, CameraCastScreenArea area, CameraCastProbe probe, bool includeWorld,
            CancellationToken token, WorldSurface surface = null)
        {
            var root = (Node)viewport;
            var embedded = LastModal(viewport);
            if (embedded != null)
            {
                root = embedded;
                includeWorld = false;
            }
            else if (surface == null && TopPanel(viewport) is { } top)
            {
                root = top;
                includeWorld = false;
            }
            var begin = viewport.GetVisibleRect();
            var pending = new Stack<(Node Node, int Child, Rect2 Clip)>();
            var next = root;
            var clip = begin;
            var found = false;
            while (next != null)
            {
                token.ThrowIfCancellationRequested();
                if (!probe.TryDiscover()) return found;
                if (!probe.IsClaimed(next) && Visible(next)
                    && (next == root || next is not Viewport) && next is not Node3D)
                {
                    if (includeWorld && next is ICameraCastProvider provider)
                        provider.CollectCameraCast2D(probe, area, token);
                    if (next is CanvasItem item && item.SelfModulate.A > 0
                        && LocalBounds(item, includeWorld) is { } local)
                    {
                        var rect = CameraCastScreenArea.TransformRect(item.GetGlobalTransformWithCanvas(), local);
                        if (surface == null) rect.Position += CameraCastProbe.WindowOffset(item);
                        var visible = rect.Intersection(clip);
                        if (visible.HasArea() && area.TryHit(visible, out var distance, out var point))
                        {
                            var sortDistance = surface?.Distance ?? (probe.Camera != null ? 0 : distance);
                            probe.Enqueue(sortDistance, new Hit(probe, item, sortDistance, point, visible, surface).Record);
                            found = true;
                        }
                    }
                    if (next is Control { ClipContents: true } control)
                    {
                        var rectangle = CameraCastScreenArea.TransformRect(control.GetGlobalTransformWithCanvas(), new Rect2(Vector2.Zero, control.Size));
                        if (surface == null) rectangle.Position += CameraCastProbe.WindowOffset(control);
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
            CameraCastOverlay => false,
            Window window => window.Visible,
            CanvasLayer layer => layer.Visible,
            CanvasItem item => item.IsVisibleInTree() && item.Modulate.A > 0,
            _ => true
        };

        private static Rect2? LocalBounds(CanvasItem item, bool includeWorld) => item switch
        {
            Label { Text.Length: > 0 } label => new Rect2(Vector2.Zero, label.Size),
            RichTextLabel { Text.Length: > 0 } label => new Rect2(Vector2.Zero, label.Size),
            BaseButton button => new Rect2(Vector2.Zero, button.Size),
            LineEdit line => new Rect2(Vector2.Zero, line.Size),
            TextEdit editor => new Rect2(Vector2.Zero, editor.Size),
            TextureRect { Texture: not null } image => new Rect2(Vector2.Zero, image.Size),
            ColorRect { Color.A: > 0 } rectangle => new Rect2(Vector2.Zero, rectangle.Size),
            PanelContainer panel => new Rect2(Vector2.Zero, panel.Size),
            Panel panel => new Rect2(Vector2.Zero, panel.Size),
            Godot.Range range => new Rect2(Vector2.Zero, range.Size),
            Sprite2D { Texture: not null } sprite when includeWorld => sprite.GetRect(),
            AnimatedSprite2D animated when includeWorld => AnimatedBounds(animated),
            _ => null
        };

        private static Rect2? AnimatedBounds(AnimatedSprite2D node)
        {
            var texture = node.SpriteFrames?.GetFrameTexture(node.Animation, node.Frame);
            if (texture == null) return null;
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
            if (item is Sprite2D sprite) details["texture"] = sprite.Texture.ResourcePath;
            return details;
        }

        internal sealed record WorldSurface(Node3D Node, float Distance, Vector3 Point);

        private sealed record Hit(CameraCastProbe Probe, CanvasItem Item, float Distance, Vector2 Point, Rect2 Rect,
            WorldSurface Surface)
        {
            internal void Record(CancellationToken token)
            {
                Probe.Visit();
                var details = Describe(Item);
                if (Surface != null)
                {
                    details["screen_rect"] = CameraCastProbe.Rect(Rect);
                    details["surface"] = Surface.Node.GetPath().ToString();
                    Probe.AddWorldHit(Item, Surface.Node, "world_ui", Distance, Surface.Point, details);
                }
                else Probe.AddCanvas(Item, Item is Control ? "screen_ui" : "canvas_bounds", Distance, Point, Rect, details);
            }
        }
    }
}
