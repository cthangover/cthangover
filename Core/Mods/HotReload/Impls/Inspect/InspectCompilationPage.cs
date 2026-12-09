namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    /// <summary>A page of compilation cache states (<c>area=cache</c> without <c>mod</c>) and the cache location.</summary>
    public sealed class InspectCompilationPage : InspectPage<ModCompilationState>
    {
        /// <summary>The assembly cache directory.</summary>
        public string Root { get; init; }

        /// <summary>Whether the assembly cache is enabled in the mod configuration.</summary>
        public bool Enabled { get; init; }
    }
}
