namespace Cthangover.Core.Mods.Vision
{
    using System;
    using System.Text.Json.Nodes;
    using System.Threading;
    using Godot;

    /// <summary>Near-first physics iterator. Excluding one collider at a time reveals objects behind it.</summary>
    internal sealed class RaycastVisionPhysics : IDisposable
    {
        private readonly PhysicsDirectSpaceState3D space;
        private readonly RaycastVisionProbe probe;
        private readonly bool centreRay;
        private readonly PhysicsRayQueryParameters3D ray;
        private readonly PhysicsShapeQueryParameters3D sphere;
        private readonly SphereShape3D shape;
        private readonly Godot.Collections.Array<Rid> excluded = new();
        private float lowerBound;

        internal RaycastVisionPhysics(PhysicsDirectSpaceState3D space, RaycastVisionProbe probe, bool centreRay)
        {
            this.space = space;
            this.probe = probe;
            this.centreRay = centreRay;
            if (probe.CameraOwner != null) excluded.Add(probe.CameraOwner.GetRid());
            if (centreRay || probe.Volume.Radius == 0)
            {
                ray = PhysicsRayQueryParameters3D.Create(probe.Volume.Origin, probe.Volume.End);
                ray.CollideWithAreas = true;
                ray.HitFromInside = false;
            }
            else
            {
                shape = new SphereShape3D { Radius = probe.Volume.Radius };
                sphere = new PhysicsShapeQueryParameters3D { Shape = shape, CollideWithAreas = true };
            }
            probe.Enqueue(0, ReadNext);
        }

        private void ReadNext(CancellationToken token)
        {
            // Hidden colliders must not consume candidate slots, but skipping them still costs native queries.
            if (!probe.TryReadPhysics()) return;
            var result = ray != null ? ReadRay() : ReadSphere();
            if (result == null) return;
            if (ray != null && result.Value.Node != null && !probe.IsCameraOwned(result.Value.Node)
                && RaycastVisionScreen.VisibleWithAncestors(result.Value.Node)) probe.RecordCentreRay(result.Value);
            // Pose discovery does not inspect metadata. Count and publish it when the frontier reaches the contact.
            var pending = new Pending(this, result.Value);
            probe.Enqueue(result.Value.Distance, pending.Record);
        }

        private RaycastVisionContact? ReadRay()
        {
            ray.Exclude = excluded;
            using var hit = space.IntersectRay(ray);
            if (hit.Count == 0 || !Exclude(hit["rid"].AsRid())) return null;
            var point = hit["position"].AsVector3();
            var distance = Math.Clamp((point - probe.Volume.Origin).Dot(probe.Volume.Direction), lowerBound, probe.Volume.Depth);
            return new RaycastVisionContact(hit["collider"].AsGodotObject() as Node3D, distance, point);
        }

        private RaycastVisionContact? ReadSphere()
        {
            var cast = probe.Volume;
            sphere.Exclude = excluded;
            sphere.Transform = new Transform3D(Basis.Identity, cast.Origin);
            using var initial = space.GetRestInfo(sphere);
            if (initial.Count > 0) return FromRest(initial, lowerBound);

            sphere.Motion = cast.End - cast.Origin;
            var fractions = space.CastMotion(sphere);
            sphere.Motion = Vector3.Zero;
            if (fractions.Length != 2 || fractions[0] >= 1) return null;
            var distance = Math.Clamp(fractions[1] * cast.Depth, lowerBound, cast.Depth);
            sphere.Transform = new Transform3D(Basis.Identity, cast.Origin + cast.Direction * distance);
            using var contact = space.GetRestInfo(sphere);
            if (contact.Count > 0) return FromRest(contact, distance);

            // A touching sphere may have no manifold at the reported fraction.
            sphere.Transform = new Transform3D(Basis.Identity, cast.Origin + cast.Direction * Math.Min(cast.Depth, distance + .001f));
            using var ahead = space.GetRestInfo(sphere);
            if (ahead.Count > 0) return FromRest(ahead, distance);
            probe.Incomplete = true;
            return null;
        }

        private RaycastVisionContact? FromRest(Godot.Collections.Dictionary hit, float distance)
        {
            if (!Exclude(hit["rid"].AsRid())) return null;
            var node = GodotObject.InstanceFromId(hit["collider_id"].AsUInt64()) as Node3D;
            return new RaycastVisionContact(node, distance, hit["point"].AsVector3());
        }

        private bool Exclude(Rid rid)
        {
            if (excluded.Contains(rid))
            {
                probe.Incomplete = true;
                return false;
            }
            excluded.Add(rid);
            return true;
        }

        public void Dispose()
        {
            sphere?.Dispose();
            shape?.Dispose();
            ray?.Dispose();
        }

        private sealed record Pending(RaycastVisionPhysics Cursor, RaycastVisionContact Hit)
        {
            internal void Record(CancellationToken token)
            {
                var probe = Cursor.probe;
                if (Hit.Node != null && !probe.IsCameraOwned(Hit.Node) && RaycastVisionScreen.VisibleWithAncestors(Hit.Node) && probe.TryVisit()
                    && !Cursor.centreRay)
                    probe.Add(Hit.Node, "physics", Hit.Distance, Hit.Point);

                Cursor.lowerBound = Hit.Distance;
                probe.Enqueue(Hit.Distance, Cursor.ReadNext);
            }
        }
    }
}
