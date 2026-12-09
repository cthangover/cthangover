namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Memory;

    /// <summary>Reads the shared managed heap and a page of metrics of the registered stores.</summary>
    public sealed class MemoryStatsCommand : ModDevelopmentCommand<MemoryStatsInput, MemoryStatsOutput>
    {
        /// <inheritdoc />
        public override string Name => "memory.stats";

        /// <inheritdoc />
        public override string Description => "Reads the shared managed heap and paged metrics of registered stores (optional mod, __core__ for kernel stores; offset; limit 1..100).";

        /// <inheritdoc />
        public override Task<MemoryStatsOutput> ExecuteAsync(MemoryStatsInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            var service = ModMemoryService.Shared;
            var (storages, total) = service.GetStatistics(input.Mod, input.Offset, input.Limit);
            var heap = service.ReadManagedHeap();
            return Task.FromResult(new MemoryStatsOutput
            {
                Mod = input.Mod,
                Coverage = "registered_stores",
                ManagedHeapProcess = new MemoryManagedHeap
                {
                    EstimatedBytes = heap.EstimatedManagedBytes, LastGcHeapBytes = heap.LastGcHeapBytes, LastGcCommittedBytes = heap.LastGcCommittedBytes,
                },
                Storages = storages.Select(storage => MemoryProjection.Fill(new MemoryStorage(), storage)).ToArray(),
                RegisteredCount = total,
                NextOffset = storages.Count < total - input.Offset ? input.Offset + storages.Count : null,
            });
        }
    }
}
