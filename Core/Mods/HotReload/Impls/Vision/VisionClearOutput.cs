namespace Cthangover.Core.Mods.HotReload.Impls.Vision
{
    /// <summary>Result of <c>vision.clear</c>.</summary>
    public sealed class VisionClearOutput
    {
        /// <summary>True when labels were shown and are now removed.</summary>
        public bool Cleared { get; init; }
    }
}
