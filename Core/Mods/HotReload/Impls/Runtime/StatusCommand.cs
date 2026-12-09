namespace Cthangover.Core.Mods.HotReload.Impls.Runtime
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Reports process identity, boot phase, scene and active mods. It is the one command admitted both during test
    /// runs and during transitions, so a client can always tell what the process is doing.
    /// </summary>
    public sealed class StatusCommand : ModDevelopmentCommand<StatusInput, RuntimeStatus>
    {
        /// <inheritdoc />
        public override string Name => "status";

        /// <inheritdoc />
        public override string Description => "Reads process identity, boot phase, active game and scene, pause state, legacy-pipe connection count and active mods.";

        /// <summary>A read-only probe admitted during test runs and transitions alike.</summary>
        public override ModDevelopmentAvailability Availability
            => ModDevelopmentAvailability.DuringTestRun | ModDevelopmentAvailability.DuringTransition;

        /// <inheritdoc />
        public override Task<RuntimeStatus> ExecuteAsync(StatusInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(RuntimeQuery.Status(context.Tree));
    }
}
