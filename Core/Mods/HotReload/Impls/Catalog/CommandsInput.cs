namespace Cthangover.Core.Mods.HotReload.Impls.Catalog
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>Arguments of <c>commands</c>.</summary>
    public sealed class CommandsInput
    {
        /// <summary>Only the commands of this provider.</summary>
        [RegularExpression(ModIdArgument.Pattern)]
        [Description("Only commands provided by this mod; omit for every owner, the kernel included.")]
        public string Mod { get; init; }
    }
}
