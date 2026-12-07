namespace Cthangover.Tests.Mods
{
    using Cthangover.Core.Mods.HotReload;
    using Godot;
    using Xunit;

    public sealed class CameraCastVolumeTests
    {
        private static readonly Aabb Target = new(new Vector3(3, -1, -1), new Vector3(2, 2, 2));

        [Fact]
        public void RayReportsTheEntryPoint()
        {
            var cast = new CameraCastVolume(Vector3.Zero, Vector3.Right, 10, 0);
            Assert.True(cast.TryHit(Target, out var distance, out var point), "The centre ray crosses the target's near face.");
            Assert.Equal(3, distance);
            Assert.Equal(new Vector3(3, 0, 0), point);
        }

        [Fact]
        public void RayRejectsTargetsBeyondTheDepth()
        {
            var cast = new CameraCastVolume(Vector3.Zero, Vector3.Right, 2, 0);
            Assert.False(cast.TryHit(Target, out _, out _), "The cast ends before reaching the target.");
        }

        [Fact]
        public void RayStartingInsideReportsZero()
        {
            var origin = new Vector3(4, 0, 0);
            var cast = new CameraCastVolume(origin, Vector3.Right, 2, 0);
            Assert.True(cast.TryHit(Target, out var distance, out var point), "An enclosing object is already in contact.");
            Assert.Equal(0, distance);
            Assert.Equal(origin, point);
        }

        [Fact]
        public void SweptSphereCanTouchObjectsOutsideTheCentreRay()
        {
            var cast = new CameraCastVolume(new Vector3(0, 1.6f, 0), Vector3.Right, 10, 1);
            Assert.True(cast.TryHit(Target, out var distance, out var point), "The sphere reaches the near upper edge.");
            Assert.Equal(2.2f, distance, 4);
            Assert.Equal(new Vector3(3, 1, 0), point);
        }

        [Fact]
        public void ExpandedBoxCornerDoesNotCountAsSphereContact()
        {
            var cast = new CameraCastVolume(new Vector3(0, 1.8f, 1.8f), Vector3.Right, 10, 1);
            Assert.False(cast.TryHit(Target, out _, out _), "The corner is farther than the radius although the expanded slabs overlap.");
        }
    }
}
