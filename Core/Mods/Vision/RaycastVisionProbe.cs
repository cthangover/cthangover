namespace Cthangover.Core.Mods.Vision
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using System.Threading;
    using Godot;

    /// <summary>Request-scoped raycast vision traversal. Mod producers contribute distance-bounded work.</summary>
    public sealed class RaycastVisionProbe
    {
        private const int WorkLimit = 4096;
        private const int DiscoveryLimit = 2048;
        private const int PhysicsLimit = 64;
        private readonly int max;
        private readonly int scan;
        private readonly float queueDepth;
        private readonly PriorityQueue<Action<CancellationToken>, (float Distance, int Rank, int Sequence)> work = new();
        private readonly PriorityQueue<(JsonObject Row, RaycastVisionMark Mark, bool IsNode), (float Distance, int Rank, int Sequence)> hits = new();
        private readonly Dictionary<(ulong Cell, int Tier), int> estimates = new();
        private readonly HashSet<ulong> nodes = new();
        private readonly List<IRaycastVisionProvider> providers = new();
        private Node providerOwner;
        private bool claimed;
        private readonly List<RaycastVisionContact> centreRay = new();
        private int sequence;
        private int worldDiscovered;
        private int canvasDiscovered;
        private bool collectingCanvas;
        private bool workCapped;
        private int physicsSteps;
        private int traversed;
        private int tested;

        /// <summary>Active camera and its query volume. The camera is borrowed only during this command.</summary>
        public Camera3D Camera { get; }
        internal CollisionObject3D CameraOwner { get; }
        public RaycastVisionVolume Volume { get; }

        /// <summary>Physics contacts of the centre ray observed within the search budget.</summary>
        public IReadOnlyList<RaycastVisionContact> CentreRay => centreRay;

        private string stoppedBy = "distance";
        internal string StoppedBy => stoppedBy == "distance" && workCapped ? "work_limit" : stoppedBy;
        internal bool Incomplete { get; set; }
        internal int Visited => tested;
        internal int WorkVisited => traversed + worldDiscovered + canvasDiscovered;
        internal int Shown => hits.Count;
        internal JsonObject Terrain { get; private set; }

        internal RaycastVisionProbe(Camera3D camera, RaycastVisionVolume volume, int max, int scan, float? queueDepth = null)
        {
            Camera = camera;
            for (var ancestor = camera?.GetParent(); ancestor != null; ancestor = ancestor.GetParent())
                if (ancestor is PhysicsBody3D body)
                {
                    CameraOwner = body;
                    break;
                }
            Volume = volume;
            this.max = max;
            this.scan = scan;
            this.queueDepth = queueDepth ?? volume.Depth;
        }

        /// <summary>Leaves a subtree's visual results to its owning provider.</summary>
        public void ClaimSubtree(Node node)
        {
            if (node != providerOwner || node == null)
                throw new InvalidOperationException("A vision provider can claim only its own subtree during collection.");
            claimed = true;
        }

        internal bool HasProviders => providers.Count > 0;
        internal bool InvokeProvider(Node node, RaycastVisionScreenArea? area, CancellationToken token)
        {
            if (node is not IRaycastVisionProvider provider) return false;
            if (area == null) providers.Add(provider);
            providerOwner = node;
            collectingCanvas = area != null;
            claimed = false;
            try
            {
                provider.CollectRaycastVision(this, area, token);
                return claimed;
            }
            finally
            {
                providerOwner = null;
                collectingCanvas = false;
            }
        }

        internal void DescribeSurfaces(CancellationToken token)
        {
            foreach (var provider in providers)
            {
                token.ThrowIfCancellationRequested();
                provider.DescribeRaycastVisionSurface(this, token);
            }
        }

        /// <summary>Bounds the coarse traversal of cells, groups and ordinary scene nodes.</summary>
        public bool TryDiscover() => TryDiscover(collectingCanvas);

        internal bool TryDiscover(bool canvas)
        {
            ref var discovered = ref (canvas ? ref canvasDiscovered : ref worldDiscovered);
            if (discovered == DiscoveryLimit)
            {
                MarkWorkCap();
                return false;
            }
            discovered++;
            return true;
        }

        internal bool TryReadPhysics()
        {
            if (physicsSteps == PhysicsLimit)
            {
                MarkWorkCap();
                return false;
            }
            physicsSteps++;
            return true;
        }

        private void MarkWorkCap()
        {
            workCapped = true;
            Incomplete = true;
        }

        /// <summary>Whether the group contributes visible geometry under the active camera's batch ranges.</summary>
        public bool IsVisible(GeometryInstance3D node, Aabb? worldBounds = null)
        {
            if (!node.IsVisibleInTree() || (node.Layers & Camera.CullMask) == 0
                || node.CastShadow == GeometryInstance3D.ShadowCastingSetting.ShadowsOnly)
                return false;

            if (node.VisibilityRangeBegin == 0 && node.VisibilityRangeEnd == 0) return true;
            var distance = Volume.Origin.DistanceTo((worldBounds ?? node.GlobalTransform * node.GetAabb()).GetCenter());
            return distance >= Math.Max(0, node.VisibilityRangeBegin - node.VisibilityRangeBeginMargin)
                && (node.VisibilityRangeEnd == 0 || distance <= node.VisibilityRangeEnd + node.VisibilityRangeEndMargin);
        }

        /// <summary>Queues a subtree or candidate at a conservative lower bound on its first contact distance.</summary>
        public void Enqueue(float lowerBound, Action<CancellationToken> examine) => Enqueue(lowerBound, examine, 0);

        internal void Enqueue(float lowerBound, Action<CancellationToken> examine, int rank)
        {
            if (lowerBound >= 0 && lowerBound <= queueDepth)
                work.Enqueue(examine, (lowerBound, rank, sequence++));
        }

        internal void EstimateNode(Node node) => nodes.Add(node.GetInstanceId());

        internal bool IsCameraOwned(Node node)
            => node == Camera || CameraOwner != null && (node == CameraOwner || CameraOwner.IsAncestorOf(node));

        /// <summary>Orders a canvas result by its distance in logical pixels.</summary>
        public float CanvasDistance(float pixels) => pixels;

        /// <summary>Charges one candidate if there is investigation budget left.</summary>
        public bool TryVisit()
        {
            if (tested >= scan) return false;
            tested++;
            return true;
        }

        /// <summary>Uses the published count of an intersecting group as a coarse estimate, without visiting its instances.</summary>
        public void EstimateInstances(ulong cell, int tier, int visibleCount)
        {
            var key = (cell, tier);
            estimates[key] = Math.Max(estimates.GetValueOrDefault(key), visibleCount);
        }

        internal int EstimateAhead()
        {
            long sum = nodes.Count;
            foreach (var count in estimates.Values) sum += count;
            var shownNodes = new HashSet<ulong>();
            foreach (var hit in hits.UnorderedItems)
            {
                var row = hit.Element.Row;
                var id = row["id"].GetValue<ulong>();
                if (row["source"].GetValue<string>() is "instance_bounds" or "tile_bounds") sum--;
                else if (nodes.Contains(id) && shownNodes.Add(id)) sum--;
                if (row["nearest_instances"] is JsonArray samples) sum -= samples.Count;
            }
            return (int)Math.Clamp(sum, 0, int.MaxValue);
        }

        internal string Hint(int estimatedAhead)
        {
            if (estimatedAhead >= 100)
                return $"Showing {Shown} nearest hits. About {estimatedAhead} more placements in intersecting groups. Move closer, reduce radius, or reduce depth.";
            if (hits.Count >= 2)
            {
                var min = float.PositiveInfinity;
                var second = float.PositiveInfinity;
                foreach (var row in hits.UnorderedItems)
                {
                    var distance = -row.Priority.Distance;
                    if (distance < min) (min, second) = (distance, min);
                    else second = Math.Min(second, distance);
                }
                if (second - min < .15f)
                    return "Several hits lie at nearly the same distance. Move closer or reduce radius.";
            }
            return null;
        }

        internal void Run(CancellationToken token)
        {
            while (work.TryPeek(out _, out var next))
            {
                token.ThrowIfCancellationRequested();
                if (tested >= scan)
                {
                    stoppedBy = "scan_limit";
                    return;
                }
                if (hits.Count == max && hits.TryPeek(out _, out var farthest) && (next.Distance > -farthest.Distance || next.Distance == -farthest.Distance && next.Rank >= -farthest.Rank))
                {
                    stoppedBy = "result_limit";
                    return;
                }
                if (traversed == WorkLimit)
                {
                    stoppedBy = "work_limit";
                    return;
                }
                traversed++;
                work.Dequeue()(token);
            }
        }

        internal void RecordCentreRay(RaycastVisionContact contact) => centreRay.Add(contact);

        /// <summary>Records a visited hit and keeps only the nearest requested results across all sources.</summary>
        public void Add(Node3D node, string source, float distance, Vector3 point, JsonObject details = null, Vector3? labelAt = null)
            => AddWorldHit(node, node, source, distance, point, details, labelAt);

        internal void AddWorldHit(Node node, Node3D anchor, string source, float distance, Vector3 point, JsonObject details, Vector3? labelAt = null)
        {
            if (Camera == null || Camera.IsPositionBehind(point) || IsCameraOwned(anchor)) return;
            AddHit(node, source, distance, Vector(point), anchor.GetInstanceId(), anchor.ToLocal(labelAt ?? point),
                false, details);
        }

        /// <summary>Records a canvas hit and anchors the matching label above the screen rectangle.</summary>
        public void AddCanvas(CanvasItem node, string source, float distance, Vector2 point, Rect2 rectangle, JsonObject details = null)
        {
            details ??= new JsonObject();
            details["screen_rect"] = Rect(rectangle);
            var top = rectangle.Position + Vector2.Right * (rectangle.Size.X * .5f) - WindowOffset(node);
            var local = node.GetGlobalTransformWithCanvas().AffineInverse() * top;
            AddHit(node, source, distance, Vector(point), node.GetInstanceId(), new Vector3(local.X, local.Y, 0), true, details);
        }

        private void AddHit(Node node, string source, float distance, JsonArray point, ulong anchorNode, Vector3 anchor,
            bool onCanvas, JsonObject details)
        {
            var id = node.GetInstanceId();
            var explicitLabel = details?["label"]?.GetValue<string>();
            var isNode = explicitLabel == null;
            // Colliders may overlap visual rows, and several terrain parts can represent the same placement.
            foreach (var hit in hits.UnorderedItems)
            {
                var same = isNode ? hit.Element.IsNode && hit.Element.Row["id"].GetValue<ulong>() == id
                    : !hit.Element.IsNode && hit.Element.Mark.Text == explicitLabel;
                if (!same) continue;
                var nearer = distance < -hit.Priority.Distance;
                var annotatesPhysics = source == "terrain" && hit.Element.Row["source"].GetValue<string>() == "physics";
                if (!nearer && !annotatesPhysics) return;
                hits.Remove(hit.Element, out _, out _);
                break;
            }
            var rank = source is "node_position" or "canvas_position" && node.GetChildCount() > 0 ? 1 : 0;
            var priority = (-distance, -rank, -sequence++);
            if (hits.Count == max)
            {
                hits.TryPeek(out _, out var farthest);
                if (priority.CompareTo(farthest) <= 0) return;
                hits.Dequeue();
            }

            var row = details ?? new JsonObject();
            row["path"] = node.GetPath().ToString();
            row["id"] = id;
            row["type"] = node.GetType().Name;
            row["source"] = source;
            row["distance"] = distance;
            row["point"] = point;
            var label = explicitLabel ?? (source == "terrain" ? "Terrain" : node.Name.ToString().Trim('@').Replace('@', '#'));
            hits.Enqueue((row, new RaycastVisionMark(label, anchorNode, anchor, onCanvas), isNode), priority);
        }

        /// <summary>Reports the nearest terrain contact seen on the centre ray.</summary>
        public void SetTerrain(RaycastVisionContact contact, JsonObject details)
        {
            if (Terrain != null && Terrain["distance"].GetValue<float>() <= contact.Distance) return;
            details["path"] = contact.Node.GetPath().ToString();
            details["distance"] = contact.Distance;
            details["point"] = Vector(contact.Point);
            Terrain = details;
            terrainContact = contact;
        }

        internal void IncludeTerrain()
        {
            if (Terrain == null || terrainContact is not { } contact) return;
            Add(contact.Node, "terrain", contact.Distance, contact.Point, new JsonObject
            {
                ["terrain"] = Terrain.DeepClone()
            });
        }

        private RaycastVisionContact? terrainContact;

        internal JsonArray ReadHits(out RaycastVisionMark[] marks)
        {
            var rows = new JsonNode[hits.Count];
            marks = new RaycastVisionMark[rows.Length];
            var names = new Dictionary<string, int>(StringComparer.Ordinal);
            for (var i = rows.Length - 1; i >= 0; i--)
            {
                var (row, mark, _) = hits.Dequeue();
                rows[i] = row;
                marks[i] = mark;
                names[mark.Text] = names.GetValueOrDefault(mark.Text) + 1;
            }
            for (var i = 0; i < rows.Length; i++)
            {
                var mark = marks[i];
                if (names[mark.Text] > 1) mark = mark with { Text = $"{mark.Text}#{rows[i]["id"].GetValue<ulong>():x}" };
                marks[i] = mark;
                rows[i]["label"] = mark.Text;
            }
            return new JsonArray(rows);
        }

        internal static JsonArray Vector(Vector3 value) => new(value.X, value.Y, value.Z);
        internal static JsonArray Vector(Vector2 value) => new(value.X, value.Y);
        internal static JsonArray Rect(Rect2 value) => new(value.Position.X, value.Position.Y, value.Size.X, value.Size.Y);

        internal static Vector2 WindowOffset(CanvasItem item)
            => item.GetViewport() is Window window && window.GetParent() != null ? (Vector2)window.Position : Vector2.Zero;
    }
}
