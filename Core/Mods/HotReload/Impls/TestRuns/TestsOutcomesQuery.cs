namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary><c>view=outcomes</c>: one page of case outcomes.</summary>
    public sealed class TestsOutcomesQuery : TestsResultsInput
    {
        /// <summary>Only failed, timed-out or errored cases.</summary>
        public bool FailedOnly { get; init; }

        /// <summary>Case-insensitive substring of the case name.</summary>
        [Description("Case-insensitive substring of the case name.")]
        public string Test { get; init; }

        /// <summary>Page start.</summary>
        [Range(0, int.MaxValue)]
        public int Offset { get; init; }

        /// <summary>Page size.</summary>
        [Range(1, 50)]
        public int Limit { get; init; } = 30;
    }
}
