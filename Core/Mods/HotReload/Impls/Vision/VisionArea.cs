namespace Cthangover.Core.Mods.HotReload.Impls.Vision
{
    /// <summary>Screen area read by <c>vision.raycast</c> in 2D and for screen UI.</summary>
    public enum VisionArea
    {
        /// <summary>A single point.</summary>
        Point,

        /// <summary>A circle of <c>screen_radius</c>.</summary>
        Circle,

        /// <summary>A rectangle of <c>size</c>.</summary>
        Rect,

        /// <summary>The whole visible screen.</summary>
        Screen,
    }
}
