namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Testing;

    /// <summary>
    /// Reads a run's results without opening report files: outcome pages, the report table of contents, a selection
    /// of one entry, or column statistics computed in the game. The view is the input's discriminator, so each view
    /// validates exactly its own arguments and limits.
    /// </summary>
    public sealed class TestsResultsCommand : ModDevelopmentCommand<TestsResultsInput, TestsResultsOutput>
    {
        /// <inheritdoc />
        public override string Name => "tests.results";

        /// <inheritdoc />
        public override string Description => "Reads a run's outcome pages (view=outcomes, default), report table of contents (toc), one entry's rows (entry) or column statistics (aggregate).";

        /// <summary>A read-only observer of the active run.</summary>
        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTestRun;

        /// <inheritdoc />
        public override Task<TestsResultsOutput> ExecuteAsync(TestsResultsInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            DevelopmentControl.Ensure();
            var run = TestRunCommandSupport.RequireRun(input.RunId);
            TestRunCommandSupport.EnsureNotAcknowledged(run);
            TestsResultsOutput result = input switch
            {
                TestsOutcomesQuery outcomes => Outcomes(run, outcomes),
                TestsTocQuery toc => TableOfContents(run, toc),
                TestsEntryQuery entry => Entry(run, entry),
                TestsAggregateQuery aggregate => Aggregate(run, aggregate),
                _ => throw new ArgumentException("Unsupported test result view."),
            };
            return Task.FromResult(result);
        }

        private static TestsOutcomePage Outcomes(ModTestRun run, TestsOutcomesQuery query)
        {
            var matches = run.Ledger.SnapshotEntries()
                .Where(e => TestRunCommandSupport.Matches(e.TestName, query.Test) && (!query.FailedOnly || TestRunCommandSupport.IsFailure(e)))
                .ToArray();
            return new TestsOutcomePage
            {
                RunId = run.Id,
                Outcomes = matches.Skip(query.Offset).Take(query.Limit).Select(e => new TestsOutcome
                {
                    Suite = e.ModId, Test = e.TestName, Status = e.Status, DurationMs = e.DurationMs,
                    Message = TestRunCommandSupport.Clip(e.Message), LogLines = e.Log.Count,
                }).ToArray(),
                Total = matches.Length,
                Next = TestRunCommandSupport.Next(query.Offset, query.Limit, matches.Length),
            };
        }

        private static TestsTocPage TableOfContents(ModTestRun run, TestsTocQuery query)
        {
            var page = ModTestDataStore.Shared.List(run.Id, query.After, query.Limit, query.Test, query.Step, query.Name,
                    query.Kind, query.ViolationsOnly, query.Through)
                ?? new ModTestDataStore.Page(Array.Empty<ModTestDataStore.Entry>(), query.After, null, 0, 0, false, 0);
            if (query.FailedOnly)
            {
                var failures = run.Ledger.SnapshotEntries().Where(TestRunCommandSupport.IsFailure)
                    .Select(entry => (entry.ModId, entry.TestName)).ToHashSet();
                page = page with { Entries = page.Entries.Where(e => failures.Contains((e.Suite, e.Test))).ToArray() };
            }
            return TestsTocPage.From(page);
        }

        private static TestsEntrySelection Entry(ModTestRun run, TestsEntryQuery query)
        {
            TestRunCommandSupport.EnsureBelongs(run, query.Id);
            var selection = ModTestDataStore.Shared.Select(query.Id, query.Offset, query.Limit, query.Columns)
                ?? throw new ArgumentException($"Report entry {query.Id} is unknown or expired.");
            return TestsEntrySelection.From(selection);
        }

        private static TestsEntryStatistics Aggregate(ModTestRun run, TestsAggregateQuery query)
        {
            TestRunCommandSupport.EnsureBelongs(run, query.Id);
            var statistics = ModTestDataStore.Shared.Aggregate(query.Id, query.Column, query.Offset, query.Limit)
                ?? throw new ArgumentException($"Report entry {query.Id} is unknown, expired, or not a series or table.");
            return TestsEntryStatistics.From(statistics);
        }
    }
}
