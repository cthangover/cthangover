using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Cthangover.Core.Mods.Testing;
using Xunit;

namespace Engine.Tests.Mods
{
    public sealed class ModTestDataStoreTests
    {
        [Fact]
        public async Task ExposesOnlyHeadersAndKeepsAStablePagingBoundary()
        {
            var store = new ModTestDataStore();
            using var reports = store.OpenCase("run", "suite", "case");
            using (reports.BeginStep("panorama"))
            {
                await Task.Yield();
                Assert.True(reports.Metric("gpu.p95", 28, "ms", maximum: 27, frame: 15));
                Assert.True(reports.Metric("gpu.max", 19, "ms", maximum: 27));
            }
            Assert.True(reports.Json("panorama", new JsonObject { ["x"] = 3 }));
            var page = store.List("run", limit: 1, step: "panorama", name: "gpu.*");
            var header = Assert.Single(page.Entries);
            Assert.Equal(15, header.Frame);
            Assert.Equal(28, header.Value);
            Assert.True(header.Violates);
            Assert.Equal("panorama", header.Step);
            Assert.Equal(header.Id, page.Next);
            Assert.True(reports.Metric("gpu.extra", 38, "ms", maximum: 27));
            page = store.List("run", page.Next.Value, 1, step: "panorama", throughId: page.ThroughId);
            Assert.Equal("gpu.max", Assert.Single(page.Entries).Name);
            Assert.Null(page.Next);
            var violation = Assert.Single(store.List("run", step: "panorama", violationsOnly: true).Entries);
            Assert.Equal("gpu.p95", violation.Name);
        }

        [Fact]
        public void MatrixSelectionAndNearestRankExcludeMissingAndNonNumericValues()
        {
            var store = new ModTestDataStore();
            using var reports = store.OpenCase("run", "suite", "case");
            var rows = new JsonArray();
            for (var i = 1; i <= 20; i++) rows.Add(new JsonArray(i, i, "visible"));
            rows.Add(new JsonArray(21, null, "empty"));
            rows.Add(new JsonArray(22, "not a measurement", "visible"));
            Assert.True(reports.Table("frames", new[] { "frame", "elapsed", "tag" }, rows));
            rows[3][1] = 9000;
            var id = Assert.Single(store.List("run").Entries).Id;
            var subset = store.Select(id, offset: 2, limit: 2, columns: new[] { "elapsed", "frame" });
            Assert.Equal("elapsed", subset.Data.Value.GetProperty("columns")[0].GetString());
            Assert.Equal(4, subset.Data.Value.GetProperty("rows")[1][0].GetInt32());
            Assert.Equal(4, subset.NextOffset);
            var statistics = store.Aggregate(id, "elapsed");
            Assert.Equal(20, statistics.Count);
            Assert.Equal(1, statistics.Min);
            Assert.Equal(10.5, statistics.Average);
            Assert.Equal(19, statistics.P95);
            Assert.Equal(20, statistics.Max);
            Assert.Throws<ArgumentException>(() => store.Select(id, columns: new[] { "absent" }));
        }

        [Fact]
        public void BlobChunksAreBoundToHashAndToDetachedBytes()
        {
            var store = new ModTestDataStore();
            using var reports = store.OpenCase("run", "suite", "case");
            var image = Enumerable.Range(0, 40_000).Select(i => (byte)(i % 251)).ToArray();
            var sha = Convert.ToHexString(SHA256.HashData(image));
            Assert.True(reports.Blob("viewport", image, "image/png"));
            image[0] = 255;
            var header = Assert.Single(store.List("run").Entries);
            Assert.Equal(sha, header.Sha256);
            Assert.Null(store.Select(header.Id).Data);
            var first = store.ReadBlob(header.Id, sha);
            var last = store.ReadBlob(header.Id, sha, first.NextOffset.Value);
            Assert.Null(last.NextOffset);
            Assert.Equal(sha, Convert.ToHexString(SHA256.HashData(first.Bytes.Concat(last.Bytes).ToArray())));
            Assert.Throws<ArgumentException>(() => store.ReadBlob(header.Id, new string('0', 64)));
        }

        [Fact]
        public void RetainsActiveEntriesAndReportsRejectedAndEvictedData()
        {
            var store = new ModTestDataStore(byteLimit: 5200, entryLimit: 8, caseByteLimit: 2400, caseEntryLimit: 4);
            using var first = store.OpenCase("one", "suite", "case");
            Assert.True(first.Blob("first", new byte[1900], "application/octet-stream"));
            Assert.False(first.Blob("rejected", new byte[601], "application/octet-stream"));
            Assert.Equal("rejected", store.List("one").Entries[1].State);
            using var other = store.OpenCase("two", "suite", "case");
            Assert.False(other.Blob("rejected", new byte[1800], "application/octet-stream"));
            Assert.False(store.ReleaseRun("one"));
            first.Dispose();
            Assert.True(other.Blob("kept", new byte[1800], "application/octet-stream"));
            var page = store.List("one");
            Assert.Equal("evicted", page.Entries[0].State);
            Assert.True(page.HistoryTruncated);
            Assert.Equal(2, page.DroppedCount);
            Assert.Equal(2501, page.DroppedBytes);
            Assert.False(first.Metric("late result", 5));
            Assert.True(store.ReleaseRun("one"));
            Assert.True(store.ReleaseRun("one"));
            Assert.Null(store.List("one"));
        }

        [Fact]
        public void RejectsOversizedJsonBeforeRetainingItAndKeepsSmallScalars()
        {
            var store = new ModTestDataStore(caseByteLimit: 4096);
            using var reports = store.OpenCase("run", "suite", "case");
            Assert.False(reports.Json("big", JsonValue.Create(new string('x', 8192))));
            Assert.True(reports.Metric("duration", 12, "ms"));
            var page = store.List("run");
            Assert.Equal("payload_limit", page.Entries[0].Reason);
            Assert.Equal("retained", page.Entries[1].State);
            Assert.Equal(1, page.DroppedCount);
            Assert.Equal(1, page.DropsOfUnknownSize);
            Assert.Equal(0, page.DroppedBytes);
        }

        [Fact]
        public void KeepsACaseSlotForItsFinalMetricWhenSeriesFillTheRegularBudget()
        {
            var store = new ModTestDataStore(caseEntryLimit: 16);
            using var reports = store.OpenCase("run", "suite", "case");
            for (var index = 0; index < 15; index++)
                Assert.True(reports.Series($"sample-{index}", new[] { "only" }, new JsonArray(new JsonArray(index))));
            Assert.False(reports.Series("one too many", new[] { "only" }, new JsonArray(new JsonArray(15))));
            Assert.True(reports.Metric("p95", 12, "ms"));
            var page = store.List("run");
            Assert.Equal(16, page.Entries.Length);
            Assert.Equal("metric", page.Entries[^1].Kind);
            Assert.Equal(1, page.DroppedCount);
        }
    }
}
