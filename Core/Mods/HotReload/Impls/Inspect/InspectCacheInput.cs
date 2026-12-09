namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary><c>area=cache</c>: compilation cache decisions of one mod, or a page over all mods.</summary>
    public sealed class InspectCacheInput : InspectPageInput
    {
        /// <summary>Mod whose compilation artifact and decision to report.</summary>
        [RegularExpression(ModIdPattern)]
        [Description("Mod id; reports that mod's compiled artifact and cache decision instead of a page.")]
        public string Mod { get; init; }
    }
}
