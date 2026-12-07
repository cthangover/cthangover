namespace Cthangover.Tests.Mods
{
    using Cthangover.Core.Mods.Vision;
    using Godot;
    using Xunit;

    public sealed class RaycastVisionVolumeTests
    {
        private static readonly Aabb Target = new(new Vector3(3, -1, -1), new Vector3(2, 2, 2));

        [Fact]
        public void RayReportsTheEntryPoint()
        {
            var cast = new RaycastVisionVolume(Vector3.Zero, Vector3.Right, 10, 0);
            Assert.True(cast.TryHit(Target, out var distance, out var point), "The centre ray crosses the target's near face.");
            Assert.Equal(3, distance);
            Assert.Equal(new Vector3(3, 0, 0), point);
        }

        [Fact]
        public void RayRejectsTargetsBeyondTheDepth()
        {
            var cast = new RaycastVisionVolume(Vector3.Zero, Vector3.Right, 2, 0);
            Assert.False(cast.TryHit(Target, out _, out _), "The cast ends before reaching the target.");
        }

        [Fact]
        public void RayStartingInsideReportsZero()
        {
            var origin = new Vector3(4, 0, 0);
            var cast = new RaycastVisionVolume(origin, Vector3.Right, 2, 0);
            Assert.True(cast.TryHit(Target, out var distance, out var point), "An enclosing object is already in contact.");
            Assert.Equal(0, distance);
            Assert.Equal(origin, point);
        }

        [Fact]
        public void SweptSphereCanTouchObjectsOutsideTheCentreRay()
        {
            var cast = new RaycastVisionVolume(new Vector3(0, 1.6f, 0), Vector3.Right, 10, 1);
            Assert.True(cast.TryHit(Target, out var distance, out var point), "The sphere reaches the near upper edge.");
            Assert.Equal(2.2f, distance, 4);
            Assert.Equal(new Vector3(3, 1, 0), point);
        }

        [Fact]
        public void RayCanSelectAPositionAlongARotatedCameraDirection()
        {
            var origin = new Vector3(396, 4, -346);
            var direction = new Vector3(-2, -.3f, -3).Normalized();
            var target = origin + direction * 7;
            var cast = new RaycastVisionVolume(origin, direction, 10, 0);
            Assert.True(cast.TryHit(new Aabb(target, Vector3.Zero), out var distance, out var point));
            Assert.Equal(7, distance, 4);
            Assert.Equal(target, point);
            Assert.False(cast.TryHit(new Aabb(target + Vector3.Up * .01f, Vector3.Zero), out _, out _));
        }

        [Fact]
        public void SweptSphereCanTouchAVolumelessNode()
        {
            var cast = new RaycastVisionVolume(Vector3.Zero, Vector3.Forward, 10, 1);
            var target = new Vector3(.6f, 0, -4);
            Assert.True(cast.TryHit(new Aabb(target, Vector3.Zero), out var distance, out var point));
            Assert.Equal(3.2f, distance, 4);
            Assert.Equal(target, point);
        }

        [Fact]
        public void InstanceContainingCameraReportsForwardSurface()
        {
            var cast = new RaycastVisionVolume(Vector3.Zero, Vector3.Forward, 10, 0);
            var box = new Aabb(-Vector3.One * .5f, Vector3.One);
            var front = new Transform3D(Basis.Identity, Vector3.Forward * .1f);
            Assert.True(cast.TryHitInstance(box, front, out var distance, out var point));
            Assert.Equal(.6f, distance, 4);
            Assert.Equal(-.6f, point.Z, 4);
            var behind = new Transform3D(Basis.Identity, Vector3.Back * .1f);
            Assert.False(cast.TryHitInstance(box, behind, out _, out _));
        }

        [Fact]
        public void RotatedInstanceMustIntersectBeyondItsBroadBounds()
        {
            var cast = new RaycastVisionVolume(Vector3.Zero, Vector3.Forward, 2.8f, 0);
            var box = new Aabb(new Vector3(-2, -.1f, -.1f), new Vector3(4, .2f, .2f));
            var placement = new Transform3D(new Basis(Vector3.Up, Mathf.Pi / 4), new Vector3(1, 0, -4));
            Assert.True(cast.TryHit(placement * box, out _, out _));
            Assert.False(cast.TryHitInstance(box, placement, out _, out _));
        }

        [Fact]
        public void ExpandedBoxCornerDoesNotCountAsSphereContact()
        {
            var cast = new RaycastVisionVolume(new Vector3(0, 1.8f, 1.8f), Vector3.Right, 10, 1);
            Assert.False(cast.TryHit(Target, out _, out _), "The corner is farther than the radius although the expanded slabs overlap.");
        }
    }
}
