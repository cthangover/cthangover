namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    /// <summary>
    /// One running property animation tracked by <see cref="NodeMotionRegistry"/>. The live implementation wraps a
    /// Godot tween (<see cref="TweenMotion"/>); the abstraction keeps the registry's bookkeeping free of the engine.
    /// </summary>
    public interface INodeMotion
    {
        /// <summary>False once the animation finished or its node was freed (the engine invalidates the tween).</summary>
        bool IsValid { get; }

        /// <summary>Stops the animation where it is.</summary>
        void Kill();
    }
}
