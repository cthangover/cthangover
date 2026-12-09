namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    /// <summary>One opted-in preview entry, each text bounded to 256 characters.</summary>
    public sealed class MemoryPreviewRow
    {
        /// <summary>Entry key.</summary>
        public string Key { get; init; }

        /// <summary>Entry value text, or null.</summary>
        public string Value { get; init; }
    }
}
