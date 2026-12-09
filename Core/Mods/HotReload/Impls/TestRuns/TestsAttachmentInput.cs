namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>tests.attachment</c>.</summary>
    public sealed class TestsAttachmentInput
    {
        /// <summary>The run to read; the latest run when omitted.</summary>
        [Description("Run id; the latest run when omitted.")]
        public string RunId { get; init; }

        /// <summary>The report entry id from the table of contents.</summary>
        [JsonRequired]
        [Range(1, long.MaxValue)]
        [Description("Report entry id from tests.results view=toc.")]
        public long Id { get; init; }

        /// <summary>The content hash from the table of contents, verified before bytes are returned.</summary>
        [Description("Content SHA-256 from the table of contents.")]
        public string Sha256 { get; init; }

        /// <summary>First byte of the chunk.</summary>
        [Range(0, int.MaxValue)]
        public int Offset { get; init; }

        /// <summary>Chunk length in bytes, up to 512 KiB.</summary>
        [Range(1, 512 * 1024)]
        public int Length { get; init; } = 32 * 1024;
    }
}
