namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Godot;

    /// <summary>Eases one node property to a target value over a duration (sine in-out), replacing any motion of it.</summary>
    public sealed class NodeTweenCommand : ModDevelopmentCommand<NodeTweenInput, NodeMotionOutput>
    {
        private readonly NodeMotionRegistry motions = NodeMotionRegistry.Shared;

        /// <inheritdoc />
        public override string Name => "node.tween";

        /// <inheritdoc />
        public override string Description => "Eases a node property (path, property) to value over duration_s 0.05..300; numbers, vectors, colors and quaternions.";

        /// <inheritdoc />
        public override Task<NodeMotionOutput> ExecuteAsync(NodeTweenInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            using var target = NodeMotionTarget.Resolve(context, input, motions);
            if (!NodePropertyValues.CanTween(target.Type))
                throw new ArgumentException($"field 'property' received \"{input.Property}\" of type {target.Type}, which cannot be tweened; tween int, float, vector, color or quaternion properties, or use node.set.");
            var value = NodePropertyValues.Read(input.Value, target.Type, "value");
            using (var path = new NodePath(input.Property))
                target.StartTween(motions).TweenProperty(target.Node, path, value, input.DurationS)
                    .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
            context.MarkChanged();
            return Task.FromResult(target.Reply(motions));
        }
    }
}
