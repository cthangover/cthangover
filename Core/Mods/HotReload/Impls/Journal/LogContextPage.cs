namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.Collections.Generic;
    using System.Text.Json.Nodes;

    /// <summary>A <c>log.query</c> page requested with <c>context</c> above zero: entries plus their neighbours.</summary>
    public sealed class LogContextPage : LogEntryPage
    {
        /// <summary>Nonmatching records adjacent to the entries, in record-row shape; at most 256.</summary>
        public List<JsonObject> Context { get; set; }

        /// <summary>Neighbours left out by the row or byte limit.</summary>
        public int ContextOmitted { get; set; }
    }
}
