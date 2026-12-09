namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary><c>area=mod</c>: one registered mod, or a page over all registered mods.</summary>
    public sealed class InspectModInput : InspectPageInput
    {
        /// <summary>Mod to report.</summary>
        [RegularExpression(ModIdPattern)]
        [Description("Mod id; reports that mod instead of a page.")]
        public string Mod { get; init; }
    }
}
