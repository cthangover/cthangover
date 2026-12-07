namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using System.Threading;
    using Godot;

    /// <summary>Bounded fallback for authored meshes. Indexed batches are supplied by their owning mods.</summary>
    internal static class CameraCastVisuals
    {
        internal static void Collect(Node root, CameraCastProbe probe, CancellationToken token)
        {
            if (root == null) return;
            var parents = new Stack<(Node Node, int NextChild)>();
            var next = root;
            while (next != null)
            {
                token.ThrowIfCancellationRequested();
                if (!probe.TryDiscover()) return;
                if (!probe.IsClaimed(next) && next is not Viewport
                    && (next is not Node3D spatial || spatial.IsVisibleInTree()))
                {
                    if (next is GeometryInstance3D visual && (visual is MeshInstance3D { Mesh: not null }
                        or Label3D { Text.Length: > 0, Modulate.A: > 0 }
                        or Sprite3D { Texture: not null, Modulate.A: > 0 }) && probe.IsVisible(visual)
                        && probe.Volume.TryHit(visual.GlobalTransform * visual.GetAabb(), out var distance, out var point))
                        probe.Enqueue(distance, new Pending(probe, visual, distance, point).Record);
                    parents.Push((next, 0));
                }
                next = null;
                while (parents.TryPop(out var parent))
                {
                    if (parent.NextChild >= parent.Node.GetChildCount()) continue;
                    next = parent.Node.GetChild(parent.NextChild);
                    parents.Push((parent.Node, parent.NextChild + 1));
                    break;
                }
            }
        }

        private sealed record Pending(CameraCastProbe Probe, GeometryInstance3D Visual, float Distance, Vector3 Point)
        {
            internal void Record(CancellationToken token)
            {
                if (CameraCastWorldUi.Collect(Visual, Probe, token)) return;
                Probe.Visit();
                var top = (Visual.GlobalTransform * Visual.GetAabb()).End.Y;
                var labelAt = new Vector3(Point.X, top, Point.Z);
                if (Visual is Label3D label)
                {
                    Probe.Add(label, "world_ui", Distance, Point, new JsonObject
                    {
                        ["text"] = label.Text.Length > 200 ? label.Text[..200] : label.Text,
                        ["visible"] = true
                    }, labelAt);
                    return;
                }
                if (Visual is Sprite3D sprite)
                {
                    Probe.Add(sprite, sprite.Texture is ViewportTexture ? "world_ui" : "mesh_bounds", Distance, Point,
                        new JsonObject { ["texture"] = ResourceName(sprite.Texture) }, labelAt);
                    return;
                }
                var mesh = (MeshInstance3D)Visual;
                var geometry = mesh.Mesh;
                var material = geometry.GetSurfaceCount() > 0 ? mesh.GetActiveMaterial(0) : mesh.MaterialOverride;
                var isUi = material is BaseMaterial3D { AlbedoTexture: ViewportTexture };
                Probe.Add(mesh, isUi ? "world_ui" : "mesh_bounds", Distance, Point, new JsonObject
                {
                    ["model"] = ResourceName(geometry),
                    ["material"] = ResourceName(material),
                    ["albedo"] = material is BaseMaterial3D standard ? standard.AlbedoColor.ToHtml() : null
                }, labelAt);
            }
        }

        private static string ResourceName(Resource resource)
        {
            if (resource == null) return null;
            if (!string.IsNullOrEmpty(resource.ResourceName)) return resource.ResourceName;
            return string.IsNullOrEmpty(resource.ResourcePath) ? resource.GetType().Name : resource.ResourcePath;
        }
    }
}
