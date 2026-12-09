namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary><c>area=resource</c>: registered texture or shader lookups and whether each is cached.</summary>
    public sealed class InspectResourceInput : InspectPageInput
    {
        /// <summary>Which resource registry to read.</summary>
        public InspectResourceKind Kind { get; init; } = InspectResourceKind.Texture;

        /// <summary>Exact resource key.</summary>
        [Description("Exact resource key (case-insensitive).")]
        public string Key { get; init; }

        /// <summary>Only resources of this mod.</summary>
        [RegularExpression(ModIdPattern)]
        [Description("Only resources provided by this mod.")]
        public string Mod { get; init; }
    }
}
