namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary><c>view=toc</c>: report entry headers (summaries and attachment ids) without content.</summary>
    public sealed class TestsTocQuery : TestsResultsInput
    {
        /// <summary>Entry cursor: list entries after this id.</summary>
        [Range(0, long.MaxValue)]
        [Description("List entries after this id; continue with the returned next.")]
        public long After { get; init; }

        /// <summary>Snapshot limit returned as through_id by the first page.</summary>
        [Range(0, long.MaxValue)]
        [Description("Snapshot limit; pass the through_id of the first page.")]
        public long? Through { get; init; }

        /// <summary>Page size.</summary>
        [Range(1, 50)]
        public int Limit { get; init; } = 30;

        /// <summary>Case name filter.</summary>
        public string Test { get; init; }

        /// <summary>Step filter.</summary>
        public string Step { get; init; }

        /// <summary>Entry name filter.</summary>
        public string Name { get; init; }

        /// <summary>Entry kind filter (e.g. metric, table, attachment).</summary>
        public string Kind { get; init; }

        /// <summary>Only metrics outside their declared bounds.</summary>
        public bool ViolationsOnly { get; init; }

        /// <summary>Only entries of failed cases.</summary>
        public bool FailedOnly { get; init; }
    }
}
