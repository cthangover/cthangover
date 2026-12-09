namespace Cthangover.Core.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Text;
    using System.Text.Json.Nodes;
    using System.Text.RegularExpressions;
    using System.Threading;
    using Cthangover.Core.Mods.HotReload.Impls.Journal;

    /// <summary>
    /// Evaluates selectors and page budgets on detached records outside the writer's lock. It serves the typed
    /// <c>log.query</c> and <c>log.summary</c> inputs, already validated by the contract binder (kinds, lengths and
    /// ranges), and refuses only the combinations the binder cannot see. Rows are admitted against the UTF-8 byte
    /// budget in their serialized form; <see cref="PageEnvelopeBytes"/> reserves room for the typed envelope.
    /// </summary>
    internal static class DiagnosticLogQuery
    {
        private const int ScanLimit = 4096;
        private const int PageEnvelopeBytes = 1536;
        private const int MaxCategories = 32;
        private static readonly TimeSpan QueryBudget = TimeSpan.FromMilliseconds(50);

        /// <summary>One <c>log.query</c> page, count page or context page; throws <see cref="ArgumentException"/> on a refused combination.</summary>
        internal static LogQueryOutput Query(DiagnosticLogBuffer buffer, LogQueryInput input, CancellationToken token)
        {
            if (input.Context > 0 && (input.CountsOnly || input.Collapse))
                throw new ArgumentException($"field 'context' received {input.Context}, but context applies only to an ordinary page; "
                    + "send it without counts_only and collapse, or set context to 0.");
            return (LogQueryOutput)Read(buffer, input, input, token);
        }

        /// <summary>One <c>log.summary</c> of the selected interval.</summary>
        internal static LogSummaryOutput Summarize(DiagnosticLogBuffer buffer, LogSummaryInput input, CancellationToken token)
            => (LogSummaryOutput)Read(buffer, input, null, token);

        private static LogInterval Read(DiagnosticLogBuffer buffer, LogSelectionInput selection, LogQueryInput query, CancellationToken token)
        {
            var filter = new DiagnosticLogFilter(selection);
            var summary = query == null;
            var countsOnly = query?.CountsOnly == true;
            var collapse = !countsOnly && query?.Collapse == true;
            var context = query?.Context ?? 0;
            var maximum = query?.Max ?? 0;
            var remainingBytes = selection.MaxBytes - PageEnvelopeBytes;
            var since = selection.Since ?? 0;
            if (selection.Mark != null)
                since = Math.Max(since, buffer.MarkSequence(selection.Mark));
            var lower = selection.MinSeq ?? 0;
            if (lower > 0)
                since = Math.Max(since, lower - 1);
            var through = selection.Through;
            var last = selection.MaxSeq;
            if (last.HasValue)
                through = Math.Min(through ?? last.Value, last.Value);

            LogInterval result = summary ? new LogSummaryOutput()
                : countsOnly ? new LogCountPage()
                : context > 0 ? new LogContextPage()
                : new LogEntryPage();
            var page = buffer.Read(since, through, ScanLimit, context);
            var entries = new List<JsonObject>();
            var neighbors = new List<JsonObject>();
            var firstErrors = new List<JsonObject>();
            var exceptions = new List<JsonObject>();
            var levels = new int[4];
            var categories = new Dictionary<string, int>(StringComparer.Ordinal);
            var groups = new Dictionary<(LogLevel, string, string, string), JsonObject>();
            var repeated = new Dictionary<(LogLevel, string, string, string), (DiagnosticLogRecord First, long Last, int Count)>();
            var matches = context > 0 ? new bool[page.Records.Length] : null;
            var next = page.MatchCount == 0 ? page.Next : Math.Max(since, page.Oldest - 1);
            var scanned = 0;
            var count = 0;
            var categoriesOmitted = 0;
            var omittedEntries = 0;
            var clock = Stopwatch.StartNew();

            for (var index = page.FirstMatchIndex; index < page.FirstMatchIndex + page.MatchCount; index++)
            {
                token.ThrowIfCancellationRequested();
                if (scanned > 0 && clock.Elapsed >= QueryBudget)
                    break;
                var entry = page.Records[index];
                bool include;
                try
                {
                    include = filter.Matches(entry);
                }
                catch (RegexMatchTimeoutException error)
                {
                    throw new ArgumentException($"field 'regex' received \"{filter.Expression}\", which exceeded its per-record "
                        + $"matching budget on record {entry.Sequence}; simplify the expression or narrow the interval.", error);
                }
                if (include)
                {
                    var key = (entry.Level, entry.Category, entry.SourceMod, entry.Message);
                    if (summary)
                    {
                        if (repeated.TryGetValue(key, out var existing))
                            repeated[key] = (existing.First, entry.Sequence, existing.Count + 1);
                        else
                            repeated.Add(key, (entry, entry.Sequence, 1));
                        if (entry.Level == LogLevel.Error && firstErrors.Count < 5)
                            AddWithinBudget(firstErrors, entry.ToSummary(), ref remainingBytes);
                        if (entry.ExceptionType != null && exceptions.Count < 5)
                        {
                            var error = entry.ToSummary();
                            error["type"] = entry.ExceptionType;
                            error["top_frame"] = DiagnosticLogRecord.Limit(entry.TopFrame, 256);
                            AddWithinBudget(exceptions, error, ref remainingBytes);
                        }
                    }
                    else if (!countsOnly)
                    {
                        if (!AddEntry(entry, key, collapse, groups, entries, maximum, ref remainingBytes, ref omittedEntries))
                            break;
                        if (matches != null)
                            matches[index] = true;
                    }

                    if ((uint)entry.Level < (uint)levels.Length)
                        levels[(int)entry.Level]++;
                    if (categories.TryGetValue(entry.Category, out var categoryCount))
                        categories[entry.Category] = categoryCount + 1;
                    else if (categories.Count < MaxCategories)
                        categories.Add(entry.Category, 1);
                    else
                        categoriesOmitted++;
                    count++;
                }
                next = entry.Sequence;
                scanned++;
            }

            result.Oldest = page.Oldest;
            result.Latest = page.Latest;
            result.Through = page.Through;
            result.Next = next;
            result.HasMore = next < page.Through;
            result.HistoryTruncated = page.Truncated;
            result.Evicted = page.Evicted;
            result.OversizeDropped = page.Dropped;
            result.Scanned = scanned;
            result.Matched = count;
            result.EntriesOmitted = omittedEntries;
            switch (result)
            {
                case LogSummaryOutput summaryResult:
                {
                    var (levelCounts, categoryCounts, omittedCategories) = Counts(levels, categories, categoriesOmitted, ref remainingBytes);
                    var top = new List<JsonObject>();
                    foreach (var group in repeated.Values.Where(group => group.Count > 1)
                        .OrderByDescending(group => group.Count).ThenBy(group => group.First.Sequence).Take(10))
                    {
                        var row = group.First.ToSummary();
                        row["count"] = group.Count;
                        row["last_seq"] = group.Last;
                        if (!AddWithinBudget(top, row, ref remainingBytes))
                            break;
                    }
                    summaryResult.Levels = levelCounts;
                    summaryResult.Categories = categoryCounts;
                    summaryResult.CategoryRowsOmitted = omittedCategories;
                    summaryResult.TopRepeated = top;
                    summaryResult.FirstErrors = firstErrors;
                    summaryResult.Exceptions = exceptions;
                    break;
                }
                case LogCountPage countPage:
                {
                    var (levelCounts, categoryCounts, omittedCategories) = Counts(levels, categories, categoriesOmitted, ref remainingBytes);
                    countPage.Levels = levelCounts;
                    countPage.Categories = categoryCounts;
                    countPage.CategoryRowsOmitted = omittedCategories;
                    break;
                }
                case LogEntryPage entryPage:
                    entryPage.Entries = entries;
                    if (entryPage is LogContextPage contextPage)
                    {
                        contextPage.ContextOmitted = AppendContext(page, matches, context, neighbors, ref remainingBytes);
                        contextPage.Context = neighbors;
                    }
                    break;
            }
            return result;
        }

        private static bool AddEntry(DiagnosticLogRecord entry, (LogLevel, string, string, string) key, bool collapse,
            Dictionary<(LogLevel, string, string, string), JsonObject> groups, List<JsonObject> entries,
            int maximum, ref int remainingBytes, ref int omitted)
        {
            if (collapse && groups.TryGetValue(key, out var group))
            {
                group["count"] = group["count"].GetValue<int>() + 1;
                group["last_seq"] = entry.Sequence;
                return true;
            }
            if (entries.Count >= maximum)
                return false;

            var row = entry.ToJson();
            if (collapse)
            {
                row["count"] = 1;
                row["first_seq"] = entry.Sequence;
                row["last_seq"] = entry.Sequence;
            }
            // Reserve digits for the count and last sequence fields as this group grows.
            if (AddWithinBudget(entries, row, ref remainingBytes, collapse ? 24 : 0))
            {
                if (collapse)
                    groups.Add(key, row);
                return true;
            }
            if (entries.Count != 0)
                return false;

            // Advance past a single oversized entry so a small byte budget never wedges pagination.
            row = new JsonObject { ["seq"] = entry.Sequence, ["response_truncated"] = true };
            AddWithinBudget(entries, row, ref remainingBytes);
            omitted++;
            return true;
        }

        private static int AppendContext(DiagnosticLogPage page, bool[] selected, int radius,
            List<JsonObject> neighbors, ref int remainingBytes)
        {
            var included = new bool[selected.Length];
            for (var index = 0; index < selected.Length; index++)
            {
                if (!selected[index])
                    continue;
                var from = Math.Max(0, index - radius);
                var to = Math.Min(selected.Length, index + radius + 1);
                Array.Fill(included, true, from, to - from);
            }

            var omitted = 0;
            for (var index = 0; index < selected.Length; index++)
            {
                if (included[index] && !selected[index]
                    && (neighbors.Count >= 256 || !AddWithinBudget(neighbors, page.Records[index].ToJson(), ref remainingBytes)))
                    omitted++;
            }
            return omitted;
        }

        private static (LogLevelCounts Levels, Dictionary<string, int> Categories, int Omitted) Counts(int[] levels,
            Dictionary<string, int> categories, int categoriesOmitted, ref int remainingBytes)
        {
            var levelCounts = new LogLevelCounts
            {
                Debug = levels[(int)LogLevel.Debug], Message = levels[(int)LogLevel.Message],
                Warning = levels[(int)LogLevel.Warning], Error = levels[(int)LogLevel.Error],
            };
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var (category, count) in categories)
            {
                var bytes = Encoding.UTF8.GetByteCount(new JsonObject { [category] = count }.ToJsonString()) + 1;
                if (bytes > remainingBytes)
                {
                    categoriesOmitted += count;
                    continue;
                }
                counts[category] = count;
                remainingBytes -= bytes;
            }
            return (levelCounts, counts, categoriesOmitted);
        }

        private static bool AddWithinBudget(List<JsonObject> entries, JsonObject entry, ref int remainingBytes, int reserve = 0)
        {
            var bytes = Encoding.UTF8.GetByteCount(entry.ToJsonString()) + 1 + reserve;
            if (bytes > remainingBytes)
                return false;
            entries.Add(entry);
            remainingBytes -= bytes;
            return true;
        }
    }
}
