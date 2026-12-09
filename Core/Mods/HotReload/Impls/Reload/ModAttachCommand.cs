namespace Cthangover.Core.Mods.HotReload.Impls.Reload
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>Loads an installed folder mod and its affected dependencies into the running game.</summary>
    public sealed class ModAttachCommand : ModDevelopmentCommand<ModAttachInput, ModReloadOutput>
    {
        /// <inheritdoc />
        public override string Name => "mod.attach";

        /// <inheritdoc />
        public override string Description => "Stages one installed development mod and its affected dependencies into the running game; checkpoint=true saves and restores the live scene.";

        /// <inheritdoc />
        public override Task<ModReloadOutput> ExecuteAsync(ModAttachInput input, ModDevelopmentContext context, CancellationToken token)
            => ModReloadRunner.RunAsync(context, input.Mod, attach: true, input.Checkpoint, discard: false, transfer: false, token);
    }
}
