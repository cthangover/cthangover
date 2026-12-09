namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Godot;

    /// <summary>
    /// Oscillates one float or vector property around its current value until stopped, replacing any motion of it.
    /// The loop runs in four eased quarter periods: up, back, down, back.
    /// </summary>
    public sealed class NodeSineCommand : ModDevelopmentCommand<NodeSineInput, NodeMotionOutput>
    {
        private readonly NodeMotionRegistry motions = NodeMotionRegistry.Shared;

        /// <inheritdoc />
        public override string Name => "node.sine";

        /// <inheritdoc />
        public override string Description => "Oscillates a float or vector node property (path, property) around its current value by amplitude every period_s 0.05..300 until node.motion.stop or node.set.";

        /// <inheritdoc />
        public override Task<NodeMotionOutput> ExecuteAsync(NodeSineInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            using var target = NodeMotionTarget.Resolve(context, input, motions);
            if (!NodePropertyValues.CanOscillate(target.Type))
                throw new ArgumentException($"field 'property' received \"{input.Property}\" of type {target.Type}; sine motion needs a float or vector property.");
            var amplitude = NodePropertyValues.Read(input.Amplitude, target.Type, "amplitude");
            var mid = target.Node.Get(target.Name);
            var upper = NodePropertyValues.Offset(mid, amplitude, 1);
            var lower = NodePropertyValues.Offset(mid, amplitude, -1);
            var quarter = input.PeriodS / 4;
            using (var path = new NodePath(input.Property))
            {
                var tween = target.StartTween(motions).SetLoops().SetTrans(Tween.TransitionType.Sine);
                tween.TweenProperty(target.Node, path, upper, quarter).From(mid).SetEase(Tween.EaseType.Out);
                tween.TweenProperty(target.Node, path, mid, quarter).From(upper).SetEase(Tween.EaseType.In);
                tween.TweenProperty(target.Node, path, lower, quarter).From(mid).SetEase(Tween.EaseType.Out);
                tween.TweenProperty(target.Node, path, mid, quarter).From(lower).SetEase(Tween.EaseType.In);
            }
            context.MarkChanged();
            return Task.FromResult(target.Reply(motions));
        }
    }
}
