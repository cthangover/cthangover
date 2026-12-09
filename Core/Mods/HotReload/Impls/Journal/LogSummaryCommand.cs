namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Utils;

    /// <summary>
    /// Summarizes one bounded journal interval: counts by severity and category, the most repeated messages, the
    /// first errors and the explicit exceptions. The interval is copied under the journal lock and evaluated on a
    /// worker, so filtering never holds up the game thread or the log writers.
    /// </summary>
    public sealed class LogSummaryCommand : ModDevelopmentCommand<LogSummaryInput, LogSummaryOutput>
    {
        /// <inheritdoc />
        public override string Name => "log.summary";

        /// <inheritdoc />
        public override string Description => "Summarizes a journal interval or the records after a mark: counts, top repeated messages, first errors, exceptions.";

        /// <summary>A read-only observer, admitted while a test run is in progress.</summary>
        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTestRun;

        /// <inheritdoc />
        public override Task<LogSummaryOutput> ExecuteAsync(LogSummaryInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            DevelopmentControl.Ensure();
            var journal = LogCommandSupport.Journal;
            return Task.Run(() => DiagnosticLogQuery.Summarize(journal, input, token), token);
        }
    }
}
