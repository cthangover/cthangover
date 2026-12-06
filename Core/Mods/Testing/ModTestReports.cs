using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using Cthangover.Core.Utils;

namespace Cthangover.Core.Mods.Testing
{
    /// <summary>Publishes detached metrics and report data for a single test execution.</summary>
    public sealed class ModTestReports : IDisposable
    {
        private const int LabelLimit = 192;
        private const int ColumnLimit = 32;
        private const int RowLimit = 32768;
        private const int TableStringLimit = 1024;
        private static readonly SemaphoreSlim encoders = new(4);
        internal static ModTestReports Disabled { get; } = new(null, null);
        private readonly AsyncLocal<string> currentStep = new();
        private readonly ModTestDataStore store;
        private readonly ModTestDataStore.CaseState scope;

        internal ModTestReports(ModTestDataStore store, ModTestDataStore.CaseState scope)
        {
            this.store = store;
            this.scope = scope;
        }

        /// <summary>Labels reports and diagnostic logs published before this scope is disposed.</summary>
        public IDisposable BeginStep(string name)
        {
            CheckLabel(name, nameof(name));
            return new Step(this, name);
        }

        /// <summary>Publishes a finite scalar and records whether it violates either specified bound.</summary>
        public bool Metric(string name, double value, string unit = null, double? maximum = null,
            double? minimum = null, int schemaVersion = 1, long? frame = null)
        {
            if (store == null || scope.Completed) return false;
            CheckLabel(name, nameof(name));
            if (unit != null) CheckLabel(unit, nameof(unit));
            if (!double.IsFinite(value) || (maximum.HasValue && !double.IsFinite(maximum.Value))
                || (minimum.HasValue && !double.IsFinite(minimum.Value)) || minimum > maximum)
                throw new ArgumentOutOfRangeException(nameof(value), "Expected finite metric values and ordered limits.");
            var header = Header(name, "metric", schemaVersion, frame) with
            {
                Value = value, Unit = unit, Maximum = maximum, Minimum = minimum,
                Violates = value > maximum || value < minimum
            };
            return store.Store(scope, header, null);
        }

        /// <summary>Publishes rows of numbers and nulls with an ordered schema named by the producer.</summary>
        public bool Series(string name, IReadOnlyList<string> columns, JsonArray samples,
            int schemaVersion = 1, long? frame = null)
            => Matrix(name, columns, samples, "series", schemaVersion, frame);

        /// <summary>Publishes rows of numbers, flags, short strings or nulls with distinct columns.</summary>
        public bool Table(string name, IReadOnlyList<string> columns, JsonArray rows,
            int schemaVersion = 1, long? frame = null)
            => Matrix(name, columns, rows, "table", schemaVersion, frame);

        private bool Matrix(string name, IReadOnlyList<string> columns, JsonArray rows,
            string kind, int schemaVersion, long? frame)
        {
            if (store == null || scope.Completed) return false;
            var header = Header(name, kind, schemaVersion, frame);
            ArgumentNullException.ThrowIfNull(columns);
            ArgumentNullException.ThrowIfNull(rows);
            if (columns.Count is < 1 or > ColumnLimit)
                throw new ArgumentOutOfRangeException(nameof(columns));
            var names = columns.ToArray();
            foreach (var column in names) CheckLabel(column, nameof(columns));
            if (names.Distinct(StringComparer.Ordinal).Count() != names.Length)
                throw new ArgumentException("Report columns must be distinct.", nameof(columns));
            header = header with { RowCount = rows.Count };
            if (rows.Count > RowLimit)
                return Reject(header, "row_limit", 0);
            if (!encoders.Wait(0)) return Reject(header, "encoder_busy", 0);
            try
            {
                var buffer = new DataBuffer(store.PayloadLimit);
                using (var writer = new Utf8JsonWriter(buffer))
                {
                    writer.WriteStartObject();
                    writer.WriteStartArray("columns");
                    foreach (var column in names) writer.WriteStringValue(column);
                    writer.WriteEndArray();
                    writer.WriteStartArray("rows");
                    foreach (var row in rows)
                    {
                        if (row is not JsonArray cells || cells.Count != names.Length)
                            throw new ArgumentException("Each report row must match the column count.", nameof(rows));
                        writer.WriteStartArray();
                        foreach (var cell in cells) WriteCell(writer, cell, kind);
                        writer.WriteEndArray();
                    }
                    writer.WriteEndArray();
                    writer.WriteEndObject();
                }
                return Put(header, buffer.ToArray(), "application/json");
            }
            catch (PayloadLimitException)
            {
                return Reject(header, "payload_limit", 0);
            }
            finally
            {
                encoders.Release();
            }
        }

        private static void WriteCell(Utf8JsonWriter writer, JsonNode cell, string matrixKind)
        {
            var kind = cell?.GetValueKind() ?? JsonValueKind.Null;
            switch (kind)
            {
                case JsonValueKind.Null:
                    writer.WriteNullValue();
                    return;
                case JsonValueKind.Number:
                    cell.WriteTo(writer);
                    return;
                case JsonValueKind.True or JsonValueKind.False when matrixKind == "table":
                    writer.WriteBooleanValue(kind == JsonValueKind.True);
                    return;
                case JsonValueKind.String when matrixKind == "table" && cell is JsonValue value
                    && value.TryGetValue<string>(out string text) && text.Length <= TableStringLimit:
                    writer.WriteStringValue(text);
                    return;
                default:
                    throw new ArgumentException("Unsupported cell content for " + matrixKind + ".", nameof(cell));
            }
        }

        /// <summary>Publishes a JSON document without retaining the caller's mutable object.</summary>
        public bool Json(string name, JsonNode value, int schemaVersion = 1, long? frame = null)
        {
            if (store == null || scope.Completed) return false;
            var header = Header(name, "json", schemaVersion, frame);
            if (!encoders.Wait(0)) return Reject(header, "encoder_busy", 0);
            try
            {
                var buffer = new DataBuffer(store.PayloadLimit);
                using (var writer = new Utf8JsonWriter(buffer, new JsonWriterOptions { MaxDepth = 32 }))
                {
                    if (value == null) writer.WriteNullValue();
                    else value.WriteTo(writer);
                }
                return Put(header, buffer.ToArray(), "application/json");
            }
            catch (PayloadLimitException)
            {
                return Reject(header, "payload_limit", 0);
            }
            finally
            {
                encoders.Release();
            }
        }

        /// <summary>Copies an already encoded attachment into the report store, without re-encoding it.</summary>
        public bool Blob(string name, ReadOnlySpan<byte> bytes, string contentType,
            int schemaVersion = 1, long? frame = null)
        {
            if (store == null || scope.Completed) return false;
            CheckLabel(contentType, nameof(contentType));
            var header = Header(name, "blob", schemaVersion, frame) with { ContentType = contentType };
            if (bytes.Length > store.PayloadLimit) return Reject(header, "payload_limit", bytes.Length);
            if (!encoders.Wait(0)) return Reject(header, "encoder_busy", bytes.Length);
            try
            {
                return Put(header, bytes.ToArray(), contentType);
            }
            finally
            {
                encoders.Release();
            }
        }

        private ModTestDataStore.Entry Header(string name, string kind, int schemaVersion, long? frame)
        {
            CheckLabel(name, nameof(name));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(schemaVersion);
            var diagnostic = DiagnosticScope.Current;
            return new ModTestDataStore.Entry(0, scope.Run.Id, scope.Suite, scope.Test, currentStep.Value,
                DateTimeOffset.UtcNow, frame, name, kind, "retained", null, schemaVersion, 0,
                null, null, null, null, null, null, null, false, scope.Suite, diagnostic?.OperationId,
                diagnostic?.Late == true);
        }

        private bool Put(ModTestDataStore.Entry header, byte[] payload, string contentType)
            => store.Store(scope, header with
            {
                ContentType = contentType,
                Sha256 = Convert.ToHexString(SHA256.HashData(payload)),
                SizeBytes = payload.Length
            }, payload);

        private bool Reject(ModTestDataStore.Entry header, string reason, int size)
            => store.Store(scope, header with { Reason = reason, SizeBytes = size }, null);

        internal void Complete() => store?.Complete(scope);

        /// <summary>Closes this publisher while retaining its admitted report data.</summary>
        public void Dispose() => Complete();

        internal static void CheckLabel(string label, string parameter)
        {
            if (string.IsNullOrWhiteSpace(label) || label.Length > LabelLimit)
                throw new ArgumentException($"Expected a non-empty label of at most {LabelLimit} characters.", parameter);
        }

        private sealed class Step : IDisposable
        {
            private readonly ModTestReports owner;
            private readonly string previous;
            private readonly IDisposable diagnostic;
            private bool disposed;

            internal Step(ModTestReports owner, string name)
            {
                this.owner = owner;
                previous = owner.currentStep.Value;
                owner.currentStep.Value = name;
                diagnostic = DiagnosticScope.Enter(sourceMod: owner.scope?.Suite, runId: owner.scope?.Run.Id,
                    testId: owner.scope?.Test, stepId: name);
            }

            public void Dispose()
            {
                if (disposed) return;
                disposed = true;
                diagnostic.Dispose();
                owner.currentStep.Value = previous;
            }
        }

        private sealed class PayloadLimitException : Exception;

        // A serializer may ask for a large block before writing anything. Reject that request
        // before allocating, rather than serialize an arbitrarily large value and check afterwards.
        private sealed class DataBuffer(int limit) : IBufferWriter<byte>
        {
            private byte[] buffer = Array.Empty<byte>();
            private int written;

            public void Advance(int count)
            {
                if (count < 0 || count > buffer.Length - written)
                    throw new ArgumentOutOfRangeException(nameof(count));
                written += count;
            }

            public Memory<byte> GetMemory(int sizeHint = 0)
            {
                Ensure(sizeHint);
                return buffer.AsMemory(written);
            }

            public Span<byte> GetSpan(int sizeHint = 0)
            {
                Ensure(sizeHint);
                return buffer.AsSpan(written);
            }

            private void Ensure(int sizeHint)
            {
                sizeHint = Math.Max(1, sizeHint);
                if (sizeHint > limit - written) throw new PayloadLimitException();
                var required = written + sizeHint;
                if (required <= buffer.Length) return;
                Array.Resize(ref buffer, Math.Min(limit, Math.Max(required, Math.Max(256, buffer.Length * 2))));
            }

            internal byte[] ToArray() => buffer.AsSpan(0, written).ToArray();
        }
    }
}
