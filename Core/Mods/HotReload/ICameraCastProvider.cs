namespace Cthangover.Core.Mods.HotReload
{
    using System.Threading;

    /// <summary>Lets a registered development strategy report its published geometry and surface data for raycast vision.</summary>
    public interface ICameraCastProvider
    {
        /// <summary>Reads live geometry on the game thread. The provider may claim its subtree to replace the generic mesh scan.</summary>
        void CollectCameraCast(CameraCastProbe probe, CancellationToken token) { }

        /// <summary>Annotates an owned surface found by the centre ray after traversal completes.</summary>
        void DescribeCameraCastTerrain(CameraCastProbe probe, CancellationToken token) { }

        /// <summary>Queues published canvas instances within a screen-space area using the same query limits.</summary>
        void CollectCameraCast2D(CameraCastProbe probe, CameraCastScreenArea area, CancellationToken token) { }
    }
}
