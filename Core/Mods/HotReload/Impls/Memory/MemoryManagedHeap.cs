namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    /// <summary>The shared managed heap of the process, sampled without forcing a collection.</summary>
    public sealed class MemoryManagedHeap
    {
        /// <summary><c>GC.GetTotalMemory(false)</c>.</summary>
        public long EstimatedBytes { get; init; }

        /// <summary>Heap size after the last collection; null before the first one.</summary>
        public long? LastGcHeapBytes { get; init; }

        /// <summary>Committed bytes after the last collection; null before the first one.</summary>
        public long? LastGcCommittedBytes { get; init; }
    }
}
