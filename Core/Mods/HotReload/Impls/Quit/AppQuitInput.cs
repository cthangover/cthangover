namespace Cthangover.Core.Mods.HotReload.Impls.Quit
{
    using System.ComponentModel;

    /// <summary>Arguments of <c>app.quit</c>; the envelope must also carry a UUID <c>operation_id</c>.</summary>
    public sealed class AppQuitInput
    {
        /// <summary>Explicit, human-authorized acceptance that unsaved data is destroyed.</summary>
        [Description("Close even though unsaved data exists and accept its loss. Set it only with explicit human consent for this request; never infer it.")]
        public bool DestroyUnsavedDataAndAcceptLoss { get; init; }
    }
}
