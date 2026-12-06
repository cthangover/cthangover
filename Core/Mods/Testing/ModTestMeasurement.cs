namespace Cthangover.Core.Mods.Testing
{
    using System;
    using System.Diagnostics;

    /// <summary>Lets a single diagnostic measurement publish evidence through the test report channel.</summary>
    public sealed class ModTestMeasurement : IDisposable
    {
        private readonly ModTestRun run;
        private readonly string suite;
        private readonly string name;
        private readonly Stopwatch time = Stopwatch.StartNew();

        private ModTestMeasurement(string suite, string name)
        {
            ModTestReports.CheckLabel(suite, nameof(suite));
            ModTestReports.CheckLabel(name, nameof(name));
            this.suite = suite;
            this.name = name;
            run = ModTestRuns.Start("measurement");
            run.KnownTests = 1;
            run.PlanComplete = true;
            Reports = ModTestDataStore.Shared.OpenCase(run.Id, suite, name);
        }

        /// <summary>Creates a measurement on the game thread while no test run is active.</summary>
        public static ModTestMeasurement Begin(string suite, string name) => new(suite, name);

        /// <summary>The ID accepted by tests.results and its attachment reader.</summary>
        public string RunId => run.Id;

        /// <summary>Publisher for this measurement's typed report data.</summary>
        public ModTestReports Reports { get; }

        /// <summary>Marks an entirely sampled measurement complete.</summary>
        public void Complete() => Finish(true);

        /// <summary>Releases the publisher, preserving any partial evidence already admitted.</summary>
        public void Dispose() => Finish(false);

        private void Finish(bool completed)
        {
            if (!run.Running) return;
            Reports.Dispose();
            var entry = new ModTestEntry
            {
                ModId = suite, TestName = name, DurationMs = time.Elapsed.TotalMilliseconds,
                Status = completed ? ModTestStatus.Passed : ModTestStatus.Error,
                Message = completed ? null : "The measurement ended before completion.",
            };
            run.Ledger.Add(entry);
            run.Ledger.AddSuite(new ModTestSuiteSummary
            {
                ModId = suite, Status = entry.Status, DurationMs = entry.DurationMs,
                Passed = completed ? 1 : 0, Errors = completed ? 0 : 1, Tests = new() { entry }
            });
            run.Complete(completed, entry.Message);
        }
    }
}
