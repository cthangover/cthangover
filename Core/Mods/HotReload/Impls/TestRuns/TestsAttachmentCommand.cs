namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System;
    using System.Diagnostics;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Testing;

    /// <summary>
    /// Reads a hash-verified chunk of a report attachment. Large frames are read in several chunks by continuing
    /// from the returned <c>next_offset</c>.
    /// </summary>
    public sealed class TestsAttachmentCommand : ModDevelopmentCommand<TestsAttachmentInput, TestsAttachmentOutput>
    {
        /// <inheritdoc />
        public override string Name => "tests.attachment";

        /// <inheritdoc />
        public override string Description => "Reads a Base64 chunk of a report attachment by entry id and SHA-256, with the next byte offset.";

        /// <summary>A read-only observer of the active run.</summary>
        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTestRun;

        /// <inheritdoc />
        public override Task<TestsAttachmentOutput> ExecuteAsync(TestsAttachmentInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            DevelopmentControl.Ensure();
            var run = TestRunCommandSupport.RequireRun(input.RunId);
            TestRunCommandSupport.EnsureBelongs(run, input.Id);
            var chunk = ModTestDataStore.Shared.ReadBlob(input.Id, input.Sha256, input.Offset, input.Length)
                ?? throw new ArgumentException($"Attachment {input.Id} is unknown or expired, or its sha256 does not match.");
            var started = Stopwatch.GetTimestamp();
            var bytes = Convert.ToBase64String(chunk.Bytes);
            double? encoding = context.IoTiming ? Stopwatch.GetElapsedTime(started).TotalMilliseconds : null;
            return Task.FromResult(TestsAttachmentOutput.From(chunk, bytes, encoding));
        }
    }
}
