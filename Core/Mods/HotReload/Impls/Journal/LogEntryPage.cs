namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.Collections.Generic;
    using System.Text.Json.Nodes;

    /// <summary>
    /// An ordinary <c>log.query</c> page. Rows stay JSON objects: a record row carries optional <c>fields</c>
    /// (free-form structured log data) and <c>exception</c>, a collapsed row adds <c>count</c>, <c>first_seq</c> and
    /// <c>last_seq</c>, and a row too large for the byte budget is reduced to <c>seq</c> and
    /// <c>response_truncated</c>. Each row is sized in its serialized form as it is admitted to the budget.
    /// </summary>
    public class LogEntryPage : LogQueryOutput
    {
        /// <summary>Matching records in sequence order.</summary>
        public List<JsonObject> Entries { get; set; }
    }
}
