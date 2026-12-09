namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary><c>view=aggregate</c>: min, average, p95 and max of one column, computed in the game.</summary>
    public sealed class TestsAggregateQuery : TestsResultsInput
    {
        /// <summary>The report entry id from the table of contents.</summary>
        [JsonRequired]
        [Range(1, long.MaxValue)]
        [Description("Report entry id from view=toc.")]
        public long Id { get; init; }

        /// <summary>The numeric column to aggregate.</summary>
        public string Column { get; init; }

        /// <summary>First row.</summary>
        [Range(0, int.MaxValue)]
        public int Offset { get; init; }

        /// <summary>Rows to include; all remaining rows when omitted.</summary>
        [Range(1, int.MaxValue)]
        public int? Limit { get; init; }
    }
}
