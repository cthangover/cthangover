namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Testing;

    /// <summary>Reports the state, outcome counts and current case of a run, or <c>idle</c> before the first run.</summary>
    public sealed class TestsStatusCommand : ModDevelopmentCommand<TestsStatusInput, TestsStatusOutput>
    {
        /// <inheritdoc />
        public override string Name => "tests.status";

        /// <inheritdoc />
        public override string Description => "Reads the state, outcome counts, current case and known remaining count of a run (latest by default).";

        /// <summary>A read-only observer of the active run.</summary>
        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTestRun;

        /// <inheritdoc />
        public override Task<TestsStatusOutput> ExecuteAsync(TestsStatusInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            DevelopmentControl.Ensure();
            if (input.RunId == null && ModTestRuns.Latest == null)
                return Task.FromResult<TestsStatusOutput>(new TestsIdleStatus());
            return Task.FromResult<TestsStatusOutput>(TestRunCommandSupport.Status(TestRunCommandSupport.RequireRun(input.RunId)));
        }
    }
}
