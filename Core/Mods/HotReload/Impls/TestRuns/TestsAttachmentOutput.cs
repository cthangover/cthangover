namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.Text.Json.Serialization;
    using Cthangover.Core.Mods.Testing;

    /// <summary>One verified byte slice of a report entry, Base64-encoded.</summary>
    public sealed class TestsAttachmentOutput
    {
        /// <summary>The report entry id.</summary>
        public long Id { get; init; }

        /// <summary>The verified content hash.</summary>
        public string Sha256 { get; init; }

        /// <summary>MIME type of the content.</summary>
        public string ContentType { get; init; }

        /// <summary>First byte of this chunk.</summary>
        public int Offset { get; init; }

        /// <summary>The chunk, Base64-encoded.</summary>
        public string Bytes { get; init; }

        /// <summary>Offset of the next chunk, or null after the last one.</summary>
        public int? NextOffset { get; init; }

        /// <summary>Content size in bytes.</summary>
        public int TotalBytes { get; init; }

        /// <summary>With the envelope's <c>io_timing</c>: milliseconds spent on Base64 conversion.</summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? EncodingMs { get; init; }

        /// <summary>Copies a report store chunk; <paramref name="encodingMs"/> is null unless timing was requested.</summary>
        internal static TestsAttachmentOutput From(ModTestDataStore.BlobChunk chunk, string bytes, double? encodingMs) => new()
        {
            Id = chunk.Id, Sha256 = chunk.Sha256, ContentType = chunk.ContentType, Offset = chunk.Offset, Bytes = bytes,
            NextOffset = chunk.NextOffset, TotalBytes = chunk.TotalBytes, EncodingMs = encodingMs,
        };
    }
}
