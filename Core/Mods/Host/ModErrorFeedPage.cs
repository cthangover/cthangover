namespace Cthangover.Core.Mods.Host
{
    using System.Collections.Generic;

    /// <summary>One consistent read of <see cref="ModErrorFeed"/>: the records and the cursor taken under the same lock.</summary>
    internal sealed class ModErrorFeedPage
    {
        /// <summary>Matching records, oldest first.</summary>
        internal IReadOnlyList<ModErrorFeed.Record> Entries { get; init; }

        /// <summary>The newest sequence handed out when the page was read.</summary>
        internal long Latest { get; init; }

        /// <summary>The cursor to pass as <c>since</c> for the next page.</summary>
        internal long Next { get; init; }

        /// <summary>More matching records follow the cursor.</summary>
        internal bool HasMore { get; init; }

        /// <summary>Older matching records exist before the returned tail (only without a cursor).</summary>
        internal bool OlderAvailable { get; init; }

        /// <summary>The cursor is older than the retained history, so records were lost.</summary>
        internal bool HistoryTruncated { get; init; }
    }
}
