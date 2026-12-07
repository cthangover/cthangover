namespace Cthangover.Tests.Mods
{
    using Cthangover.Core.Mods.Vision;
    using Godot;
    using Xunit;

    public sealed class RaycastVisionScreenAreaTests
    {
        [Fact]
        public void PointCanPickAControlAtTheCursor()
        {
            var point = new Vector2(26, 13);
            var area = new RaycastVisionScreenArea(point, new Rect2(point, Vector2.Zero));
            Assert.True(area.TryHit(new Rect2(24, 10, 5, 6), out var distance, out var hit), "The control contains the cursor.");
            Assert.Equal(0, distance);
            Assert.Equal(point, hit);
        }

        [Fact]
        public void PointCannotPickAnAdjacentControl()
        {
            var point = new Vector2(26, 13);
            var area = new RaycastVisionScreenArea(point, new Rect2(point, Vector2.Zero));
            Assert.False(area.TryHit(new Rect2(27, 10, 5, 6), out _, out _), "The cursor lies outside the control.");
        }

        [Fact]
        public void CircleRejectsObjectsInTheCornersOfItsBoundingRectangle()
        {
            var area = new RaycastVisionScreenArea(Vector2.Zero, new Rect2(-10, -10, 20, 20), 10);
            Assert.False(area.TryHit(new Rect2(8, 8, 2, 2), out _, out _), "The corner does not lie within the circular query.");
        }

        [Fact]
        public void RectMatchesTheClosestVisiblePoint()
        {
            var area = new RaycastVisionScreenArea(Vector2.Zero, new Rect2(-10, -10, 20, 20));
            Assert.True(area.TryHit(new Rect2(6, 8, 10, 10), out var distance, out var point), "Part of the visual overlaps the query.");
            Assert.Equal(10, distance);
            Assert.Equal(new Vector2(6, 8), point);
        }

        [Fact]
        public void CanvasTransformIncludesRotationAndNonuniformScale()
        {
            var transform = new Transform2D(new Vector2(0, 2), new Vector2(-3, 0), new Vector2(40, 50));
            var bounds = RaycastVisionScreenArea.TransformRect(transform, new Rect2(0, 0, 5, 3));
            Assert.Equal(new Rect2(31, 50, 9, 10), bounds);
        }
    }
}
