using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Cthangover.Core.Mods.Testing
{
    /// <summary>Holds detached report entries independently of the test ledger and of filesystem exports.</summary>
    public sealed class ModTestDataStore
    {
        internal static ModTestDataStore Shared { get; } = new();
        private const int RunLimit = 64;
        private const int MetadataAllowance = 512;
        private const int DefaultChunkSize = 32 * 1024;
        internal const int MaximumChunkSize = 512 * 1024;
        private const int SelectionLimit = 120 * 1024;
        private readonly object gate = new();
        private readonly int entryLimit;
        private readonly int byteLimit;
        private readonly int caseEntryLimit;
        private readonly int caseByteLimit;
        private readonly Dictionary<string, RunState> runs = new(StringComparer.Ordinal);
        private readonly LinkedList<Stored> entries = new();
        private readonly Dictionary<long, LinkedListNode<Stored>> index = new();
        private long sequence;
        private int bytes;

        /// <summary>Creates a report store with independent process and case budgets.</summary>
        public ModTestDataStore(int byteLimit = 32 * 1024 * 1024, int entryLimit = 4096,
            int caseByteLimit = 4 * 1024 * 1024, int caseEntryLimit = 512)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(byteLimit);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(entryLimit);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(caseByteLimit);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(caseEntryLimit);
            this.byteLimit = byteLimit;
            this.entryLimit = entryLimit;
            this.caseByteLimit = Math.Min(caseByteLimit, byteLimit);
            this.caseEntryLimit = Math.Min(caseEntryLimit, entryLimit);
        }

        /// <summary>Read-only metadata, including a reason when the content could not be retained.</summary>
        public sealed record Entry(long Id, string RunId, string Suite, string Test, string Step,
            DateTimeOffset Utc, long? Frame, string Name, string Kind, string State, string Reason,
            int SchemaVersion, int SizeBytes, string ContentType, string Sha256, int? RowCount,
            double? Value, string Unit, double? Maximum, double? Minimum, bool Violates,
            string SourceMod, string OperationId, bool Late);

        /// <summary>Bounded table of contents with a monotonic snapshot limit and explicit data loss counters.</summary>
        public sealed record Page(Entry[] Entries, long ThroughId, long? Next, long DroppedCount, long DroppedBytes,
            bool HistoryTruncated, long DropsOfUnknownSize);

        /// <summary>A bounded detached selection. For oversized documents read content by hash.</summary>
        public sealed record Selection(Entry Entry, JsonElement? Data, int? NextOffset, bool Truncated);

        /// <summary>Finite numeric statistics. Null cells and nonnumeric table cells are excluded.</summary>
        public sealed record Statistics(Entry Entry, string Column, int Count, double? Min, double? Average,
            double? P95, double? Max);

        /// <summary>One verified byte slice. The transport serializes its bytes as Base64.</summary>
        public sealed record BlobChunk(long Id, string Sha256, string ContentType, int Offset, byte[] Bytes,
            int? NextOffset, int TotalBytes);

        /// <summary>Per-run retained state and loss totals. The test coordinator owns case outcomes.</summary>
        public sealed record Run(string RunId, DateTimeOffset OpenedUtc, int ActiveCases, int Entries, int RetainedBytes,
            long DroppedCount, long DroppedBytes, bool HistoryTruncated, long DropsOfUnknownSize);

        internal sealed class RunState(string id)
        {
            internal readonly string Id = id;
            internal readonly DateTimeOffset OpenedUtc = DateTimeOffset.UtcNow;
            internal int Active, Entries, Bytes;
            internal long DroppedCount, DroppedBytes, DropsOfUnknownSize;
        }

        internal sealed class CaseState(RunState run, string suite, string test)
        {
            internal readonly RunState Run = run;
            internal readonly string Suite = suite;
            internal readonly string Test = test;
            internal int Entries, Bytes;
            internal volatile bool Completed;
        }

        private sealed record Stored(CaseState Case, Entry Header, byte[] Payload, int Overhead);

        internal int PayloadLimit => caseByteLimit;

        /// <summary>Opens a named case. A rejected publisher accepts no data when all run slots are active.</summary>
        public ModTestReports OpenCase(string runId, string suite, string test)
        {
            ModTestReports.CheckLabel(runId, nameof(runId));
            ModTestReports.CheckLabel(suite, nameof(suite));
            ModTestReports.CheckLabel(test, nameof(test));
            lock (gate)
            {
                if (!runs.TryGetValue(runId, out var run))
                {
                    if (runs.Count == RunLimit)
                    {
                        var oldest = runs.Values.Where(item => item.Active == 0).MinBy(item => item.OpenedUtc);
                        if (oldest == null) return ModTestReports.Disabled;
                        Release(oldest);
                    }
                    runs.Add(runId, run = new RunState(runId));
                }
                run.Active++;
                return new ModTestReports(this, new CaseState(run, suite, test));
            }
        }

        internal void Complete(CaseState scope)
        {
            lock (gate)
            {
                if (scope.Completed) return;
                scope.Completed = true;
                scope.Run.Active--;
            }
        }

        internal bool Store(CaseState scope, Entry header, byte[] payload)
        {
            lock (gate)
            {
                if (scope.Completed) return false;
                var count = payload?.Length ?? 0;
                var overhead = EstimateHeader(header);
                var reason = header.Reason;
                bool priority = header.Kind == "metric";
                int caseCeiling = priority ? caseEntryLimit : caseEntryLimit - Math.Min(16, caseEntryLimit / 16);
                int entryCeiling = priority ? entryLimit : entryLimit - Math.Min(128, entryLimit / 16);
                int byteCeiling = priority ? byteLimit : byteLimit - Math.Min(64 * 1024, byteLimit / 16);
                if (reason == null)
                {
                    if (scope.Entries >= caseCeiling) reason = "case_entry_limit";
                    else if (count > caseByteLimit - scope.Bytes) reason = "case_byte_limit";
                    else if (count > byteCeiling - overhead || !MakeRoom(overhead + count, byteCeiling, entryCeiling, priority))
                        reason = "store_limit";
                }

                header = header with { Id = ++sequence };
                if (reason != null)
                {
                    RecordDrop(scope.Run, header.SizeBytes, header.Kind != "metric" && header.SizeBytes == 0);
                    if (scope.Entries < caseCeiling && overhead <= byteCeiling - bytes && entries.Count < entryCeiling)
                        Add(new Stored(scope, header with { State = "rejected", Reason = reason }, null, overhead));
                    return false;
                }

                Add(new Stored(scope, header, payload, overhead));
                return true;
            }
        }

        private static int EstimateHeader(Entry header) => MetadataAllowance + 2 * (
            header.Name.Length + (header.Step?.Length ?? 0) + (header.Unit?.Length ?? 0)
            + (header.ContentType?.Length ?? 0) + (header.Sha256?.Length ?? 0)
            + header.RunId.Length + header.Suite.Length + header.Test.Length
            + (header.SourceMod?.Length ?? 0) + (header.OperationId?.Length ?? 0));

        private void Add(Stored item)
        {
            var count = item.Payload?.Length ?? 0;
            index.Add(item.Header.Id, entries.AddLast(item));
            bytes += item.Overhead + count;
            item.Case.Run.Bytes += count;
            item.Case.Run.Entries++;
            item.Case.Entries++;
            item.Case.Bytes += count;
        }

        private bool MakeRoom(int extraBytes, int byteCeiling, int entryCeiling, bool priority)
        {
            while (extraBytes > byteCeiling - bytes || entries.Count >= entryCeiling)
            {
                bool dropHeader = entries.Count >= entryCeiling;
                var victim = OldestCompleted(dropHeader, priority);
                if (victim == null) return false;
                var item = victim.Value;
                var retained = item.Header.State == "retained";
                if (retained) RecordDrop(item.Case.Run, item.Header.SizeBytes);
                int count = item.Payload?.Length ?? 0;
                bytes -= count;
                item.Case.Bytes -= count;
                item.Case.Run.Bytes -= count;
                if (dropHeader || count == 0)
                {
                    Remove(victim);
                }
                else
                {
                    victim.Value = item with { Payload = null,
                        Header = item.Header with { State = "evicted", Reason = "store_limit" } };
                }
            }
            return true;
        }

        private LinkedListNode<Stored> OldestCompleted(bool dropHeader, bool priority)
        {
            LinkedListNode<Stored> fallback = null;
            for (var node = entries.First; node != null; node = node.Next)
            {
                var item = node.Value;
                if (!item.Case.Completed) continue;
                if (item.Header.State != "retained")
                {
                    if (dropHeader) return node;
                    fallback ??= node;
                    continue;
                }
                if (item.Payload != null)
                {
                    if (!dropHeader) return node;
                    fallback ??= node;
                }
                else if (priority)
                {
                    fallback ??= node;
                }
            }
            return fallback;
        }

        private void Remove(LinkedListNode<Stored> node)
        {
            var item = node.Value;
            bytes -= item.Overhead;
            item.Case.Entries--;
            item.Case.Run.Entries--;
            index.Remove(item.Header.Id);
            entries.Remove(node);
        }

        private static void RecordDrop(RunState run, int size, bool unknown = false)
        {
            run.DroppedCount++;
            run.DroppedBytes += size;
            if (unknown) run.DropsOfUnknownSize++;
        }

        /// <summary>Summarizes runs still known to the bounded store in their opening order.</summary>
        public Run[] Runs()
        {
            lock (gate)
                return runs.Values.OrderBy(run => run.OpenedUtc).Select(run => new Run(run.Id, run.OpenedUtc,
                    run.Active, run.Entries, run.Bytes, run.DroppedCount, run.DroppedBytes, run.DroppedCount != 0,
                    run.DropsOfUnknownSize)).ToArray();
        }

        /// <summary>Releases completed report data; does not interrupt a case in progress.</summary>
        public bool ReleaseRun(string runId)
        {
            lock (gate)
            {
                if (!runs.TryGetValue(runId, out var run)) return true;
                if (run.Active != 0) return false;
                Release(run);
                return true;
            }
        }

        private void Release(RunState run)
        {
            for (var node = entries.First; node != null;)
            {
                var next = node.Next;
                if (node.Value.Case.Run == run)
                {
                    bytes -= node.Value.Payload?.Length ?? 0;
                    Remove(node);
                }
                node = next;
            }
            runs.Remove(run.Id);
        }

        /// <summary>Lists at most 64 headers. Continue with the same filters, Next and ThroughId.</summary>
        public Page List(string runId, long afterId = 0, int limit = 64, string test = null, string step = null,
            string name = null, string kind = null, bool violationsOnly = false, long? throughId = null)
        {
            if (afterId < 0 || throughId < afterId) throw new ArgumentOutOfRangeException(nameof(afterId));
            if (limit is < 1 or > 64) throw new ArgumentOutOfRangeException(nameof(limit));
            var nameFilter = NameFilter(name);
            Entry[] snapshot;
            long boundary, droppedCount, droppedBytes, unknownDrops;
            lock (gate)
            {
                boundary = Math.Min(throughId ?? sequence, sequence);
                if (!runs.TryGetValue(runId, out var run)) return null;
                droppedCount = run.DroppedCount;
                droppedBytes = run.DroppedBytes;
                unknownDrops = run.DropsOfUnknownSize;
                snapshot = entries.Where(item => item.Case.Run == run).Select(item => item.Header).ToArray();
            }

            var page = snapshot.Where(entry => entry.Id > afterId && entry.Id <= boundary
                && (test == null || entry.Test == test) && (step == null || entry.Step == step)
                && (nameFilter == null || nameFilter.IsMatch(entry.Name)) && (kind == null || entry.Kind == kind)
                && (!violationsOnly || entry.Violates)).Take(limit + 1).ToArray();
            return page.Length <= limit
                ? new Page(page, boundary, null, droppedCount, droppedBytes, droppedCount != 0, unknownDrops)
                : new Page(page[..limit], boundary, page[limit - 1].Id, droppedCount, droppedBytes, droppedCount != 0, unknownDrops);
        }

        private static Regex NameFilter(string filter)
        {
            if (filter == null) return null;
            ModTestReports.CheckLabel(filter, nameof(filter));
            string[] alternatives = filter.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (alternatives.Length == 0) throw new ArgumentException("Expected a name pattern.", nameof(filter));
            return new Regex(@"\A(?:" + string.Join("|", alternatives.Select(pattern =>
                Regex.Escape(pattern).Replace(@"\*", ".*").Replace(@"\?", "."))) + @")\z",
                RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
        }

        private Stored Find(long id)
        {
            lock (gate)
                return index.TryGetValue(id, out var node) ? node.Value : null;
        }

        /// <summary>Reads a document or a range of rows with optional column projection.</summary>
        public Selection Select(long id, int offset = 0, int limit = 128, IReadOnlyList<string> columns = null)
        {
            if (offset < 0 || limit is < 1 or > 256) throw new ArgumentOutOfRangeException(nameof(offset));
            var item = Find(id);
            if (item == null) return null;
            var header = item.Header;
            var payload = item.Payload;
            if (header.Kind == "blob" || payload == null) return new Selection(header, null, null, false);
            if (header.Kind == "json")
            {
                if (payload.Length > SelectionLimit) return new Selection(header, null, null, true);
                using var document = JsonDocument.Parse(payload);
                return new Selection(header, document.RootElement.Clone(), null, false);
            }

            using var table = JsonDocument.Parse(payload);
            var col = table.RootElement.GetProperty("columns");
            var rows = table.RootElement.GetProperty("rows");
            var names = col.EnumerateArray().Select(value => value.GetString()).ToArray();
            if (columns != null && (columns.Count is < 1 or > 32 || columns.Distinct(StringComparer.Ordinal).Count() != columns.Count))
                throw new ArgumentException("Select distinct columns", nameof(columns));
            var projection = columns == null ? Enumerable.Range(0, names.Length).ToArray()
                : columns.Select(name => ColumnIndex(names, name)).ToArray();
            if (offset > rows.GetArrayLength()) throw new ArgumentOutOfRangeException(nameof(offset));

            var selected = new List<JsonElement[]>();
            int estimate = 512 + 6 * projection.Sum(index => names[index].Length);
            bool truncated = false;
            foreach (var row in rows.EnumerateArray().Skip(offset).Take(limit))
            {
                var cells = projection.Select(index => row[index]).ToArray();
                int size = 8 + cells.Sum(cell => Encoding.UTF8.GetByteCount(cell.GetRawText()) + 1);
                if (estimate + size > SelectionLimit)
                {
                    truncated = true;
                    break;
                }
                estimate += size;
                selected.Add(cells);
            }
            var data = JsonSerializer.SerializeToElement(new
            {
                columns = projection.Select(index => names[index]).ToArray(),
                rows = selected
            });
            int next = offset + selected.Count;
            return new Selection(header, data, next < rows.GetArrayLength() ? next : null, truncated);
        }

        private static int ColumnIndex(string[] names, string name)
        {
            var index = Array.IndexOf(names, name);
            if (index < 0) throw new ArgumentException("Unknown report column: " + name, nameof(name));
            return index;
        }

        /// <summary>Aggregates finite numbers in a single column using nearest-rank p95.</summary>
        public Statistics Aggregate(long id, string column, int offset = 0, int? limit = null)
        {
            if (offset < 0 || limit <= 0) throw new ArgumentOutOfRangeException(nameof(offset));
            var item = Find(id);
            if (item?.Payload == null || item.Header.Kind is not ("series" or "table")) return null;
            using var table = JsonDocument.Parse(item.Payload);
            var names = table.RootElement.GetProperty("columns").EnumerateArray().Select(value => value.GetString()).ToArray();
            int col = ColumnIndex(names, column);
            var rows = table.RootElement.GetProperty("rows");
            if (offset > rows.GetArrayLength()) throw new ArgumentOutOfRangeException(nameof(offset));
            var numbers = new List<double>();
            double mean = 0;
            foreach (var row in rows.EnumerateArray().Skip(offset).Take(limit ?? rows.GetArrayLength()))
            {
                var cell = row[col];
                if (cell.ValueKind != JsonValueKind.Number || !cell.TryGetDouble(out var value) || !double.IsFinite(value)) continue;
                numbers.Add(value);
                mean = numbers.Count == 1 ? value : mean + (value / numbers.Count - mean / numbers.Count);
            }
            if (numbers.Count == 0) return new Statistics(item.Header, column, 0, null, null, null, null);
            numbers.Sort();
            return new Statistics(item.Header, column, numbers.Count, numbers[0], mean,
                numbers[(int)Math.Ceiling(numbers.Count * .95) - 1], numbers[^1]);
        }

        /// <summary>Reads an exact hash-bound slice of binary or serialized report data.</summary>
        public BlobChunk ReadBlob(long id, string sha256, int offset = 0, int length = DefaultChunkSize)
        {
            if (offset < 0 || length is < 1 or > MaximumChunkSize) throw new ArgumentOutOfRangeException(nameof(offset));
            if (sha256?.Length != 64) throw new ArgumentException("A SHA-256 hash is required", nameof(sha256));
            var item = Find(id);
            var payload = item?.Payload;
            if (payload == null) return null;
            if (!string.Equals(item.Header.Sha256, sha256, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Report content hash differs", nameof(sha256));
            if (offset > payload.Length) throw new ArgumentOutOfRangeException(nameof(offset));
            int count = Math.Min(length, payload.Length - offset);
            int next = offset + count;
            return new BlobChunk(id, item.Header.Sha256, item.Header.ContentType, offset, payload.AsSpan(offset, count).ToArray(),
                next < payload.Length ? next : null, payload.Length);
        }
    }
}
