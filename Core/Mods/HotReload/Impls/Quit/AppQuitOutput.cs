namespace Cthangover.Core.Mods.HotReload.Impls.Quit
{
    /// <summary>
    /// Result of <c>app.quit</c>: acceptance (<c>ok:true</c>, code <c>shutdown_accepted</c>) or the unsaved state that
    /// blocks it (<c>ok:false</c>, code <c>unsaved_state</c>). Acceptance means shutdown starts after this reply was
    /// delivered, not that the process has exited.
    /// </summary>
    public sealed class AppQuitOutput
    {
        /// <summary>Whether shutdown was accepted.</summary>
        public bool Accepted { get; init; }

        /// <summary>The request's operation id.</summary>
        public string OperationId { get; init; }

        /// <summary>Descriptions of unsaved documents and volatile gameplay state.</summary>
        public string[] Unsaved { get; init; }

        /// <summary>What will be lost: <see cref="Unsaved"/> when accepted, otherwise empty.</summary>
        public string[] Lost { get; init; }

        /// <summary><c>shutdown_accepted</c> or <c>unsaved_state</c>.</summary>
        public string Code { get; init; }
    }
}
