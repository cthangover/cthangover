namespace Cthangover.Core.Mods.Vision
{
    using System.Threading;

    /// <summary>Optional vision data discovered on visible scene nodes, scoped to the node's lifetime.</summary>
    public interface IRaycastVisionProvider
    {
        /// <summary>Queues additional results. ClaimSubtree replaces the owner's generic traversal.
        /// Screen area is absent for the 3D world pass.</summary>
        void CollectRaycastVision(RaycastVisionProbe probe, RaycastVisionScreenArea? area, CancellationToken token);

        /// <summary>Annotates owned 3D surfaces after centre-ray contacts become available.</summary>
        void DescribeRaycastVisionSurface(RaycastVisionProbe probe, CancellationToken token) { }
    }
}
