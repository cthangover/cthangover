namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Games;
    using Cthangover.Core.Games.LaunchParameters;
    using Cthangover.Core.Utils;

    /// <summary>Serves bounded subsets of the in-process journal without reading log files.</summary>
    public sealed class ModDevelopmentLogCommand : IModDevelopmentCommand
    {
        /// <summary>Names the journal selection, summary, and bookmark commands.</summary>
        public IReadOnlyCollection<string> Commands { get; } = new[] { "log.query", "log.summary", "log.mark" };

        /// <summary>Directs clients to a summary before requesting particular records.</summary>
        public string Description { get; } = "log.summary: summarize an interval or mark. log.query: select records by cursor, severity, category, mod, text, frame, time or test/operation; use next with the returned through. log.mark: bookmark the current sequence with name.";

        /// <summary>Marks an instant on admission or evaluates a bounded snapshot off the game thread.</summary>
        public Task<JsonNode> ExecuteAsync(ModDevelopmentContext context, string command, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (GameLaunchArgs.Startup.Contains<NoDevelopmentControlParameter>()
                || GameLaunchArgs.Current.Contains<NoDevelopmentControlParameter>())
            {
                context.Succeeded = false;
                return Task.FromResult<JsonNode>(new JsonObject { ["code"] = "development_control_disabled" });
            }

            var request = context.Request;
            var journal = GameLogger.Journal;
            if (command == "log.mark")
            {
                var name = DiagnosticLogFilter.String(request, "name", 64) ?? context.Require("name");
                var bookmark = journal.Mark(name);
                context.MarkChanged();
                return Task.FromResult<JsonNode>(new JsonObject
                {
                    ["name"] = name, ["next"] = bookmark.Sequence, ["utc"] = bookmark.Utc
                });
            }

            return Task.Run<JsonNode>(() => DiagnosticLogQuery.Read(journal, request, command == "log.summary", token), token);
        }
    }
}
