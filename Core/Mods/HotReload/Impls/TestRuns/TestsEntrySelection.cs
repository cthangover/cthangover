namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using System.Text.Json;
    using Cthangover.Core.Mods.Testing;

    /// <summary><c>view=entry</c>: a bounded detached selection of one report entry.</summary>
    public sealed class TestsEntrySelection : TestsResultsOutput
    {
        /// <summary>The entry header.</summary>
        public ModTestDataStore.Entry Entry { get; init; }

        /// <summary>The selected content; read oversized documents by hash through <c>tests.attachment</c>.</summary>
        public JsonElement? Data { get; init; }

        /// <summary>Next row offset, or null when the selection reached the end.</summary>
        public int? NextOffset { get; init; }

        /// <summary>The selection was cut by its size budget.</summary>
        public bool Truncated { get; init; }

        /// <summary>Copies a report store selection.</summary>
        internal static TestsEntrySelection From(ModTestDataStore.Selection selection) => new()
        {
            Entry = selection.Entry, Data = selection.Data, NextOffset = selection.NextOffset, Truncated = selection.Truncated,
        };
    }
}
