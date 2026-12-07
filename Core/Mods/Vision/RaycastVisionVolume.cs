namespace Cthangover.Core.Mods.Vision
{
    using System;
    using Godot;

    /// <summary>A finite ray or swept sphere in world metres. Direction must be normalized.</summary>
    public readonly record struct RaycastVisionVolume(Vector3 Origin, Vector3 Direction, float Depth, float Radius)
    {
        /// <summary>Centre of the cast at its far end.</summary>
        public Vector3 End => Origin + Direction * Depth;

        /// <summary>Finds first contact with a world-space box, using the unanimated bounds of the geometry.</summary>
        public bool TryHit(Aabb box, out float distance, out Vector3 point)
        {
            if (box.Size == Vector3.Zero) return TryHitPoint(box.Position, out distance, out point);
            distance = 0;
            point = default;
            var minimum = box.Position;
            var maximum = box.End;
            var enter = 0f;
            var exit = Depth;
            for (var axis = 0; axis < 3; axis++)
            {
                var low = minimum[axis] - Radius - Origin[axis];
                var high = maximum[axis] + Radius - Origin[axis];
                var velocity = Direction[axis];
                if (MathF.Abs(velocity) < 1e-8f)
                {
                    if (low > 0 || high < 0) return false;
                    continue;
                }

                var a = low / velocity;
                var b = high / velocity;
                enter = Math.Max(enter, Math.Min(a, b));
                exit = Math.Min(exit, Math.Max(a, b));
                if (enter > exit) return false;
            }

            if (Radius == 0)
            {
                distance = enter;
                point = Origin + Direction * enter;
                return true;
            }

            // The expanded slab is only a broad phase. Distance to the original box is convex along
            // the cast, so its tangent advances safely even where the box meets a rounded edge.
            const float contactTolerance = .00001f;
            for (var step = 0; step < 48 && enter <= exit + contactTolerance; step++)
            {
                var centre = Origin + Direction * enter;
                var nearest = centre.Clamp(minimum, maximum);
                var offset = centre - nearest;
                var gap = offset.Length() - Radius;
                if (gap <= contactTolerance)
                {
                    distance = Math.Min(Depth, enter);
                    point = nearest;
                    return true;
                }

                var approach = -Direction.Dot(offset);
                if (approach <= 0) break;
                enter += gap * (gap + Radius) / approach;
            }
            return false;
        }

        private bool TryHitPoint(Vector3 target, out float distance, out Vector3 point)
        {
            distance = 0;
            point = target;
            var offset = target - Origin;
            var projection = Direction.Dot(offset);
            var lateralSquared = (offset - Direction * projection).LengthSquared();
            if (Radius == 0)
            {
                // A zero-size bound can disagree across the three slab axes after a rotated camera transform.
                const float tolerance = .0001f;
                distance = projection;
                return projection >= 0 && projection <= Depth && lateralSquared <= tolerance * tolerance;
            }

            var chordSquared = Radius * Radius - lateralSquared;
            if (chordSquared < 0) return false;
            var chord = MathF.Sqrt(chordSquared);
            distance = Math.Max(0, projection - chord);
            return distance <= Depth && projection + chord >= 0;
        }
    }
}
