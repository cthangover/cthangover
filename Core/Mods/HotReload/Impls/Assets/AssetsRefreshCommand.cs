namespace Cthangover.Core.Mods.HotReload.Impls.Assets
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>Refreshes resource lookup after asset file changes and lets owners update their live representations.</summary>
    public sealed class AssetsRefreshCommand : ModDevelopmentCommand<AssetsRefreshInput, AssetsRefreshOutput>
    {
        /// <inheritdoc />
        public override string Name => "assets.refresh";

        /// <inheritdoc />
        public override string Description => "Refreshes resource lookup after asset file changes of an active mod and lets owners refresh their live representations; optional mod-relative path.";

        /// <inheritdoc />
        public override Task<AssetsRefreshOutput> ExecuteAsync(AssetsRefreshInput input, ModDevelopmentContext context, CancellationToken token)
        {
            ModIdArgument.EnsureLoaded(input.Mod);
            var path = input.Path;
            if (path != null && (path.Contains('\\') || path.Contains(':') || path.Split('/').Any(part => part is "" or "." or "..")))
                throw new ArgumentException($"field 'path' received \"{path}\"; use a mod-relative path with forward slashes and no empty, '.' or '..' segments, drive letters or backslashes, e.g. ui/icon.png.");
            var refreshed = ModManager.Instance.RefreshDevelopmentAssets(input.Mod, path);
            context.MarkChanged();
            return Task.FromResult(new AssetsRefreshOutput { Mod = input.Mod, Path = path, LiveTextures = refreshed });
        }
    }
}
