namespace Cthangover.Core.Mods.HotReload.Impls.Nodes
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>Reads requested Godot properties and managed instance fields of one live node.</summary>
    public sealed class NodeInspectCommand : ModDevelopmentCommand<NodeInspectInput, NodeSnapshot>
    {
        /// <inheritdoc />
        public override string Name => "node.inspect";

        /// <inheritdoc />
        public override string Description => "Reads requested Godot properties and managed instance fields of a live node by tree path; list_properties lists its properties.";

        /// <inheritdoc />
        public override Task<NodeSnapshot> ExecuteAsync(NodeInspectInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(NodeSnapshotReader.Read(context.Tree, input.Path, input.Properties, input.ListProperties, input.Fields));
    }
}
