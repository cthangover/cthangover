namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using Cthangover.Core.Mods.Testing;

    /// <summary><c>view=toc</c>: a bounded page of report entry headers with explicit data-loss counters.</summary>
    public sealed class TestsTocPage : TestsResultsOutput
    {
        /// <summary>Entry headers on this page.</summary>
        public ModTestDataStore.Entry[] Entries { get; init; }

        /// <summary>Snapshot limit; pass it as <c>through</c> on the following pages.</summary>
        public long ThroughId { get; init; }

        /// <summary>Cursor for the next page, or null on the last page.</summary>
        public long? Next { get; init; }

        /// <summary>Entries dropped by retention.</summary>
        public long DroppedCount { get; init; }

        /// <summary>Bytes dropped by retention.</summary>
        public long DroppedBytes { get; init; }

        /// <summary>Older history is no longer available.</summary>
        public bool HistoryTruncated { get; init; }

        /// <summary>Drops whose size is unknown.</summary>
        public long DropsOfUnknownSize { get; init; }

        /// <summary>Copies a report store page.</summary>
        internal static TestsTocPage From(ModTestDataStore.Page page) => new()
        {
            Entries = page.Entries,
            ThroughId = page.ThroughId,
            Next = page.Next,
            DroppedCount = page.DroppedCount,
            DroppedBytes = page.DroppedBytes,
            HistoryTruncated = page.HistoryTruncated,
            DropsOfUnknownSize = page.DropsOfUnknownSize,
        };
    }
}
