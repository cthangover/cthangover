namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    /// <summary><c>view=outcomes</c>: one page of case outcomes.</summary>
    public sealed class TestsOutcomePage : TestsResultsOutput
    {
        /// <summary>The run that was read.</summary>
        public string RunId { get; init; }

        /// <summary>Outcomes on this page.</summary>
        public TestsOutcome[] Outcomes { get; init; }

        /// <summary>Matching outcomes in total.</summary>
        public int Total { get; init; }

        /// <summary>Offset of the next page, or null on the last page.</summary>
        public int? Next { get; init; }
    }
}
