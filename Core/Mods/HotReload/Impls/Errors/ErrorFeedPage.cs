namespace Cthangover.Core.Mods.HotReload.Impls.Errors
{
    /// <summary>
    /// Result of <c>errors.pull</c>: a page of the warning/error feed and its cursor. <c>diagnose</c> extends it with
    /// process and mod facts.
    /// </summary>
    public class ErrorFeedPage
    {
        /// <summary>Matching records, oldest first.</summary>
        public ErrorFeedEntry[] Entries { get; set; }

        /// <summary>The newest sequence handed out when the page was read.</summary>
        public long Latest { get; set; }

        /// <summary>Pass as <c>since</c> for the next page.</summary>
        public long Next { get; set; }

        /// <summary>More matching records follow <see cref="Next"/>.</summary>
        public bool HasMore { get; set; }

        /// <summary>Older matching records exist before this tail (only without <c>since</c>).</summary>
        public bool OlderAvailable { get; set; }

        /// <summary><c>since</c> is older than the retained history, so records were lost.</summary>
        public bool HistoryTruncated { get; set; }
    }
}
