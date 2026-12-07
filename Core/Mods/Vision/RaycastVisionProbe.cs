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
        private const int WorkLimit = 2048;
        private const int DiscoveryLimit = 2048;
        private const int FrontierLimit = 1024;
        private readonly RaycastVisionBudget budget;
        private readonly int max;
        private readonly int scan;
        private readonly float queueDepth;
        private readonly PriorityQueue<Action<CancellationToken>, (int Lane, float Distance, int Rank, int Sequence)> work = new();
        private readonly PriorityQueue<(JsonObject Row, RaycastVisionMark Mark, bool IsNode), (float Distance, int Rank, int Sequence)> hits = new();
        private readonly Dictionary<(ulong Cell, int Tier), int> estimates = new();
        private readonly HashSet<ulong> nodes = new();
        private Node providerOwner;
        private bool claimed;
        private int sequence;
        private int worldDiscovered;
        private int canvasDiscovered;
        private bool collectingCanvas;
        private bool workCapped;
        private bool unindexedBatch;
        private int traversed;
        private int tested;
        private int offered;
        private (JsonObject Row, RaycastVisionMark Mark)? centreHit;
        private float nearestCentre = float.PositiveInfinity;

        /// <summary>Active camera and its query volume. The camera is borrowed only during this command.</summary>
        public Camera3D Camera { get; }
        internal CollisionObject3D CameraOwner { get; }
        public RaycastVisionVolume Volume { get; }

        /// <summary>The centre ray, used to retain the foremost object under the crosshair for a sphere query.</summary>
        public RaycastVisionVolume CentreVolume => Volume with { Radius = 0 };

        private string stoppedBy = "distance";
        internal string StoppedBy => budget.TimedOut ? "time_limit"
            : workCapped ? "work_limit" : stoppedBy == "distance" && unindexedBatch ? "batch_limit" : stoppedBy;
        internal bool Incomplete { get; set; }
        internal int Visited => tested;
        internal int WorkVisited => traversed + worldDiscovered + canvasDiscovered;
        internal int Shown => centreHit != null && !HasCentreInQueue() ? Math.Min(max, hits.Count + 1) : hits.Count;
        internal JsonObject Terrain { get; private set; }

        internal RaycastVisionProbe(Camera3D camera, RaycastVisionVolume volume, int max, int scan, RaycastVisionBudget budget,
            float? queueDepth = null)
        {
            this.budget = budget;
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
            budget.Check();
            if (node != providerOwner || node == null)
                throw new InvalidOperationException("A vision provider can claim only its own subtree during collection.");
            claimed = true;
        }

        internal bool InvokeProvider(Node node, RaycastVisionScreenArea? area, CancellationToken token)
        {
            budget.Check();
            if (node is not IRaycastVisionProvider provider) return false;
            providerOwner = node;
            collectingCanvas = area != null;
            claimed = false;
            try
            {
                provider.CollectRaycastVision(this, area, token);
                budget.Check();
                return claimed;
            }
            finally
            {
                providerOwner = null;
                collectingCanvas = false;
            }
        }

        /// <summary>Checks the common request deadline during provider work without charging a new element.</summary>
        public void Checkpoint() => budget.Check();

        /// <summary>Bounds the coarse traversal of cells, groups and ordinary scene nodes.</summary>
        public bool TryDiscover() => TryDiscover(collectingCanvas);

        internal bool TryDiscover(bool canvas)
        {
            budget.Check();
            ref var discovered = ref (canvas ? ref canvasDiscovered : ref worldDiscovered);
            if (discovered == DiscoveryLimit)
            {
                MarkWorkCap();
                return false;
            }
            discovered++;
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
            budget.Check();
            if (!node.IsVisibleInTree() || (node.Layers & Camera.CullMask) == 0
                || node.CastShadow == GeometryInstance3D.ShadowCastingSetting.ShadowsOnly)
                return false;

            if (node.VisibilityRangeBegin == 0 && node.VisibilityRangeEnd == 0) return true;
            var distance = Volume.Origin.DistanceTo((worldBounds ?? node.GlobalTransform * node.GetAabb()).GetCenter());
            return distance >= Math.Max(0, node.VisibilityRangeBegin - node.VisibilityRangeBeginMargin)
                && (node.VisibilityRangeEnd == 0 || distance <= node.VisibilityRangeEnd + node.VisibilityRangeEndMargin);
        }

        /// <summary>Queues bounded work at a conservative first contact distance.</summary>
        public void Enqueue(float lowerBound, Action<CancellationToken> examine, bool onCentre = false)
            => Enqueue(lowerBound, examine, 0, onCentre);

        internal void Enqueue(float lowerBound, Action<CancellationToken> examine, int rank, bool onCentre = false)
        {
            budget.Check();
            if (!float.IsFinite(lowerBound) || lowerBound < 0 || lowerBound > queueDepth) return;
            if (work.Count == FrontierLimit)
            {
                MarkWorkCap();
                return;
            }
            var lane = Volume.Radius > 0 && !onCentre ? 1 : 0;
            work.Enqueue(examine, (lane, lowerBound, rank, sequence++));
        }

        internal void MarkUnindexedBatch()
        {
            unindexedBatch = true;
            Incomplete = true;
        }

        internal void EstimateNode(Node node) => nodes.Add(node.GetInstanceId());

        internal bool IsCameraOwned(Node node)
            => node == Camera || CameraOwner != null && (node == CameraOwner || CameraOwner.IsAncestorOf(node));

        /// <summary>Orders a canvas result by its distance in logical pixels.</summary>
        public float CanvasDistance(float pixels) => pixels;

        /// <summary>Charges one candidate if there is investigation budget left.</summary>
        public bool TryVisit()
        {
            budget.Check();
            if (tested >= scan)
            {
                stoppedBy = "scan_limit";
                Incomplete = true;
                return false;
            }
            tested++;
            return true;
        }

        /// <summary>Uses the published count of an intersecting group as a coarse estimate, without visiting its instances.</summary>
        public void EstimateInstances(ulong cell, int tier, int visibleCount)
        {
            budget.Check();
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
                if (row["source"].GetValue<string>() is "instance_bounds" or "tile_bounds" or "batch_instance") sum--;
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

        internal void Run(CancellationToken token, int stepLimit = WorkLimit)
        {
            var stepEnd = Math.Min(WorkLimit, traversed + stepLimit);
            while (work.TryPeek(out _, out var next))
            {
                budget.Check();
                if (stoppedBy == "scan_limit") return;
                if ((Volume.Radius == 0 || next.Lane > 0) && hits.Count == max && hits.TryPeek(out _, out var farthest) && (next.Distance > -farthest.Distance || next.Distance == -farthest.Distance && next.Rank >= -farthest.Rank))
                {
                    stoppedBy = "result_limit";
                    return;
                }
                if (traversed == stepEnd)
                {
                    if (traversed == WorkLimit) stoppedBy = "work_limit";
                    return;
                }
                traversed++;
                work.Dequeue()(token);
            }
        }

        /// <summary>Checks whether a visited contact can improve the retained result set before material lookup.</summary>
        public bool WantsHit(float distance, float? centreDistance = null)
        {
            budget.Check();
            return centreDistance < nearestCentre || hits.Count < max
                || hits.TryPeek(out _, out var farthest) && distance <= -farthest.Distance;
        }

        /// <summary>Records a visited hit and keeps only the nearest requested results across all sources.</summary>
        public void Add(Node3D node, string source, float distance, Vector3 point, JsonObject details = null, float? centreDistance = null)
            => AddWorldHit(node, node, source, distance, point, details, centreDistance);

        internal void AddWorldHit(Node node, Node3D anchor, string source, float distance, Vector3 point, JsonObject details, float? centreDistance = null)
        {
            if (Camera == null || Camera.IsPositionBehind(point) || IsCameraOwned(anchor)) return;
            AddHit(node, source, distance, Vector(point), anchor.GetInstanceId(), anchor.ToLocal(point),
                false, details, centreDistance);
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
            bool onCanvas, JsonObject details, float? centreDistance = null)
        {
            budget.Check();
            if (++offered > scan + 1) { MarkWorkCap(); return; }
            var id = node.GetInstanceId();
            var explicitLabel = details?["label"]?.GetValue<string>();
            var isNode = explicitLabel == null;
            var rank = source is "node_position" or "canvas_position" && node.GetChildCount() > 0 ? 1 : 0;
            var priority = (-distance, -rank, -sequence++);
            var row = details ?? new JsonObject();
            row["path"] = node.GetPath().ToString();
            row["id"] = id;
            row["type"] = node.GetType().Name;
            row["source"] = source;
            row["distance"] = distance;
            row["point"] = point;
            var label = explicitLabel ?? (source == "terrain" ? "Terrain" : node.Name.ToString().Trim('@').Replace('@', '#'));
            var mark = new RaycastVisionMark(label, anchorNode, anchor, onCanvas);
            if (Volume.Radius > 0 && centreDistance is { } central && central < nearestCentre)
            {
                nearestCentre = central;
                centreHit = (row, mark);
            }

            // Several mesh parts or LODs can describe the same placement.
            foreach (var hit in hits.UnorderedItems)
            {
                if (!SameHit(hit.Element.Row, row)) continue;
                if (distance >= -hit.Priority.Distance) return;
                hits.Remove(hit.Element, out _, out _);
                break;
            }
            if (hits.Count == max)
            {
                hits.TryPeek(out _, out var farthest);
                if (priority.CompareTo(farthest) <= 0) return;
                hits.Dequeue();
            }
            hits.Enqueue((row, mark, isNode), priority);
        }

        private static bool SameHit(JsonObject a, JsonObject b)
        {
            var label = a["label"]?.GetValue<string>();
            var other = b["label"]?.GetValue<string>();
            return label == null && other == null
                ? a["id"].GetValue<ulong>() == b["id"].GetValue<ulong>()
                : label != null && label == other;
        }

        private bool HasCentreInQueue()
        {
            if (centreHit is not { } centre) return false;
            foreach (var hit in hits.UnorderedItems)
                if (SameHit(hit.Element.Row, centre.Row)) return true;
            return false;
        }

        /// <summary>Reports the nearest terrain contact seen on the centre ray.</summary>
        public void SetTerrain(RaycastVisionContact contact, JsonObject details)
        {
            budget.Check();
            if (Terrain != null && Terrain["distance"].GetValue<float>() <= contact.Distance) return;
            details["path"] = contact.Node.GetPath().ToString();
            details["distance"] = contact.Distance;
            details["point"] = Vector(contact.Point);
            Terrain = details;
            Add(contact.Node, "terrain", contact.Distance, contact.Point, new JsonObject
            {
                ["terrain"] = Terrain.DeepClone()
            }, contact.Distance);
        }

        internal JsonArray ReadHits(out RaycastVisionMark[] marks)
        {
            var count = Shown;
            var rows = new JsonNode[count];
            marks = new RaycastVisionMark[count];
            var names = new Dictionary<string, int>(StringComparer.Ordinal);
            var first = centreHit != null ? 1 : 0;
            if (centreHit is { } centre)
            {
                rows[0] = centre.Row;
                marks[0] = centre.Mark;
                names[centre.Mark.Text] = 1;
                // Keep the remaining nearest results by swept contact distance.
                if (hits.Count == max && !HasCentreInQueue()) hits.Dequeue();
            }
            var index = rows.Length - 1;
            while (index >= first && hits.TryDequeue(out var hit, out _))
            {
                if (centreHit is { } selected && SameHit(hit.Row, selected.Row)) continue;
                rows[index] = hit.Row;
                marks[index] = hit.Mark;
                names[hit.Mark.Text] = names.GetValueOrDefault(hit.Mark.Text) + 1;
                index--;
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
