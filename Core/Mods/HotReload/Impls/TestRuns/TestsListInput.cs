namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>Arguments of <c>tests.list</c>.</summary>
    public sealed class TestsListInput
    {
        /// <summary>Suites (default) or retained runs.</summary>
        [Description("suites lists enabled suites (or one suite's cases); runs lists retained run summaries.")]
        public TestsListView View { get; init; } = TestsListView.Suites;

        /// <summary>With the suites view, discovers this suite's cases.</summary>
        [Description("Suite id whose cases to discover (suites view).")]
        public string Suite { get; init; }

        /// <summary>Case glob, or a substring of suite ids when no suite is given.</summary>
        [Description("Case glob with suite; otherwise a case-insensitive substring of suite ids.")]
        public string Filter { get; init; }

        /// <summary>Page start.</summary>
        [Range(0, int.MaxValue)]
        public int Offset { get; init; }

        /// <summary>Page size.</summary>
        [Range(1, 50)]
        public int Limit { get; init; } = 30;
    }
}
