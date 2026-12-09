namespace Cthangover.Core.Mods.HotReload.Impls.Catalog
{
    /// <summary>Result of <c>describe</c> without <c>name</c>: one page of matching commands.</summary>
    public sealed class CommandSearchPage : DescribeOutput
    {
        /// <summary>Matching commands of this page.</summary>
        public CommandRow[] Entries { get; init; }

        /// <summary>All matching commands.</summary>
        public int Total { get; init; }

        /// <summary>Offset of the next page, or null when this is the last.</summary>
        public int? NextOffset { get; init; }
    }
}
