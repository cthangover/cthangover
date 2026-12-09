namespace Cthangover.Core.Mods.HotReload.Impls.NodeMotion
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Owner of the property animations started by <c>node.tween</c> and <c>node.sine</c>, keyed by node instance id
    /// and property name, so <c>node.set</c> and <c>node.motion.stop</c> can stop them on a later call and every reply
    /// can report whether the property is still moving. The commands are stateless and share <see cref="Shared"/>,
    /// which lives as long as the kernel.
    /// <para>
    /// The registry never holds a node. An animation dies with its node — on a scene change, a reload or any free —
    /// and is then dropped by <see cref="Prune"/>, which every motion command calls first; a finished one-shot tween is
    /// dropped the same way. Starting a motion for a key replaces (and kills) the previous one, so a property never
    /// has two competing animations. Game-thread only, like the commands.
    /// </para>
    /// </summary>
    public sealed class NodeMotionRegistry
    {
        private readonly Dictionary<(ulong Node, string Property), INodeMotion> motions = new();

        /// <summary>The kernel-lifetime registry the <c>node.*</c> motion commands share.</summary>
        public static NodeMotionRegistry Shared { get; } = new();

        /// <summary>Animations currently tracked (after the last prune).</summary>
        public int Count => motions.Count;

        /// <summary>Drops animations that finished or whose node was freed.</summary>
        public void Prune()
        {
            foreach (var key in motions.Where(entry => !entry.Value.IsValid).Select(entry => entry.Key).ToArray())
                motions.Remove(key);
        }

        /// <summary>Tracks <paramref name="motion"/> for the property, killing any animation it replaces.</summary>
        public void Start(ulong node, string property, INodeMotion motion)
        {
            ArgumentNullException.ThrowIfNull(property);
            ArgumentNullException.ThrowIfNull(motion);
            Stop(node, property);
            motions.Add((node, property), motion);
        }

        /// <summary>Kills and forgets the property's animation; false when none was tracked.</summary>
        public bool Stop(ulong node, string property)
        {
            if (!motions.Remove((node, property), out var motion))
                return false;
            motion.Kill();
            return true;
        }

        /// <summary>True while an animation of the property is tracked and still valid.</summary>
        public bool IsMoving(ulong node, string property)
            => motions.TryGetValue((node, property), out var motion) && motion.IsValid;
    }
}
