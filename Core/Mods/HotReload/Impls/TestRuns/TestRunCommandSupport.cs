namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System;
    using System.Linq;
    using Cthangover.Core.Mods.Testing;

    /// <summary>
    /// Guards, lookups and small formatting rules shared by the <c>tests.*</c> commands. It holds no command logic:
    /// each command keeps its own behaviour, this class only keeps the checks and projections they must agree on
    /// (run lookup, the run status shape, paging and clipping).
    /// </summary>
    internal static class TestRunCommandSupport
    {
        private const int ClipLength = 1024;

        /// <summary>The run with <paramref name="runId"/>, or the latest run when it is null; refuses when none matches.</summary>
        internal static ModTestRun RequireRun(string runId)
        {
            var run = ModTestRuns.Find(runId);
            if (run != null)
                return run;
            throw new ArgumentException(runId == null
                ? "No test run exists in this process yet; start one with tests.run."
                : $"Unknown test run '{runId}'. The runner keeps the latest runs only; send {{\"command\":\"tests.list\",\"view\":\"runs\"}} to list them.");
        }

        /// <summary>Refuses to read a run whose report was acknowledged and released.</summary>
        internal static void EnsureNotAcknowledged(ModTestRun run)
        {
            if (run.Acknowledged.IsCompleted)
                throw new InvalidOperationException($"The report of test run '{run.Id}' was acknowledged and released; its results can no longer be read.");
        }

        /// <summary>Refuses a report entry that does not belong to <paramref name="run"/>.</summary>
        internal static void EnsureBelongs(ModTestRun run, long id)
        {
            var page = ModTestDataStore.Shared.List(run.Id, id - 1, 1, throughId: id);
            if (page?.Entries.Length != 1)
                throw new ArgumentException($"Unknown test report entry {id} in run '{run.Id}'; read entry ids from tests.results with view=toc.");
        }

        /// <summary>The status projection shared by <c>tests.status</c> and the run list of <c>tests.list</c>.</summary>
        internal static TestRunStatus Status(ModTestRun run)
        {
            var latest = run.Running && run == ModTestRuns.Latest ? ModTestProgress.Current : null;
            var entries = run.Running ? run.Ledger.SnapshotEntries() : null;
            var passed = entries?.Count(e => e.Status == ModTestStatus.Passed) ?? run.TerminalTotals.Passed;
            var failed = entries?.Count(IsFailure) ?? run.TerminalTotals.Failed;
            var skipped = entries?.Count(e => e.Status == ModTestStatus.Skipped) ?? run.TerminalTotals.Skipped;
            return new TestRunStatus
            {
                RunId = run.Id,
                Mode = run.Mode,
                CreatedUtc = run.CreatedUtc,
                State = run.Running ? "running" : run.Acknowledged.IsCompleted ? "acknowledged" : "completed",
                Success = run.Running ? null : run.Success,
                Failure = Clip(run.Failure),
                Passed = passed,
                Failed = failed,
                Skipped = skipped,
                Remaining = !run.Running ? 0 : run.PlanComplete ? Math.Max(0, run.KnownTests - passed - failed - skipped) : null,
                Current = latest == null ? null : new TestRunProgress
                {
                    Suite = latest.ModId, Test = latest.TestId, Index = latest.Index, Total = latest.Total, CaseSeconds = latest.CaseSeconds,
                },
            };
        }

        internal static bool IsFailure(ModTestEntry entry) => entry.Status is ModTestStatus.Failed or ModTestStatus.Timeout or ModTestStatus.Error;

        internal static bool Matches(string value, string filter) => filter == null || value.Contains(filter, StringComparison.OrdinalIgnoreCase);

        internal static string Clip(string value) => value?.Length > ClipLength ? value[..ClipLength] : value;

        internal static int? Next(int offset, int limit, int total) => offset < total && total - offset > limit ? offset + limit : null;
    }
}
