namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.Collections.Generic;

    /// <summary>A <c>log.query</c> result requested with <c>counts_only</c>: counts instead of rows.</summary>
    public sealed class LogCountPage : LogQueryOutput
    {
        /// <summary>Matches per severity.</summary>
        public LogLevelCounts Levels { get; set; }

        /// <summary>Matches per category, keyed by the category as logged; at most 32 categories within the byte budget.</summary>
        public Dictionary<string, int> Categories { get; set; }

        /// <summary>Matches whose category did not fit the category limit or the byte budget.</summary>
        public int CategoryRowsOmitted { get; set; }
    }
}
