namespace Cthangover.Core.Mods.HotReload.Impls.Catalog
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Arguments of <c>describe</c>. With <c>name</c> it returns that command's contract (kernel unless <c>mod</c>
    /// names the provider); otherwise it searches by <c>query</c> with paging. The two uses do not mix: <c>query</c>,
    /// <c>offset</c> and <c>limit</c> are refused together with <c>name</c>, which is why paging has no schema default.
    /// </summary>
    public sealed class DescribeInput
    {
        /// <summary>Exact command name.</summary>
        [MinLength(1)]
        [Description("Exact command name; returns its input and output JSON schemas. Add mod for a mod command.")]
        public string Name { get; init; }

        /// <summary>Provider of the command(s).</summary>
        [RegularExpression(ModIdArgument.Pattern)]
        [Description("Providing mod id: the owner of name, or the only owner searched.")]
        public string Mod { get; init; }

        /// <summary>Search words.</summary>
        [Description("Space-separated words that must all occur in a command's name, owner or description (search only).")]
        public string Query { get; init; }

        /// <summary>Page start.</summary>
        [Range(0, int.MaxValue)]
        [Description("Search page start (search only); 0 when omitted.")]
        public int? Offset { get; init; }

        /// <summary>Page size.</summary>
        [Range(1, 100)]
        [Description("Search page size (search only); 20 when omitted.")]
        public int? Limit { get; init; }
    }
}
