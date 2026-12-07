namespace Cthangover.Core.Mods.HotReload
{
    using Godot;

    /// <summary>A point or bounded area in logical viewport pixels, with distances measured from its centre.</summary>
    public readonly record struct CameraCastScreenArea(Vector2 Centre, Rect2 Bounds, float? Radius = null)
    {
        /// <summary>Finds the nearest point of a rectangle within the bounds and, for circles, the radius.</summary>
        public bool TryHit(Rect2 rectangle, out float distance, out Vector2 point)
        {
            distance = 0;
            point = default;
            var minimum = rectangle.Position.Max(Bounds.Position);
            var maximum = rectangle.End.Min(Bounds.End);
            if (minimum.X > maximum.X || minimum.Y > maximum.Y) return false;
            point = Centre.Clamp(minimum, maximum);
            distance = Centre.DistanceTo(point);
            return !Radius.HasValue || distance <= Radius.Value;
        }

        /// <summary>Bounds of a local rectangle after canvas rotation, scaling and translation.</summary>
        public static Rect2 TransformRect(Transform2D transform, Rect2 rectangle)
        {
            var a = transform * rectangle.Position;
            var b = transform * new Vector2(rectangle.End.X, rectangle.Position.Y);
            var c = transform * new Vector2(rectangle.Position.X, rectangle.End.Y);
            var d = transform * rectangle.End;
            var min = a.Min(b).Min(c).Min(d);
            return new Rect2(min, a.Max(b).Max(c).Max(d) - min);
        }
    }
}
