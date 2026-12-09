namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    using Cthangover.Core.Mods.Memory;

    /// <summary>Projects memory-service snapshots into the reply shapes of <c>memory.*</c>; no command logic.</summary>
    internal static class MemoryProjection
    {
        /// <summary>Fills <paramref name="target"/> with the metrics of <paramref name="storage"/> and returns it.</summary>
        internal static T Fill<T>(T target, StorageSnapshot storage) where T : MemoryStorage
        {
            target.Mod = storage.ModId;
            target.Generation = storage.Generation;
            target.Name = storage.Name;
            target.IsCache = storage.IsCache;
            target.Error = storage.Error;
            if (storage.Metrics is not StorageMetrics metrics)
                return target;

            target.Count = metrics.Count;
            target.Capacity = metrics.Capacity;
            target.EstimatedPayloadBytes = metrics.EstimatedPayloadBytes;
            target.EstimatedResourceBytes = metrics.EstimatedResourceBytes;
            if (metrics.Cache is CacheMetrics cache)
            {
                target.Cache = new MemoryCacheMetrics
                {
                    Hits = cache.Hits, Misses = cache.Misses, Evictions = cache.Evictions, BudgetBytes = cache.BudgetBytes,
                    EntryLimit = cache.EntryLimit, ResourceBudgetBytes = cache.ResourceBudgetBytes,
                };
            }
            return target;
        }
    }
}
