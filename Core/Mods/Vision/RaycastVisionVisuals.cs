namespace Cthangover.Core.Mods.Vision
{
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using System.Threading;
    using Godot;

    /// <summary>Fallback for every visible 3D node in the active viewport.</summary>
    internal static class RaycastVisionVisuals
    {
        internal static void Collect(Viewport viewport, RaycastVisionProbe probe, CancellationToken token)
        {
            var parents = new Stack<(Node Node, int NextChild)>();
            Node next = viewport;
            while (next != null)
            {
                token.ThrowIfCancellationRequested();
                if (!probe.TryDiscover()) return;
                if ((next == viewport || next is not Viewport) && !probe.IsCameraOwned(next)
                    && RaycastVisionScreen.Visible(next) && !probe.InvokeProvider(next, null, token))
                {
                    if (next is Node3D spatial && spatial != probe.Camera) Offer(spatial, probe);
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

        private static void Offer(Node3D node, RaycastVisionProbe probe)
        {
            var visual = node as VisualInstance3D;
            if (visual != null && (visual.Layers & probe.Camera.CullMask) == 0) return;
            var batch = node as MultiMeshInstance3D;
            var local = batch?.Multimesh is { } data && data.CustomAabb.HasSurface()
                ? data.CustomAabb : visual?.GetAabb() ?? default;
            var world = node.GlobalTransform * local;
            if (node is SpriteBase3D { Modulate.A: <= 0 } or Label3D { Modulate.A: <= 0 }) return;

            var hasBounds = local.IsFinite() && world.IsFinite() && local.HasSurface();
            if (!hasBounds) world = new Aabb(node.GlobalPosition, Vector3.Zero);
            if (visual is GeometryInstance3D geometry && !probe.IsVisible(geometry, world)) return;
            if (!world.IsFinite()) return;
            if (batch?.Multimesh is { Mesh: not null } instances)
            {
                if (!probe.Volume.TryHit(world, out var lowerBound, out _)) return;
                probe.EstimateInstances(node.GetInstanceId(), 0, RaycastVisionBatch.VisibleCount(instances));
                probe.Enqueue(lowerBound, new BatchCandidate(probe, batch, instances).Record);
                return;
            }
            if (!probe.Volume.TryHitInstance(hasBounds ? local : default, node.GlobalTransform, out var distance, out var point))
                return;
            probe.EstimateNode(node);
            var rank = !hasBounds && node.GetChildCount() > 0 ? 1 : 0;
            probe.Enqueue(distance, new Pending(probe, node, hasBounds, distance, point).Record, rank);
        }

        private sealed record Pending(RaycastVisionProbe Probe, Node3D Node, bool HasBounds,
            float Distance, Vector3 Point)
        {
            internal void Record(CancellationToken token)
            {
                if (Node is GeometryInstance3D geometry && RaycastVisionWorldUi.Collect(geometry, Probe, token)) return;
                if (!Probe.TryVisit()) return;
                var source = HasBounds ? "visual_bounds" : "node_position";
                var details = new JsonObject();
                switch (Node)
                {
                    case Label3D label:
                        details["text"] = label.Text.Length > 200 ? label.Text[..200] : label.Text;
                        details["visible"] = true;
                        source = "world_ui";
                        break;
                    case Sprite3D sprite:
                        details["texture"] = ResourceName(sprite.Texture);
                        if (sprite.Texture is ViewportTexture) source = "world_ui";
                        break;
                    case MeshInstance3D { Mesh: { } mesh } instance:
                        var material = mesh.GetSurfaceCount() > 0 ? instance.GetActiveMaterial(0) : instance.MaterialOverride;
                        DescribeMesh(details, mesh, material);
                        if (material is BaseMaterial3D { AlbedoTexture: ViewportTexture }) source = "world_ui";
                        break;
                }
                details["camera_distance"] = Probe.Volume.Origin.DistanceTo(Point);
                Probe.Add(Node, source, Distance, Point, details);
            }
        }

        private sealed record BatchCandidate(RaycastVisionProbe Probe, MultiMeshInstance3D Node, MultiMesh Batch)
        {
            private const int SampleLimit = 16;

            internal void Record(CancellationToken token)
            {
                var count = RaycastVisionBatch.VisibleCount(Batch);
                var limit = System.Math.Min(SampleLimit, count);
                var sampled = 0;
                var mesh = Batch.Mesh;
                var bounds = mesh.GetAabb();
                var world = Node.GlobalTransform;
                var hits = new List<(int Index, float Distance, Vector3 Point)>(limit);
                for (; sampled < limit && Probe.TryVisit(); sampled++)
                {
                    token.ThrowIfCancellationRequested();
                    var index = (int)((long)sampled * count / limit);
                    var placement = world * Batch.GetInstanceTransform(index);
                    if (Probe.Volume.TryHitInstance(bounds, placement, out var distance, out var point))
                        hits.Add((index, distance, point));
                }
                if (hits.Count == 0) return;
                hits.Sort(static (a, b) => a.Distance == b.Distance ? a.Index.CompareTo(b.Index) : a.Distance.CompareTo(b.Distance));
                var nearest = new JsonArray();
                foreach (var (index, distance, point) in hits)
                    nearest.Add(new JsonObject { ["index"] = index, ["distance"] = distance, ["point"] = RaycastVisionProbe.Vector(point) });
                var first = hits[0];
                var details = new JsonObject
                {
                    ["instance_count"] = Batch.InstanceCount,
                    ["visible_instance_count"] = count,
                    ["instances_sampled"] = sampled,
                    ["instance_sample_partial"] = sampled < count,
                    ["nearest_instances"] = nearest,
                    ["instance"] = first.Index
                };
                var meshMaterial = mesh.GetSurfaceCount() > 0 ? mesh.SurfaceGetMaterial(0) : null;
                DescribeMesh(details, mesh, Node.MaterialOverride ?? meshMaterial);
                Probe.Add(Node, "batch_instance", first.Distance, first.Point, details);
            }
        }

        private static void DescribeMesh(JsonObject details, Mesh mesh, Material material)
        {
            details["model"] = ResourceName(mesh);
            details["material"] = ResourceName(material);
            if (material is BaseMaterial3D standard) details["albedo"] = standard.AlbedoColor.ToHtml();
        }

        private static string ResourceName(Resource resource)
        {
            if (resource == null) return null;
            if (!string.IsNullOrEmpty(resource.ResourceName)) return resource.ResourceName;
            return string.IsNullOrEmpty(resource.ResourcePath) ? resource.GetType().Name : resource.ResourcePath;
        }
    }
}
