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

    /// <summary>Evaluates selectors and page budgets on detached records outside the writer's lock.</summary>
    internal static class DiagnosticLogQuery
    {
        private const int ScanLimit = 4096;
        private const int MaxResponseBytes = 128 * 1024;
        private const int PageEnvelopeBytes = 1536;
        private const int MaxCategories = 32;
        private static readonly TimeSpan QueryBudget = TimeSpan.FromMilliseconds(50);

        internal static JsonObject Read(DiagnosticLogBuffer buffer, JsonObject request, bool summary, CancellationToken token)
        {
            var filter = new DiagnosticLogFilter(request);
            var countsOnly = !summary && DiagnosticLogFilter.Boolean(request, "counts_only");
            var collapse = !summary && DiagnosticLogFilter.Boolean(request, "collapse");
            var context = Limit(request, "context", 0, 0, 12);
            if (context > 0 && (countsOnly || collapse || summary))
                throw new ArgumentException("context requires an ordinary log.query page.");

            var maximum = Limit(request, "max", 100, 1, 256);
            var remainingBytes = Limit(request, "max_bytes", MaxResponseBytes, 4096, MaxResponseBytes) - PageEnvelopeBytes;
            var mark = DiagnosticLogFilter.String(request, "mark", 64);
            var since = DiagnosticLogFilter.Number(request, "since") ?? 0;
            if (mark != null)
                since = Math.Max(since, buffer.MarkSequence(mark));
            var lower = DiagnosticLogFilter.Number(request, "min_seq") ?? 0;
            if (lower > 0)
                since = Math.Max(since, lower - 1);
            var through = DiagnosticLogFilter.Number(request, "through");
            var last = DiagnosticLogFilter.Number(request, "max_seq");
            if (last.HasValue)
                through = Math.Min(through ?? last.Value, last.Value);

            var page = buffer.Read(since, through, ScanLimit, context);
            var entries = new JsonArray();
            var neighbors = new JsonArray();
            var firstErrors = new JsonArray();
            var exceptions = new JsonArray();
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
                    throw new ArgumentException("The log expression exceeded its per-record matching budget.", error);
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

            var result = new JsonObject
            {
                ["oldest"] = page.Oldest, ["latest"] = page.Latest, ["through"] = page.Through,
                ["next"] = next, ["has_more"] = next < page.Through, ["history_truncated"] = page.Truncated,
                ["evicted"] = page.Evicted, ["oversize_dropped"] = page.Dropped,
                ["scanned"] = scanned, ["matched"] = count, ["entries_omitted"] = omittedEntries
            };
            if (summary || countsOnly)
                AddCounts(result, levels, categories, categoriesOmitted, ref remainingBytes);
            if (summary)
            {
                var top = new JsonArray();
                foreach (var group in repeated.Values.Where(group => group.Count > 1)
                    .OrderByDescending(group => group.Count).ThenBy(group => group.First.Sequence).Take(10))
                {
                    var row = group.First.ToSummary();
                    row["count"] = group.Count;
                    row["last_seq"] = group.Last;
                    if (!AddWithinBudget(top, row, ref remainingBytes))
                        break;
                }
                result["top_repeated"] = top;
                result["first_errors"] = firstErrors;
                result["exceptions"] = exceptions;
            }
            else if (!countsOnly)
                result["entries"] = entries;

            if (matches != null)
            {
                var contextOmitted = AppendContext(page, matches, context, neighbors, ref remainingBytes);
                result["context"] = neighbors;
                result["context_omitted"] = contextOmitted;
            }
            return result;
        }

        private static bool AddEntry(DiagnosticLogRecord entry, (LogLevel, string, string, string) key, bool collapse,
            Dictionary<(LogLevel, string, string, string), JsonObject> groups, JsonArray entries,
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
            JsonArray neighbors, ref int remainingBytes)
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

        private static void AddCounts(JsonObject result, int[] levels, Dictionary<string, int> categories,
            int categoriesOmitted, ref int remainingBytes)
        {
            result["levels"] = new JsonObject
            {
                ["debug"] = levels[(int)LogLevel.Debug], ["message"] = levels[(int)LogLevel.Message],
                ["warning"] = levels[(int)LogLevel.Warning], ["error"] = levels[(int)LogLevel.Error]
            };
            var counts = new JsonObject();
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
            result["categories"] = counts;
            result["category_rows_omitted"] = categoriesOmitted;
        }

        private static bool AddWithinBudget(JsonArray entries, JsonObject entry, ref int remainingBytes, int reserve = 0)
        {
            var bytes = Encoding.UTF8.GetByteCount(entry.ToJsonString()) + 1 + reserve;
            if (bytes > remainingBytes)
                return false;
            entries.Add(entry);
            remainingBytes -= bytes;
            return true;
        }

        private static int Limit(JsonObject request, string field, int fallback, int minimum, int maximum)
            => (int)Math.Clamp(DiagnosticLogFilter.Number(request, field) ?? fallback, minimum, maximum);
    }
}
