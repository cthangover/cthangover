namespace Cthangover.Core.Mods.HotReload.Impls.Errors
{
    using System.Linq;
    using Cthangover.Core.Mods.Host;
    using Cthangover.Core.Utils;

    /// <summary>Reads <see cref="ModErrorFeed"/> into the reply shape shared by <c>errors.pull</c> and <c>diagnose</c>.</summary>
    internal static class ErrorFeedReader
    {
        /// <summary>Fills <paramref name="page"/> with one consistent feed read and returns it.</summary>
        internal static T Read<T>(T page, long? since, int limit, LogLevel minimum, string mod) where T : ErrorFeedPage
        {
            var feed = ModErrorFeed.Read(since, limit, minimum, mod);
            page.Entries = feed.Entries.Select(record => new ErrorFeedEntry
            {
                Sequence = record.Sequence, Time = record.Time, Category = record.Category, Level = (int)record.Level,
                Message = record.Message, Mod = record.Mod, Code = record.Code, File = record.File, Line = record.Line, Column = record.Column,
            }).ToArray();
            page.Latest = feed.Latest;
            page.Next = feed.Next;
            page.HasMore = feed.HasMore;
            page.OlderAvailable = feed.OlderAvailable;
            page.HistoryTruncated = feed.HistoryTruncated;
            return page;
        }
    }
}
