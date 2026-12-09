namespace Cthangover.Core.Mods.HotReload.Impls.Reload
{
    using System.ComponentModel;

    /// <summary>
    /// Arguments of <c>mod.reload</c>. <c>checkpoint</c>, <c>transfer_live_state</c> and
    /// <c>destroy_unsaved_data_and_accept_loss</c> are mutually exclusive ways to treat a live gameplay scene.
    /// </summary>
    public sealed class ModReloadInput : ModAttachInput
    {
        /// <summary>Carry the live scene state across in memory.</summary>
        [Description("Carry an in-memory state package to the replacement when every affected mod opts in at matching versions; excludes checkpoint and the loss flag.")]
        public bool TransferLiveState { get; init; }

        /// <summary>Explicit, human-authorized acceptance that unsaved runtime data is destroyed.</summary>
        [Description("Replace a live gameplay scene with a fresh runtime without saving. Set it only with explicit human consent for this request; never infer it. Excludes checkpoint.")]
        public bool DestroyUnsavedDataAndAcceptLoss { get; init; }
    }
}
