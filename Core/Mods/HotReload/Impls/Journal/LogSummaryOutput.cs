namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.Collections.Generic;
    using System.Text.Json.Nodes;

    /// <summary>
    /// Result of <c>log.summary</c>. The counts are typed; the three row lists stay JSON objects because they are
    /// the journal's summary row (<c>seq</c>, <c>utc</c>, <c>level</c>, <c>category</c>, <c>mod</c>, <c>message</c>)
    /// extended per list and each row is sized in its serialized form against the byte budget as it is admitted.
    /// </summary>
    public sealed class LogSummaryOutput : LogInterval
    {
        /// <summary>Matches per severity.</summary>
        public LogLevelCounts Levels { get; set; }

        /// <summary>Matches per category, keyed by the category as logged; at most 32 categories within the byte budget.</summary>
        public Dictionary<string, int> Categories { get; set; }

        /// <summary>Matches whose category did not fit the category limit or the byte budget.</summary>
        public int CategoryRowsOmitted { get; set; }

        /// <summary>Up to ten messages seen more than once, most frequent first; each row adds <c>count</c> and <c>last_seq</c>.</summary>
        public List<JsonObject> TopRepeated { get; set; }

        /// <summary>The first five error records.</summary>
        public List<JsonObject> FirstErrors { get; set; }

        /// <summary>The first five records with an exception; each row adds <c>type</c> and <c>top_frame</c>.</summary>
        public List<JsonObject> Exceptions { get; set; }
    }
}
