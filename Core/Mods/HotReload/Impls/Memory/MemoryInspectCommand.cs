namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Memory;

    /// <summary>
    /// Reads one registered store and a page of its opted-in contents. A missing store or a store that fails to
    /// sample answers <c>ok:false</c> with the typed result, so the caller still sees what was looked up.
    /// </summary>
    public sealed class MemoryInspectCommand : ModDevelopmentCommand<MemoryInspectInput, MemoryInspectOutput>
    {
        /// <inheritdoc />
        public override string Name => "memory.inspect";

        /// <inheritdoc />
        public override string Description => "Reads one store and its opted-in contents (mod, name, optional generation, preview offset 0..9999, limit 1..100); mod=__core__ for kernel stores.";

        /// <inheritdoc />
        public override Task<MemoryInspectOutput> ExecuteAsync(MemoryInspectInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            var result = ModMemoryService.Shared.Inspect(input.Mod, input.Name, input.Offset, input.Limit, input.Generation);
            if (result.Storage is not StorageSnapshot storage)
            {
                context.Succeeded = false;
                return Task.FromResult<MemoryInspectOutput>(new MemoryStorageMissing
                {
                    Mod = input.Mod, Name = input.Name,
                    Error = "Storage is not registered for this owner and generation. List the stores with memory.stats.",
                });
            }

            context.Succeeded = storage.Error == null;
            var response = MemoryProjection.Fill(new MemoryInspection(), storage);
            response.Entries = result.Entries?.Select(entry => new MemoryPreviewRow { Key = entry.Key, Value = entry.Value }).ToArray();
            response.NextOffset = result.NextOffset;
            response.PreviewTruncated = result.Truncated;
            return Task.FromResult<MemoryInspectOutput>(response);
        }
    }
}
