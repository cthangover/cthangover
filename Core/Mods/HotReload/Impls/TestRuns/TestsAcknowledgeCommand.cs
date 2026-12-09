namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Testing;

    /// <summary>
    /// Releases a consumed run report and its attachments. A dedicated launch waiting with
    /// <c>--test-report-wait</c> treats the acknowledgement as the signal that the client is done.
    /// </summary>
    public sealed class TestsAcknowledgeCommand : ModDevelopmentCommand<TestsAcknowledgeInput, TestsAcknowledgeOutput>
    {
        /// <inheritdoc />
        public override string Name => "tests.results.ack";

        /// <inheritdoc />
        public override string Description => "Releases a consumed run report and its attachments; call only after reading what you need.";

        /// <inheritdoc />
        public override Task<TestsAcknowledgeOutput> ExecuteAsync(TestsAcknowledgeInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            DevelopmentControl.Ensure();
            var run = TestRunCommandSupport.RequireRun(input.RunId);
            ModTestRuns.Acknowledge(run);
            context.MarkChanged();
            return Task.FromResult(new TestsAcknowledgeOutput { RunId = run.Id, Acknowledged = true });
        }
    }
}
