namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Utils;

    /// <summary>
    /// Selects journal records by cursor, bookmark, severity, category, mod, text, frame, time or test/operation and
    /// returns one byte-bounded page, its counts, or entries with their neighbours. Pages are cursor-based: the
    /// cursor advances over examined records, so a page may be empty and still have a successor. The interval is
    /// copied under the journal lock and evaluated on a worker.
    /// </summary>
    public sealed class LogQueryCommand : ModDevelopmentCommand<LogQueryInput, LogQueryOutput>
    {
        /// <inheritdoc />
        public override string Name => "log.query";

        /// <inheritdoc />
        public override string Description => "Selects journal records by cursor, mark, severity, category, mod, text, frame, time or test/operation; page with next as since and the returned through.";

        /// <summary>A read-only observer, admitted while a test run is in progress.</summary>
        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTestRun;

        /// <inheritdoc />
        public override Task<LogQueryOutput> ExecuteAsync(LogQueryInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            DevelopmentControl.Ensure();
            var journal = LogCommandSupport.Journal;
            return Task.Run(() => DiagnosticLogQuery.Query(journal, input, token), token);
        }
    }
}
