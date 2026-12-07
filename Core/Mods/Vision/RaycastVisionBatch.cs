namespace Cthangover.Core.Mods.Vision
{
    using System;
    using System.Runtime.CompilerServices;
    using Godot;

    /// <summary>Lets a producer publish placement transforms already held in CPU memory.</summary>
    public static class RaycastVisionBatch
    {
        private const int SampleLimit = 16;

        private sealed record Snapshot(Transform3D[] Transforms, Aabb MeshBounds, Aabb BatchBounds);
        private static readonly ConditionalWeakTable<MultiMesh, Snapshot> snapshots = new();

        /// <summary>Publishes the producer's immutable array and bounds. Call again to replace the snapshot.
        /// The vision query never maps the renderer's instance buffer.</summary>
        public static void Publish(MultiMesh mesh, Transform3D[] transforms, Aabb meshBounds, Aabb batchBounds)
        {
            ArgumentNullException.ThrowIfNull(mesh);
            ArgumentNullException.ThrowIfNull(transforms);
            snapshots.Remove(mesh);
            snapshots.Add(mesh, new Snapshot(transforms, meshBounds, batchBounds));
        }

        internal static bool TryGet(MultiMesh mesh, out Transform3D[] transforms, out Aabb meshBounds, out Aabb batchBounds)
        {
            if (snapshots.TryGetValue(mesh, out var snapshot))
            {
                (transforms, meshBounds, batchBounds) = (snapshot.Transforms, snapshot.MeshBounds, snapshot.BatchBounds);
                return true;
            }
            (transforms, meshBounds, batchBounds) = (null, default, default);
            return false;
        }

        internal static int VisibleCount(MultiMesh mesh)
            => mesh.VisibleInstanceCount < 0 ? mesh.InstanceCount : Math.Min(mesh.VisibleInstanceCount, mesh.InstanceCount);

    }
}
