namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>memory.inspect</c>.</summary>
    public sealed class MemoryInspectInput
    {
        /// <summary>Owner of the store.</summary>
        [JsonRequired]
        [RegularExpression(ModIdArgument.Pattern)]
        [Description("Owner of the store (case-insensitive); __core__ for kernel stores.")]
        public string Mod { get; init; }

        /// <summary>Store name.</summary>
        [JsonRequired]
        [MinLength(1)]
        [Description("Store name as listed by memory.stats.")]
        public string Name { get; init; }

        /// <summary>Owner load generation.</summary>
        [Range(0, long.MaxValue)]
        [Description("Owner load generation from memory.stats; required when several loads own a store of that name.")]
        public long? Generation { get; init; }

        /// <summary>Preview page start.</summary>
        [Range(0, 9999)]
        [Description("Preview page start within the first 10000 entries.")]
        public int Offset { get; init; }

        /// <summary>Preview page size.</summary>
        [Range(1, 100)]
        public int Limit { get; init; } = 20;
    }
}
