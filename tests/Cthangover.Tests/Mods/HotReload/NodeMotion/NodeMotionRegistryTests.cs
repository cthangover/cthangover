namespace Cthangover.Tests.Mods.HotReload.NodeMotion
{
    using Cthangover.Core.Mods.HotReload.Impls.NodeMotion;

    /// <summary>
    /// The owner of the animations shared by node.set, node.tween, node.sine and node.motion.stop, exercised without
    /// Godot through a fake motion: one animation per node property, replacement kills the old one, and dead
    /// animations (finished, or their node freed by a scene change) are dropped.
    /// </summary>
    public sealed class NodeMotionRegistryTests
    {
        [Fact]
        public void Start_TracksTheMotionPerNodeAndProperty()
        {
            var registry = new NodeMotionRegistry();
            registry.Start(1, "position", new FakeMotion());
            Assert.True(registry.IsMoving(1, "position"), "A started motion is reported as moving by later calls");
            Assert.False(registry.IsMoving(1, "rotation"), "Another property of the same node is independent");
            Assert.False(registry.IsMoving(2, "position"), "The same property of another node is independent");
        }

        [Fact]
        public void Start_ReplacesAndKillsThePreviousMotionOfTheProperty()
        {
            var registry = new NodeMotionRegistry();
            var first = new FakeMotion();
            var second = new FakeMotion();
            registry.Start(1, "position", first);
            registry.Start(1, "position", second);
            Assert.True(first.Killed && !second.Killed, "A property never has two competing animations: the replaced one is killed");
            Assert.True(registry.Count == 1 && registry.IsMoving(1, "position"), "Only the replacement remains tracked");
        }

        [Fact]
        public void Stop_KillsAndForgets_AndReportsWhetherAnythingMoved()
        {
            var registry = new NodeMotionRegistry();
            var motion = new FakeMotion();
            registry.Start(1, "position", motion);
            Assert.True(registry.Stop(1, "position") && motion.Killed, "Stopping a tracked motion kills it and reports a change");
            Assert.False(registry.IsMoving(1, "position"), "A stopped property is no longer moving");
            Assert.False(registry.Stop(1, "position"), "Stopping again changes nothing, so node.motion.stop does not mark a change");
        }

        [Fact]
        public void Prune_DropsMotionsWhoseNodeDiedOrWhichFinished()
        {
            var registry = new NodeMotionRegistry();
            var freed = new FakeMotion();
            var running = new FakeMotion();
            registry.Start(1, "position", freed);
            registry.Start(2, "position", running);
            freed.IsValid = false;
            Assert.False(registry.IsMoving(1, "position"), "An invalid motion is not moving even before it is pruned");
            registry.Prune();
            Assert.True(registry.Count == 1 && registry.IsMoving(2, "position"), "Pruning keeps the live motion and drops the dead one");
            Assert.False(freed.Killed, "A dead motion is forgotten, not killed again: its tween is already gone");
        }

        [Fact]
        public void Shared_IsOneKernelLifetimeInstance()
        {
            Assert.Same(NodeMotionRegistry.Shared, NodeMotionRegistry.Shared);
        }
    }
}
