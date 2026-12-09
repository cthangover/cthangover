namespace Cthangover.Core.Mods.HotReload.Impls.Assets
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>assets.refresh</c>.</summary>
    public sealed class AssetsRefreshInput
    {
        /// <summary>Active mod whose assets changed.</summary>
        [JsonRequired]
        [RegularExpression(ModIdArgument.Pattern)]
        [Description("Active mod whose asset files changed.")]
        public string Mod { get; init; }

        /// <summary>One changed file, relative to the mod.</summary>
        [MinLength(1)]
        [Description("Mod-relative path of one changed file with forward slashes (no '.', '..', drive or backslash); omit to refresh the whole mod.")]
        public string Path { get; init; }
    }
}
