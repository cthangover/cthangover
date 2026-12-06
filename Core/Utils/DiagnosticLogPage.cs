namespace Cthangover.Core.Utils
{
    /// <summary>A bounded, detached copy of one contiguous interval and its journal watermarks.</summary>
    internal sealed record DiagnosticLogPage(DiagnosticLogRecord[] Records, int FirstMatchIndex, int MatchCount,
        long Oldest, long Latest, long Through, long Next, long Evicted, long Dropped, bool Truncated);
}
