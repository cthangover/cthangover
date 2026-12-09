namespace Cthangover.Core.Mods.HotReload.Impls.LaunchArgs
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>Arguments of <c>args.catalog</c>.</summary>
    public sealed class ArgsCatalogInput
    {
        /// <summary>Only this parameter.</summary>
        [MinLength(1)]
        [Description("Exact parameter key without dashes, e.g. allow-debug-scripts; omit for every parameter.")]
        public string Key { get; init; }
    }
}
