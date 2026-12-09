namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using Godot;

    /// <summary>A node tween as an <see cref="INodeMotion"/>. The tween is bound to its node and dies with it.</summary>
    internal sealed class TweenMotion : INodeMotion
    {
        private readonly Tween tween;

        internal TweenMotion(Tween tween)
        {
            this.tween = tween;
        }

        /// <inheritdoc />
        public bool IsValid => GodotObject.IsInstanceValid(tween) && tween.IsValid();

        /// <inheritdoc />
        public void Kill()
        {
            if (GodotObject.IsInstanceValid(tween))
                tween.Kill();
        }
    }
}
