namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary><c>view=entry</c>: selected rows and columns of one report entry.</summary>
    public sealed class TestsEntryQuery : TestsResultsInput
    {
        /// <summary>The report entry id from the table of contents.</summary>
        [JsonRequired]
        [Range(1, long.MaxValue)]
        [Description("Report entry id from view=toc.")]
        public long Id { get; init; }

        /// <summary>First row.</summary>
        [Range(0, int.MaxValue)]
        public int Offset { get; init; }

        /// <summary>Rows to return.</summary>
        [Range(1, 128)]
        public int Limit { get; init; } = 64;

        /// <summary>Columns to return; all when omitted.</summary>
        public string[] Columns { get; init; }
    }
}
