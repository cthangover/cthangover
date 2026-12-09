namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    using System.Text.Json.Serialization;

    /// <summary>
    /// Metrics of one registered store. The metric fields are null when the store could not be sampled (see
    /// <see cref="Error"/>); <see cref="Error"/> and <see cref="Cache"/> are omitted when absent. It derives from
    /// <see cref="MemoryInspectOutput"/> only so that <see cref="MemoryInspection"/>, a form of that union, can extend it.
    /// </summary>
    public class MemoryStorage : MemoryInspectOutput
    {
        /// <summary>Owning mod id, or <c>__core__</c>.</summary>
        public string Mod { get; set; }

        /// <summary>Load generation of the owner.</summary>
        public long Generation { get; set; }

        /// <summary>Store name.</summary>
        public string Name { get; set; }

        /// <summary>Whether the store is a cache.</summary>
        public bool IsCache { get; set; }

        /// <summary>Sampling failure (exception type name); omitted when sampling succeeded.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string Error { get; set; }

        /// <summary>Entry count.</summary>
        public int? Count { get; set; }

        /// <summary>Capacity when the store reports it.</summary>
        public int? Capacity { get; set; }

        /// <summary>Estimated managed payload bytes.</summary>
        public long? EstimatedPayloadBytes { get; set; }

        /// <summary>Estimated native resource bytes.</summary>
        public long? EstimatedResourceBytes { get; set; }

        /// <summary>Cache metrics; omitted for stores that are not caches.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public MemoryCacheMetrics Cache { get; set; }
    }
}
