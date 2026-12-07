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
                    if (next is MeshInstance3D { Mesh: not null } mesh && probe.IsVisible(mesh)
                        && probe.Volume.TryHit(mesh.GlobalTransform * mesh.GetAabb(), out var distance, out var point))
                        probe.Enqueue(distance, new Pending(probe, mesh, distance, point).Record);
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

        private sealed record Pending(CameraCastProbe Probe, MeshInstance3D Mesh, float Distance, Vector3 Point)
        {
            internal void Record(CancellationToken token)
            {
                Probe.Visit();
                var geometry = Mesh.Mesh;
                var material = geometry.GetSurfaceCount() > 0 ? Mesh.GetActiveMaterial(0) : Mesh.MaterialOverride;
                Probe.Add(Mesh, "mesh_bounds", Distance, Point, new JsonObject
                {
                    ["model"] = ResourceName(geometry),
                    ["material"] = ResourceName(material),
                    ["albedo"] = material is BaseMaterial3D standard ? standard.AlbedoColor.ToHtml() : null
                });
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
