namespace Cthangover.Core.Mods.HotReload.Impls.LaunchArgs
{
    /// <summary>Result of <c>args.catalog</c>.</summary>
    public sealed class ArgsCatalogOutput
    {
        /// <summary>Registered parameters ordered by key (one entry when <c>key</c> was given).</summary>
        public LaunchParameterEntry[] Parameters { get; init; }
    }
}
