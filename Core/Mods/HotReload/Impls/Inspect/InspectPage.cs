namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    /// <summary>One bounded page of an <c>inspect</c> listing.</summary>
    public abstract class InspectPage<TEntry> : InspectOutput
    {
        /// <summary>At most <c>limit</c> entries starting at <c>offset</c>.</summary>
        public TEntry[] Entries { get; init; }

        /// <summary>The offset of the next page, or null when this page is the last.</summary>
        public int? NextOffset { get; init; }

        /// <summary>True when a node search stopped at its scan limit before visiting the whole tree.</summary>
        public bool ScanTruncated { get; init; }
    }
}
