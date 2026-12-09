namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    /// <summary>
    /// Watermarks and counters every <c>log.query</c> and <c>log.summary</c> result carries. They describe the
    /// examined page, not the whole journal: compare <c>oldest</c>, <c>evicted</c> and <c>oversize_dropped</c>
    /// before treating counts as complete. The members are settable because <see cref="Cthangover.Core.Utils.DiagnosticLogQuery"/>
    /// chooses the result variant before the scan and fills it afterwards.
    /// </summary>
    public abstract class LogInterval
    {
        /// <summary>Oldest retained sequence (0 when the journal is empty).</summary>
        public long Oldest { get; set; }

        /// <summary>Latest written sequence.</summary>
        public long Latest { get; set; }

        /// <summary>Inclusive upper sequence of this interval; reuse it on later pages.</summary>
        public long Through { get; set; }

        /// <summary>Cursor for the next page: send it as <c>since</c>.</summary>
        public long Next { get; set; }

        /// <summary>True while <c>next</c> is below <c>through</c>.</summary>
        public bool HasMore { get; set; }

        /// <summary>The requested lower bound is older than the retained history.</summary>
        public bool HistoryTruncated { get; set; }

        /// <summary>Records evicted from the journal since the process started.</summary>
        public long Evicted { get; set; }

        /// <summary>Records dropped because a single one exceeded the journal's byte budget.</summary>
        public long OversizeDropped { get; set; }

        /// <summary>Records examined, matching or not.</summary>
        public int Scanned { get; set; }

        /// <summary>Records that matched the selectors.</summary>
        public int Matched { get; set; }

        /// <summary>Entries replaced by a <c>response_truncated</c> placeholder because they alone exceeded the byte budget.</summary>
        public int EntriesOmitted { get; set; }
    }
}
