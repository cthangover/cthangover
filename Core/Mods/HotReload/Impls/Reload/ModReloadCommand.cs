namespace Cthangover.Core.Mods.HotReload.Impls.Reload
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Recompiles and replaces one loaded mod and its affected dependents through the ordinary mod lifecycle. A live
    /// gameplay scene owning nodes of a replaced assembly needs one of the exclusive treatments: a checkpoint, an
    /// in-memory state transfer, or — only with explicit human consent — discarding the unsaved runtime.
    /// </summary>
    public sealed class ModReloadCommand : ModDevelopmentCommand<ModReloadInput, ModReloadOutput>
    {
        /// <inheritdoc />
        public override string Name => "mod.reload";

        /// <inheritdoc />
        public override string Description => "Reloads one mod and its affected dependents; checkpoint=true saves and restores the live scene, transfer_live_state=true carries an in-memory package, destroy_unsaved_data_and_accept_loss=true (explicit human consent only) starts a fresh runtime without saving.";

        /// <inheritdoc />
        public override Task<ModReloadOutput> ExecuteAsync(ModReloadInput input, ModDevelopmentContext context, CancellationToken token)
        {
            if (input.DestroyUnsavedDataAndAcceptLoss && input.Checkpoint)
                throw new ArgumentException("destroy_unsaved_data_and_accept_loss=true cannot be combined with checkpoint=true: a checkpoint saves the scene the flag would discard. Send only one of them.");
            if (input.TransferLiveState && (input.Checkpoint || input.DestroyUnsavedDataAndAcceptLoss))
                throw new ArgumentException("transfer_live_state=true is exclusive: it cannot be combined with checkpoint=true or destroy_unsaved_data_and_accept_loss=true. Send only one of them.");
            return ModReloadRunner.RunAsync(context, input.Mod, attach: false, input.Checkpoint, input.DestroyUnsavedDataAndAcceptLoss,
                input.TransferLiveState, token);
        }
    }
}
