namespace Cthangover.Core.Mods.HotReload.Impls.Assets
{
    /// <summary>Result of <c>assets.refresh</c>.</summary>
    public sealed class AssetsRefreshOutput
    {
        /// <summary>The mod as sent.</summary>
        public string Mod { get; init; }

        /// <summary>The path as sent, or null for the whole mod.</summary>
        public string Path { get; init; }

        /// <summary>Live textures whose owners refreshed their representation.</summary>
        public int LiveTextures { get; init; }
    }
}
