namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Testing;

    /// <summary>
    /// Lists enabled suites, discovers the cases of one suite (compiling its test assembly), or lists retained runs.
    /// Case discovery compiles and is therefore refused while a run is active; the other views are observers.
    /// </summary>
    public sealed class TestsListCommand : ModDevelopmentCommand<TestsListInput, TestsListOutput>
    {
        /// <inheritdoc />
        public override string Name => "tests.list";

        /// <inheritdoc />
        public override string Description => "Lists enabled suites, the cases of one suite with their live_safe declaration, or retained runs (view=runs).";

        /// <summary>A read-only observer of the active run.</summary>
        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTestRun;

        /// <inheritdoc />
        public override Task<TestsListOutput> ExecuteAsync(TestsListInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            DevelopmentControl.Ensure();
            if (input.View == TestsListView.Runs)
            {
                var runs = ModTestRuns.Snapshot().Reverse().Skip(input.Offset).Take(input.Limit).Select(TestRunCommandSupport.Status).ToArray();
                return Task.FromResult<TestsListOutput>(new TestsRunList { Runs = runs });
            }

            var modules = ModTestEngine.EligibleModules(input.Suite);
            if (input.Suite == null)
            {
                var ids = modules.Select(mod => mod.Id).Where(id => TestRunCommandSupport.Matches(id, input.Filter)).ToArray();
                return Task.FromResult<TestsListOutput>(new TestsSuitePage
                {
                    Suites = ids.Skip(input.Offset).Take(input.Limit).ToArray(),
                    Total = ids.Length,
                    Next = TestRunCommandSupport.Next(input.Offset, input.Limit, ids.Length),
                });
            }

            if (ModTestRuns.IsRunning)
                throw new InvalidOperationException("Cannot discover the cases of a suite while a test run is active; poll tests.status until it completes.");
            var selected = modules.SingleOrDefault()
                ?? throw new ArgumentException($"Unknown test suite '{input.Suite}'; send tests.list without suite to list enabled suites.");
            var assembly = ModTestEngine.CompileTestAssembly(selected, token)
                ?? throw new InvalidOperationException($"The test suite '{input.Suite}' did not compile; read the MODS_COMPILE errors with errors.pull.");
            var tests = ModTestDiscovery.Discover(assembly).Where(test => ModTestFilter.Matches(test.Name, input.Filter)).ToArray();
            return Task.FromResult<TestsListOutput>(new TestsCasePage
            {
                Suite = input.Suite,
                Tests = tests.Skip(input.Offset).Take(input.Limit)
                    .Select(test => new TestsCase { Name = test.Name, TimeoutSeconds = test.TimeoutSeconds, Skip = test.Skip, LiveSafe = test.LiveSafe })
                    .ToArray(),
                Total = tests.Length,
                Next = TestRunCommandSupport.Next(input.Offset, input.Limit, tests.Length),
            });
        }
    }
}
