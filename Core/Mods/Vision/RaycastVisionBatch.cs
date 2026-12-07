namespace Cthangover.Core.Mods.Vision
{
    using System;
    using Godot;

    /// <summary>Reads the effective visible count of an unindexed batch.</summary>
    internal static class RaycastVisionBatch
    {
        private const int SampleLimit = 16;

        internal static int VisibleCount(MultiMesh mesh)
            => mesh.VisibleInstanceCount < 0 ? mesh.InstanceCount : Math.Min(mesh.VisibleInstanceCount, mesh.InstanceCount);

    }
}
