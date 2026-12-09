namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Testing;

    /// <summary>
    /// Starts the LiveSafe cases of one suite in the running session, without the launcher test mode's global scene
    /// and registry reset. The run outlives the call; poll <c>tests.status</c>.
    /// </summary>
    public sealed class TestsRunCommand : ModDevelopmentCommand<TestsRunInput, TestsRunOutput>
    {
        /// <inheritdoc />
        public override string Name => "tests.run";

        /// <inheritdoc />
        public override string Description => "Starts the LiveSafe cases of a suite in this session and returns the run id; requires an operation_id UUID.";

        /// <inheritdoc />
        public override Task<TestsRunOutput> ExecuteAsync(TestsRunInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            DevelopmentControl.Ensure();
            if (context.OperationId == null || !Guid.TryParse(context.OperationId, out _))
                throw new ArgumentException("missing envelope field 'operation_id': starting a test run requires a UUID operation_id so a lost reply can be recovered with operation.status.");
            var run = ModTestEngine.StartLive(input.Suite, input.Filter, context.OperationId);
            context.MarkChanged();
            return Task.FromResult(new TestsRunOutput { RunId = run.Id, State = "running" });
        }
    }
}
