namespace Cthangover.Core.Mods.HotReload.Impls.Diagnose
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>Arguments of <c>diagnose</c>.</summary>
    public sealed class DiagnoseInput
    {
        /// <summary>Mod whose state and compilation cache to add.</summary>
        [RegularExpression(ModIdArgument.Pattern)]
        [Description("Mod id; adds its registration state and compilation cache facts and narrows the errors to it.")]
        public string Mod { get; init; }

        /// <summary>Error cursor.</summary>
        [Range(0, long.MaxValue)]
        [Description("Read warnings and errors after this sequence; pass the previous reply's next.")]
        public long? Since { get; init; }

        /// <summary>Error page size.</summary>
        [Range(1, 100)]
        [Description("Maximum warning/error records to return.")]
        public int Limit { get; init; } = 8;
    }
}
