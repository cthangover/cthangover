namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>Writes one node property, stopping any motion of that property first.</summary>
    public sealed class NodeSetCommand : ModDevelopmentCommand<NodeSetInput, NodeMotionOutput>
    {
        private readonly NodeMotionRegistry motions = NodeMotionRegistry.Shared;

        /// <inheritdoc />
        public override string Name => "node.set";

        /// <inheritdoc />
        public override string Description => "Writes a node property (path, property, value), stopping its motion first.";

        /// <inheritdoc />
        public override Task<NodeMotionOutput> ExecuteAsync(NodeSetInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            using var target = NodeMotionTarget.Resolve(context, input, motions);
            var value = NodePropertyValues.Read(input.Value, target.Type, "value");
            motions.Stop(target.Id, target.Property);
            target.Node.Set(target.Name, value);
            context.MarkChanged();
            return Task.FromResult(target.Reply(motions));
        }
    }
}
