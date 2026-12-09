namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System;

    /// <summary>
    /// Progress and outcome counts of one retained run. While the run is active the counts come from its live
    /// ledger; afterwards from the terminal totals.
    /// </summary>
    public sealed class TestRunStatus : TestsStatusOutput
    {
        /// <summary>The run id used by the other <c>tests.*</c> commands.</summary>
        public string RunId { get; init; }

        /// <summary>How the run was started (live session or dedicated launch).</summary>
        public string Mode { get; init; }

        /// <summary>When the run was created.</summary>
        public DateTime CreatedUtc { get; init; }

        /// <summary><c>running</c>, <c>completed</c> or <c>acknowledged</c>.</summary>
        public string State { get; init; }

        /// <summary>The verdict; null while running.</summary>
        public bool? Success { get; init; }

        /// <summary>Run-level failure text, clipped to 1024 characters.</summary>
        public string Failure { get; init; }

        /// <summary>Passed cases so far.</summary>
        public int Passed { get; init; }

        /// <summary>Failed, timed-out or errored cases so far.</summary>
        public int Failed { get; init; }

        /// <summary>Skipped cases so far.</summary>
        public int Skipped { get; init; }

        /// <summary>Known remaining cases; null while suite discovery has not finished the plan.</summary>
        public int? Remaining { get; init; }

        /// <summary>The case executing now, or null.</summary>
        public TestRunProgress Current { get; init; }
    }
}
