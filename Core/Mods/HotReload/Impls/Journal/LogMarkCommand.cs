namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Bookmarks the journal's current sequence under a name, so a later <c>log.summary</c> or <c>log.query</c> can
    /// read exactly what happened after it. A bookmark is diagnostic bookkeeping: it changes neither the game nor
    /// the journal's records, so the command does not call <see cref="ModDevelopmentContext.MarkChanged"/>, leaves
    /// the response revision as it is and stays available during test runs like the journal readers.
    /// </summary>
    public sealed class LogMarkCommand : ModDevelopmentCommand<LogMarkInput, LogMarkOutput>
    {
        /// <inheritdoc />
        public override string Name => "log.mark";

        /// <inheritdoc />
        public override string Description => "Bookmarks the current journal sequence with name; read after it with log.summary or log.query mark=name.";

        /// <summary>A diagnostic bookmark, admitted while a test run is in progress.</summary>
        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTestRun;

        /// <inheritdoc />
        public override Task<LogMarkOutput> ExecuteAsync(LogMarkInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            DevelopmentControl.Ensure();
            var bookmark = LogCommandSupport.Journal.Mark(input.Name);
            return Task.FromResult(new LogMarkOutput { Name = input.Name, Next = bookmark.Sequence, Utc = bookmark.Utc });
        }
    }
}
