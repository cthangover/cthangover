namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System;
    using Cthangover.Core.Mods.HotReload.Impls.Nodes;
    using Godot;

    /// <summary>
    /// The resolved node property of one motion call: the live node (borrowed for the call only, never stored), the
    /// property name and its declared type. Creating it prunes dead animations from the registry first.
    /// </summary>
    internal sealed class NodeMotionTarget : IDisposable
    {
        private NodeMotionTarget(Node node, string property, Variant.Type type)
        {
            Node = node;
            Property = property;
            Name = new StringName(property);
            Type = type;
        }

        /// <summary>The live node.</summary>
        internal Node Node { get; }

        /// <summary>The property name.</summary>
        internal string Property { get; }

        /// <summary>The property name as a Godot string name, released with the target.</summary>
        internal StringName Name { get; }

        /// <summary>The property's declared type.</summary>
        internal Variant.Type Type { get; }

        /// <summary>The node's instance id, the registry key.</summary>
        internal ulong Id => Node.GetInstanceId();

        /// <summary>Resolves the input's node and writable property after pruning <paramref name="motions"/>.</summary>
        internal static NodeMotionTarget Resolve(ModDevelopmentContext context, NodePropertyInput input, NodeMotionRegistry motions)
        {
            motions.Prune();
            var node = NodeSnapshotReader.Resolve(context.Tree, input.Path);
            return new NodeMotionTarget(node, input.Property, NodePropertyValues.WritableType(node, input.Property));
        }

        /// <summary>The reply after the command acted.</summary>
        internal NodeMotionOutput Reply(NodeMotionRegistry motions) => new()
        {
            Path = Node.GetPath().ToString(),
            Property = Property,
            Value = NodeSnapshotReader.Value(Node.Get(Name)),
            Moving = motions.IsMoving(Id, Property),
        };

        /// <summary>Starts a tween on the node that keeps running while the tree is paused, registered for the property in place of any previous one.</summary>
        internal Tween StartTween(NodeMotionRegistry motions)
        {
            motions.Stop(Id, Property);
            var tween = Node.CreateTween().SetPauseMode(Tween.TweenPauseMode.Process);
            motions.Start(Id, Property, new TweenMotion(tween));
            return tween;
        }

        /// <inheritdoc />
        public void Dispose() => Name.Dispose();
    }
}
