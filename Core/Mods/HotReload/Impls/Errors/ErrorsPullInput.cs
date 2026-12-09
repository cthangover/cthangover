namespace Cthangover.Core.Mods.HotReload.Impls.Errors
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>Arguments of <c>errors.pull</c>.</summary>
    public sealed class ErrorsPullInput
    {
        /// <summary>Cursor: read records after this sequence.</summary>
        [Range(0, long.MaxValue)]
        [Description("Read records after this sequence; pass the previous reply's next. Omit for the newest tail.")]
        public long? Since { get; init; }

        /// <summary>Page size.</summary>
        [Range(1, 512)]
        [Description("Maximum records to return.")]
        public int Max { get; init; } = 200;

        /// <summary>Lowest severity.</summary>
        [Description("Lowest severity to return.")]
        public ErrorsPullLevel Level { get; init; } = ErrorsPullLevel.Warning;

        /// <summary>Only records of this mod.</summary>
        [RegularExpression(ModIdArgument.Pattern)]
        [Description("Only compiler diagnostics of this mod, or other records whose message mentions it.")]
        public string Mod { get; init; }
    }
}
