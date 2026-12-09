namespace Cthangover.Core.Mods.HotReload.Impls.Quit
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Bootstrap;
    using Cthangover.Core.Scenes;
    using Godot;

    /// <summary>
    /// Authorizes a normal application shutdown while the dispatcher still owns the live game and the reply. The
    /// command only decides: unsaved data (registered documents, volatile gameplay state) refuses with
    /// <c>ok:false</c> unless the request explicitly accepts the loss. The exit itself happens in
    /// <see cref="CompleteAfterReply"/>, which the host calls only after the transport confirmed the successful reply
    /// was delivered — <see cref="RequiresConfirmedReply"/> makes the host refuse transports that cannot confirm
    /// (<c>reply_confirmation_required</c>), so an acknowledgement is never lost to the exit.
    /// </summary>
    public sealed class AppQuitCommand : ModDevelopmentCommand<AppQuitInput, AppQuitOutput>
    {
        /// <inheritdoc />
        public override string Name => "app.quit";

        /// <inheritdoc />
        public override string Description => "Requests normal application shutdown after the reply is delivered; requires operation_id. Unsaved data blocks it unless destroy_unsaved_data_and_accept_loss=true is supplied with explicit human consent.";

        /// <summary>The exit must follow a reply the caller is known to have received.</summary>
        public override bool RequiresConfirmedReply => true;

        /// <inheritdoc />
        public override Task<AppQuitOutput> ExecuteAsync(AppQuitInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            DevelopmentControl.Ensure();
            if (context.OperationId == null || !Guid.TryParse(context.OperationId, out _))
                throw new ArgumentException("missing envelope field 'operation_id': app.quit requires a new UUID operation_id so a lost reply can be checked with operation.status before retrying.");

            var scene = SceneManager.GetCurrentSceneName();
            var current = context.Tree.CurrentScene;
            var inGame = !string.IsNullOrEmpty(scene)
                && (current?.HasMeta("shell_kind") == true || current?.IsInGroup("main_event_chain") == true);
            var unsaved = UnsavedState.Describe().Concat(inGame ? UnsavedState.DescribeGameplay(scene) : Array.Empty<string>())
                .Distinct().ToArray();
            var accepted = unsaved.Length == 0 || input.DestroyUnsavedDataAndAcceptLoss;
            context.Succeeded = accepted;
            return Task.FromResult(new AppQuitOutput
            {
                Accepted = accepted,
                OperationId = context.OperationId,
                Unsaved = unsaved,
                Lost = accepted ? unsaved : Array.Empty<string>(),
                Code = accepted ? "shutdown_accepted" : "unsaved_state",
            });
        }

        /// <summary>Starts the ordinary application exit once the acknowledgement was delivered.</summary>
        public override void CompleteAfterReply(SceneTree tree) => ApplicationExit.Quit(tree);
    }
}
