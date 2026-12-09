namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Arguments of <c>log.query</c>: the shared interval and selectors plus the page shape. <c>counts_only</c>
    /// replaces the rows with counts and takes precedence over <c>collapse</c>; <c>context</c> applies only to an
    /// ordinary page, so combining it with either is refused.
    /// </summary>
    public sealed class LogQueryInput : LogSelectionInput
    {
        /// <summary>Most entries on the page.</summary>
        [Range(1, 256)]
        [Description("Most entries on the page.")]
        public int Max { get; init; } = 100;

        /// <summary>Counts by severity and category instead of rows.</summary>
        [Description("Return counts by severity and category instead of entries.")]
        public bool CountsOnly { get; init; }

        /// <summary>Groups repeats by severity, category, source mod and message.</summary>
        [Description("Group repeated messages by severity, category, source mod and message; rows gain count, first_seq and last_seq.")]
        public bool Collapse { get; init; }

        /// <summary>Neighbouring records returned around each match.</summary>
        [Range(0, 12)]
        [Description("Adjacent records per match, returned in context; only for an ordinary page.")]
        public int Context { get; init; }
    }
}
