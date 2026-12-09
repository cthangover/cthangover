namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>Stops a property's tween or sine motion, holding the value it reached.</summary>
    public sealed class NodeMotionStopCommand : ModDevelopmentCommand<NodeMotionStopInput, NodeMotionOutput>
    {
        private readonly NodeMotionRegistry motions = NodeMotionRegistry.Shared;

        /// <inheritdoc />
        public override string Name => "node.motion.stop";

        /// <inheritdoc />
        public override string Description => "Stops a node property's (path, property) tween or sine motion, holding the current value.";

        /// <inheritdoc />
        public override Task<NodeMotionOutput> ExecuteAsync(NodeMotionStopInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            using var target = NodeMotionTarget.Resolve(context, input, motions);
            if (motions.Stop(target.Id, target.Property))
                context.MarkChanged();
            return Task.FromResult(target.Reply(motions));
        }
    }
}
