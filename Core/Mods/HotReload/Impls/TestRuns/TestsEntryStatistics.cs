namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using Cthangover.Core.Mods.Testing;

    /// <summary><c>view=aggregate</c>: finite numeric statistics of one column; null cells are excluded.</summary>
    public sealed class TestsEntryStatistics : TestsResultsOutput
    {
        /// <summary>The entry header.</summary>
        public ModTestDataStore.Entry Entry { get; init; }

        /// <summary>The aggregated column.</summary>
        public string Column { get; init; }

        /// <summary>Numeric cells counted.</summary>
        public int Count { get; init; }

        /// <summary>Minimum, or null without numeric cells.</summary>
        public double? Min { get; init; }

        /// <summary>Mean, or null without numeric cells.</summary>
        public double? Average { get; init; }

        /// <summary>95th percentile, or null without numeric cells.</summary>
        public double? P95 { get; init; }

        /// <summary>Maximum, or null without numeric cells.</summary>
        public double? Max { get; init; }

        /// <summary>Copies report store statistics.</summary>
        internal static TestsEntryStatistics From(ModTestDataStore.Statistics statistics) => new()
        {
            Entry = statistics.Entry, Column = statistics.Column, Count = statistics.Count,
            Min = statistics.Min, Average = statistics.Average, P95 = statistics.P95, Max = statistics.Max,
        };
    }
}
