namespace Cthangover.Core.Mods.HotReload.Impls.Memory
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>Arguments of <c>memory.stats</c>.</summary>
    public sealed class MemoryStatsInput
    {
        /// <summary>Only stores of this owner.</summary>
        [RegularExpression(ModIdArgument.Pattern)]
        [Description("Only stores of this owner (case-insensitive); __core__ for kernel stores.")]
        public string Mod { get; init; }

        /// <summary>Page start.</summary>
        [Range(0, int.MaxValue)]
        public int Offset { get; init; }

        /// <summary>Page size.</summary>
        [Range(1, 100)]
        public int Limit { get; init; } = 20;
    }
}
