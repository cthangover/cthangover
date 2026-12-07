namespace Cthangover.Core.Mods.Vision
{
    using System;
    using System.Threading;
    using Godot;

    /// <summary>Maps a centre-ray hit on a viewport-textured XY plane to its nested canvas.</summary>
    internal static class RaycastVisionWorldUi
    {
        internal static bool Collect(GeometryInstance3D surface, RaycastVisionProbe probe, CancellationToken token)
        {
            ViewportTexture texture;
            bool flipH = false, flipV = false;
            if (surface is Sprite3D { Texture: ViewportTexture image, Axis: Vector3.Axis.Z } sprite)
            {
                if (sprite.Billboard != BaseMaterial3D.BillboardModeEnum.Disabled) return false;
                texture = image;
                flipH = sprite.FlipH;
                flipV = sprite.FlipV;
            }
            else if (surface is MeshInstance3D { Mesh: PlaneMesh { Orientation: PlaneMesh.OrientationEnum.Z } }
                instance && instance.GetActiveMaterial(0) is BaseMaterial3D { AlbedoTexture: ViewportTexture albedo } material)
            {
                if (material.BillboardMode != BaseMaterial3D.BillboardModeEnum.Disabled) return false;
                texture = albedo;
            }
            else return false;

            var world = surface.GlobalTransform.AffineInverse();
            if (!TryMap(probe.Volume, world, surface.GetAabb(), flipH, flipV, out var uv, out var distance)) return false;
            var viewport = Resolve(surface, texture, probe);
            if (viewport == null) return false;
            var size = viewport.GetVisibleRect();
            var pixel = size.Position + size.Size * uv;
            var point = probe.Volume.Origin + probe.Volume.Direction * distance;
            var area = new RaycastVisionScreenArea(pixel, new Rect2(pixel, Vector2.Zero));
            return RaycastVisionScreen.Collect(viewport, area, probe, true, token,
                new RaycastVisionScreen.WorldSurface(surface, distance, point));
        }

        private static SubViewport Resolve(Node surface, ViewportTexture texture, RaycastVisionProbe probe)
        {
            var scene = surface.GetTree().CurrentScene;
            if (!texture.ViewportPath.IsEmpty)
            {
                var root = texture.GetLocalScene() ?? surface.Owner ?? scene;
                if (root?.GetNodeOrNull<SubViewport>(texture.ViewportPath) is { } mapped) return mapped;
            }

            // Runtime-created textures may have no NodePath. Check nearby viewport nodes by identity.
            var parent = surface.GetParent();
            if (parent == null) return null;
            for (var index = 0; index < parent.GetChildCount() && index < 32; index++)
            {
                if (!probe.TryDiscover()) return null;
                if (parent.GetChild(index) is SubViewport viewport && viewport.GetTexture() == texture) return viewport;
            }
            return null;
        }

        internal static bool TryMap(RaycastVisionVolume cast, Transform3D inverse, Aabb plane, bool flipH, bool flipV,
            out Vector2 uv, out float distance)
        {
            uv = default;
            distance = 0;
            if (plane.Size.X <= 0 || plane.Size.Y <= 0) return false;
            var from = inverse * cast.Origin;
            var direction = inverse.Basis * cast.Direction;
            if (MathF.Abs(direction.Z) < .000001f) return false;
            distance = (plane.GetCenter().Z - from.Z) / direction.Z;
            if (distance < 0 || distance > cast.Depth) return false;
            var local = from + direction * distance;
            var u = (local.X - plane.Position.X) / plane.Size.X;
            var v = (plane.End.Y - local.Y) / plane.Size.Y;
            if (u < 0 || u > 1 || v < 0 || v > 1) return false;
            uv = new Vector2(flipH ? 1 - u : u, flipV ? 1 - v : v);
            return true;
        }
    }
}
