namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    /// <summary>Cache counters and budgets of a store that is a cache; each value is null when the store does not report it.</summary>
    public sealed class MemoryCacheMetrics
    {
        /// <summary>Lookup hits.</summary>
        public long? Hits { get; init; }

        /// <summary>Lookup misses.</summary>
        public long? Misses { get; init; }

        /// <summary>Evicted entries.</summary>
        public long? Evictions { get; init; }

        /// <summary>Payload budget in bytes.</summary>
        public long? BudgetBytes { get; init; }

        /// <summary>Entry count limit.</summary>
        public int? EntryLimit { get; init; }

        /// <summary>Native resource budget in bytes.</summary>
        public long? ResourceBudgetBytes { get; init; }
    }
}
