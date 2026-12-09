namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    /// <summary>Result of <c>memory.stats</c>.</summary>
    public sealed class MemoryStatsOutput
    {
        /// <summary>The owner filter as sent, or null for all owners.</summary>
        public string Mod { get; init; }

        /// <summary>Always <c>registered_stores</c>: only stores registered with the memory service are covered.</summary>
        public string Coverage { get; init; }

        /// <summary>The shared managed heap.</summary>
        public MemoryManagedHeap ManagedHeapProcess { get; init; }

        /// <summary>This page of stores.</summary>
        public MemoryStorage[] Storages { get; init; }

        /// <summary>Stores matching the filter.</summary>
        public int RegisteredCount { get; init; }

        /// <summary>Offset of the next page, or null.</summary>
        public int? NextOffset { get; init; }
    }
}
