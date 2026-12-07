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
            // Game geometry and its providers usually live under the current scene. Run those before autoload HUDs.
            var scene = viewport.GetTree().CurrentScene;
            if (scene != null && scene.GetParent() == viewport)
                Walk(scene, null, probe, token);
            else scene = null;
            Walk(viewport, scene, probe, token);
        }

        private static void Walk(Node root, Node skip, RaycastVisionProbe probe, CancellationToken token)
        {
            var parents = new Stack<(Node Node, int NextChild)>();
            var next = root;
            while (next != null)
            {
                token.ThrowIfCancellationRequested();
                if (!probe.TryDiscover()) return;
                if (next != skip && (next == root || next is not Viewport) && !probe.IsCameraOwned(next)
                    && RaycastVisionScreen.Visible(next))
                {
                    if (probe.InvokeProvider(next, null, token))
                    {
                        // A claimed spatial index often contains the closest objects. Give its queued work
                        // a bounded turn before spending the rest of the deadline on scene discovery.
                        probe.Run(token, stepLimit: 256);
                    }
                    else
                    {
                        if (next is Node3D spatial) Offer(spatial, probe);
                        parents.Push((next, 0));
                    }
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
            if (node is SpriteBase3D { Modulate.A: <= 0 } or Label3D { Modulate.A: <= 0 }) return;
            var transform = node.GlobalTransform;
            if (node is MultiMeshInstance3D { Multimesh: { } batch } group)
            {
                // Both GetAabb and GetInstanceTransform can make the renderer read back a cold batch.
                var hasSnapshot = RaycastVisionBatch.TryGet(batch, out var transforms, out var meshBounds, out var batchBounds);
                var localBounds = hasSnapshot ? batchBounds : batch.CustomAabb;
                var groupBounds = transform * localBounds;
                if (!probe.IsVisible(group, groupBounds) || !probe.Volume.TryBounds(groupBounds, out var lowerBound))
                    return;

                var count = RaycastVisionBatch.VisibleCount(batch);
                probe.EstimateInstances(group.GetInstanceId(), 0, count);
                if (hasSnapshot)
                {
                    var centre = probe.Volume.Radius > 0 && probe.CentreVolume.TryHit(groupBounds, out _, out _);
                    probe.Enqueue(lowerBound, new BatchCandidate(probe, group, transforms, meshBounds, transform,
                        System.Math.Min(count, transforms.Length)).Record, centre);
                }
                else probe.MarkUnindexedBatch();
                return;
            }

            var local = node is CollisionShape3D { Disabled: false } shape
                ? CollisionBounds(shape.Shape) : visual?.GetAabb() ?? default;
            var world = transform * local;
            var hasBounds = local.IsFinite() && world.IsFinite() && local.HasSurface();
            if (!hasBounds) world = new Aabb(node.GlobalPosition, Vector3.Zero);
            if (visual is GeometryInstance3D geometry && !probe.IsVisible(geometry, world)) return;
            if (!world.IsFinite() || !probe.Volume.TryBounds(world, out var lower)) return;
            probe.EstimateNode(node);
            var rank = !hasBounds && node.GetChildCount() > 0 ? 1 : 0;
            var onCentre = probe.Volume.Radius > 0 && probe.CentreVolume.TryHit(world, out _, out _);
            probe.Enqueue(lower, new Pending(probe, node, hasBounds ? local : default, transform).Record, rank, onCentre);
        }

        private static Aabb CollisionBounds(Shape3D shape)
        {
            var size = shape switch
            {
                BoxShape3D box => box.Size,
                SphereShape3D sphere => Vector3.One * (2 * sphere.Radius),
                CylinderShape3D cylinder => new Vector3(2 * cylinder.Radius, cylinder.Height, 2 * cylinder.Radius),
                CapsuleShape3D capsule => new Vector3(2 * capsule.Radius, capsule.Height, 2 * capsule.Radius),
                _ => Vector3.Zero
            };
            return new Aabb(-size * .5f, size);
        }

        private sealed record Pending(RaycastVisionProbe Probe, Node3D Node, Aabb Bounds, Transform3D Transform)
        {
            internal void Record(CancellationToken token)
            {
                if (!Probe.TryVisit() || !Probe.Volume.TryHitInstance(Bounds, Transform, out var distance, out var point))
                    return;
                if (Node is GeometryInstance3D geometry && RaycastVisionWorldUi.Collect(geometry, Probe, token)) return;
                var source = !Bounds.HasSurface() ? "node_position" : Node is CollisionShape3D ? "collision_bounds" : "visual_bounds";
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
                details["camera_distance"] = Probe.Volume.Origin.DistanceTo(point);
                float? centreDistance = Probe.Volume.Radius > 0 && Probe.CentreVolume.TryHitInstance(Bounds, Transform, out var centre, out _)
                    ? centre : null;
                Probe.Add(Node, source, distance, point, details, centreDistance);
            }
        }

        private sealed record BatchCandidate(RaycastVisionProbe Probe, MultiMeshInstance3D Node, Transform3D[] Transforms,
            Aabb MeshBounds, Transform3D World, int Count)
        {
            private const int SampleLimit = 64;

            internal void Record(CancellationToken token)
            {
                var limit = System.Math.Min(SampleLimit, Count);
                for (var sampled = 0; sampled < limit && Probe.TryVisit(); sampled++)
                {
                    var index = (int)((long)sampled * Count / limit);
                    var placement = World * Transforms[index];
                    if (!Probe.Volume.TryHitInstance(MeshBounds, placement, out var distance, out var point)) continue;
                    float? centreDistance = Probe.Volume.Radius > 0
                        && Probe.CentreVolume.TryHitInstance(MeshBounds, placement, out var centre, out _) ? centre : null;
                    Probe.Add(Node, "batch_instance", distance, point, new JsonObject
                    {
                        ["label"] = $"{Node.Name}#{index}", ["instance"] = index, ["visible_instance_count"] = Count
                    }, centreDistance);
                }
                if (limit < Count) Probe.MarkUnindexedBatch();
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
