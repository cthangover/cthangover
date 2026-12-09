namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    /// <summary>One registered texture or shader lookup.</summary>
    public sealed class InspectResourceEntry
    {
        /// <summary>Resource key.</summary>
        public string Key { get; init; }

        /// <summary><c>texture</c> or <c>shader</c>.</summary>
        public string Kind { get; init; }

        /// <summary>Providing mod.</summary>
        public string Mod { get; init; }

        /// <summary>Full source path.</summary>
        public string Path { get; init; }

        /// <summary>Whether the resolved resource is cached now.</summary>
        public bool Cached { get; init; }
    }
}
