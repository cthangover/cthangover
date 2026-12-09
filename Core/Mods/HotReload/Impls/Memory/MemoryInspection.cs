namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    /// <summary>
    /// One store's metrics and a page of its opted-in preview. <see cref="Entries"/> is null when the store does not
    /// publish a preview or failed to sample (then the reply has <c>ok:false</c> and <c>error</c> names the failure).
    /// </summary>
    public sealed class MemoryInspection : MemoryStorage
    {
        /// <summary>The preview page, or null without a preview.</summary>
        public MemoryPreviewRow[] Entries { get; set; }

        /// <summary>Offset of the next preview page, or null.</summary>
        public int? NextOffset { get; set; }

        /// <summary>True when the preview stopped at its 10000-entry window.</summary>
        public bool PreviewTruncated { get; set; }
    }
}
