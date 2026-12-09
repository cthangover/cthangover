namespace Cthangover.Core.Mods.HotReload.Impls.Reload
{
    using System;
    using System.Diagnostics;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Runs one attach or reload through <see cref="ModHotReloadService"/> and projects the outcome; shared by
    /// <c>mod.attach</c> and <c>mod.reload</c>, which differ only in the options they accept.
    /// </summary>
    internal static class ModReloadRunner
    {
        /// <summary>Applies the change, marks the context changed/unsuccessful as the outcome says, and returns the reply.</summary>
        internal static async Task<ModReloadOutput> RunAsync(ModDevelopmentContext context, string mod, bool attach, bool checkpoint,
            bool discard, bool transfer, CancellationToken token)
        {
            var watch = Stopwatch.StartNew();
            var reload = await ModHotReloadService.ReloadDevelopmentAsync(context.Tree, mod, attach, checkpoint, discard, transfer, token);
            if (reload.Applied)
                context.MarkChanged();
            context.Succeeded = reload.Applied && reload.Leaked.Count == 0;
            return new ModReloadOutput
            {
                Applied = reload.Applied,
                Mod = mod,
                ActiveArtifacts = ModAssemblyLoader.ArtifactsOf(mod).ToArray(),
                ElapsedMs = watch.Elapsed.TotalMilliseconds,
                Loaded = (reload.Plan?.Load ?? Array.Empty<string>()).ToArray(),
                Unloaded = (reload.Plan?.Unload ?? Array.Empty<string>()).ToArray(),
                Kept = (reload.Plan?.Keep ?? Array.Empty<string>()).ToArray(),
                Leaked = reload.Leaked.ToArray(),
                Errors = reload.Errors.ToArray(),
                Lost = discard ? reload.DiscardedState.ToArray() : null,
                TransferredStateOwners = transfer ? reload.TransferredStateOwners.ToArray() : null,
            };
        }
    }
}
