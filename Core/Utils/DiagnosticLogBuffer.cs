namespace Cthangover.Core.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;

    /// <summary>Bounds diagnostic lifetime by both record count and charged bytes, independently of the file sink.</summary>
    internal sealed class DiagnosticLogBuffer
    {
        private const int MessageLimit = 4096;
        private const int IdentityLimit = 128;
        private const int MaxFields = 16;
        private const int MaxMarks = 128;
        private readonly object gate = new();
        private readonly DiagnosticLogRecord[] records;
        private readonly int maxBytes;
        private readonly Dictionary<string, (long Sequence, DateTimeOffset Utc)> marks = new(StringComparer.Ordinal);
        private int start;
        private int count;
        private int bytes;
        private long sequence;
        private long evicted;
        private long dropped;

        internal DiagnosticLogBuffer(int capacity = 16384, int maxBytes = 8 * 1024 * 1024)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxBytes);
            records = new DiagnosticLogRecord[capacity];
            this.maxBytes = maxBytes;
        }

        internal void Record(string category, string message, LogLevel level, long? frame = null,
            IReadOnlyDictionary<string, object> fields = null, string sourceMod = null, Exception exception = null)
        {
            var scope = DiagnosticScope.Current;
            var boundedCategory = DiagnosticLogRecord.Limit(category ?? "", IdentityLimit);
            var boundedMessage = DiagnosticLogRecord.Limit(message ?? "", MessageLimit);
            var mod = DiagnosticLogRecord.Limit(sourceMod ?? scope?.SourceMod, IdentityLimit);
            var operation = DiagnosticLogRecord.Limit(scope?.OperationId, IdentityLimit);
            var run = DiagnosticLogRecord.Limit(scope?.RunId, IdentityLimit);
            var test = DiagnosticLogRecord.Limit(scope?.TestId, IdentityLimit);
            var step = DiagnosticLogRecord.Limit(scope?.StepId, IdentityLimit);
            var exceptionType = DiagnosticLogRecord.Limit(exception?.GetType().FullName, 256);
            var topFrame = GetTopFrame(exception);
            var late = scope?.Late == true;
            var truncated = category?.Length > IdentityLimit || message?.Length > MessageLimit
                || (sourceMod ?? scope?.SourceMod)?.Length > IdentityLimit
                || scope?.OperationId?.Length > IdentityLimit || scope?.RunId?.Length > IdentityLimit
                || scope?.TestId?.Length > IdentityLimit || scope?.StepId?.Length > IdentityLimit;
            var savedFields = CopyFields(fields, ref truncated);
            // Conservatively charge UTF-16 content, object/string headers and the dictionary's own tables.
            var charge = 640 + TextBytes(boundedCategory) + TextBytes(boundedMessage) + TextBytes(mod)
                + TextBytes(operation) + TextBytes(run) + TextBytes(test) + TextBytes(step)
                + TextBytes(exceptionType) + TextBytes(topFrame);
            if (savedFields != null)
                foreach (var field in savedFields)
                    charge += 160 + TextBytes(field.Key) + TextBytes(field.Value as string);

            lock (gate)
            {
                if (charge > maxBytes)
                {
                    dropped++;
                    return;
                }
                while (count == records.Length || bytes > maxBytes - charge)
                {
                    bytes -= records[start].ChargedBytes;
                    records[start] = null;
                    start = (start + 1) % records.Length;
                    count--;
                    evicted++;
                }
                records[(start + count) % records.Length] = new DiagnosticLogRecord(++sequence, DateTimeOffset.UtcNow,
                    frame, level, boundedCategory, mod, boundedMessage, savedFields, operation, run, test, step,
                    late, exceptionType, topFrame, truncated, charge);
                count++;
                bytes += charge;
            }
        }

        internal (long Sequence, DateTimeOffset Utc) Mark(string name)
        {
            lock (gate)
            {
                if (marks.Count >= MaxMarks && !marks.ContainsKey(name))
                    throw new InvalidOperationException($"field 'name' received \"{name}\", but the process already holds "
                        + $"{MaxMarks} bookmarks, the maximum. Reuse an existing name: marking it again replaces that bookmark.");
                var mark = (sequence, DateTimeOffset.UtcNow);
                marks[name] = mark;
                return mark;
            }
        }

        internal long MarkSequence(string name)
        {
            lock (gate)
            {
                return marks.TryGetValue(name, out var mark) ? mark.Sequence
                    : throw new ArgumentException($"field 'mark' received \"{name}\", but no bookmark of that name exists "
                        + "in this process. Create it with log.mark before the action, or select the interval with since instead.");
            }
        }

        internal DiagnosticLogPage Read(long since, long? through, int scanLimit, int context)
        {
            lock (gate)
            {
                var oldest = count == 0 ? 0 : sequence - count + 1;
                var upper = Math.Min(through ?? sequence, sequence);
                var truncated = oldest > 0 && since < oldest - 1;
                if (count == 0 || since >= upper || oldest > upper)
                    return new DiagnosticLogPage(Array.Empty<DiagnosticLogRecord>(), 0, 0,
                        oldest, sequence, upper, Math.Max(since, upper), evicted, dropped, truncated);

                var first = Math.Max(oldest, since + 1);
                var matches = (int)Math.Min(scanLimit, upper - first + 1);
                var last = first + matches - 1;
                var copyFirst = Math.Max(oldest, first - context);
                var copyLast = last + Math.Min(context, upper - last);
                var copy = new DiagnosticLogRecord[checked((int)(copyLast - copyFirst + 1))];
                var copyStart = (start + (int)(copyFirst - oldest)) % records.Length;
                var head = Math.Min(copy.Length, records.Length - copyStart);
                Array.Copy(records, copyStart, copy, 0, head);
                Array.Copy(records, 0, copy, head, copy.Length - head);
                return new DiagnosticLogPage(copy, (int)(first - copyFirst), matches, oldest,
                    sequence, upper, last, evicted, dropped, truncated);
            }
        }

        private static int TextBytes(string value) => (value?.Length ?? 0) * sizeof(char);

        private static string GetTopFrame(Exception exception)
        {
            if (exception?.StackTrace is not string stack)
                return null;
            var first = stack.AsSpan().TrimStart();
            var newline = first.IndexOfAny('\r', '\n');
            if (newline >= 0)
                first = first[..newline];
            return first[..Math.Min(first.Length, 512)].ToString();
        }

        private static IReadOnlyDictionary<string, object> CopyFields(IReadOnlyDictionary<string, object> fields, ref bool truncated)
        {
            if (fields == null || fields.Count == 0)
                return null;

            var copied = new Dictionary<string, object>(Math.Min(fields.Count, MaxFields), StringComparer.Ordinal);
            var visited = 0;
            foreach (var (key, value) in fields)
            {
                if (visited++ >= MaxFields)
                {
                    truncated = true;
                    break;
                }
                if (string.IsNullOrEmpty(key) || key.Length > IdentityLimit)
                {
                    truncated = true;
                    continue;
                }
                if (value is string text)
                {
                    copied[key] = DiagnosticLogRecord.Limit(text, 512);
                    truncated |= text.Length > 512;
                }
                else if (IsScalar(value))
                    copied[key] = value;
                else
                    truncated = true;
            }
            return new ReadOnlyDictionary<string, object>(copied);
        }

        private static bool IsScalar(object value) =>
            value is null or bool or byte or sbyte or short or ushort or int or uint or long or ulong or decimal
            || value is float f && float.IsFinite(f) || value is double d && double.IsFinite(d);
    }
}
