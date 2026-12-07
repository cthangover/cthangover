namespace Cthangover.Core.Mods.HotReload
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using System.Threading;
    using Godot;

    /// <summary>Request-scoped raycast vision traversal. Mod producers contribute distance-bounded work.</summary>
    public sealed class CameraCastProbe
    {
        private const int WorkLimit = 4096;
        private const int DiscoveryLimit = 2048;
        private readonly int max;
        private readonly int scan;
        private readonly float queueDepth;
        private readonly PriorityQueue<Action<CancellationToken>, (float Distance, int Sequence)> work = new();
        private readonly PriorityQueue<(JsonObject Row, CameraCastMark Mark), (float Distance, int Sequence)> hits = new();
        private readonly Dictionary<(ulong Cell, int Tier), int> estimates = new();
        private readonly HashSet<(ulong Cell, int Tier, int Index)> instances = new();
        private readonly HashSet<ulong> claimed = new();
        private readonly List<CameraCastContact> centreRay = new();
        private int sequence;
        private int discovered;
        private bool discoveryStopped;
        private int traversed;
        private int tested;

        /// <summary>Active camera and its query volume. The camera is borrowed only during this command.</summary>
        public Camera3D Camera { get; }
        public CameraCastVolume Volume { get; }

        /// <summary>Physics contacts of the centre ray observed within the search budget.</summary>
        public IReadOnlyList<CameraCastContact> CentreRay => centreRay;

        private string stoppedBy = "distance";
        internal string StoppedBy => stoppedBy == "distance" && discoveryStopped ? "work_limit" : stoppedBy;
        internal bool Incomplete { get; set; }
        internal int Visited => tested;
        internal int WorkVisited => traversed + discovered;
        internal int Shown => hits.Count;
        internal JsonObject Terrain { get; private set; }

        internal CameraCastProbe(Camera3D camera, CameraCastVolume volume, int max, int scan, float? queueDepth = null)
        {
            Camera = camera;
            Volume = volume;
            this.max = max;
            this.scan = scan;
            this.queueDepth = queueDepth ?? volume.Depth;
        }

        /// <summary>Leaves a subtree's visual results to its owning provider.</summary>
        public void ClaimSubtree(Node node) => claimed.Add(node.GetInstanceId());

        internal bool IsClaimed(Node node) => claimed.Contains(node.GetInstanceId());

        /// <summary>Bounds the coarse traversal of cells, groups and ordinary scene nodes.</summary>
        public bool TryDiscover()
        {
            if (discovered == DiscoveryLimit)
            {
                discoveryStopped = true;
                Incomplete = true;
                return false;
            }
            discovered++;
            return true;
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
        public void Enqueue(float lowerBound, Action<CancellationToken> examine)
        {
            if (lowerBound >= 0 && lowerBound <= queueDepth)
                work.Enqueue(examine, (lowerBound, sequence++));
        }

        /// <summary>Charges one candidate. Multipart geometry can use TryVisitInstance for logical deduplication.</summary>
        public void Visit() => tested++;

        /// <summary>Charges a unique placement after its nearest part or LOD was found.</summary>
        public bool TryVisitInstance(ulong cell, int tier, int index)
        {
            if (!instances.Add((cell, tier, index))) return false;
            Visit();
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
            var sum = 0;
            foreach (var count in estimates.Values) sum += count;
            foreach (var hit in hits.UnorderedItems)
                if (hit.Element.Row["source"].GetValue<string>() is "instance_bounds" or "tile_bounds") sum--;
            return Math.Max(0, sum);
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
                if (tested == scan)
                {
                    stoppedBy = "scan_limit";
                    return;
                }
                if (hits.Count == max && hits.TryPeek(out _, out var farthest) && next.Distance >= -farthest.Distance)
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

        internal void RecordCentreRay(CameraCastContact contact) => centreRay.Add(contact);

        /// <summary>Records a visited hit and keeps only the nearest requested results across all sources.</summary>
        public void Add(Node3D node, string source, float distance, Vector3 point, JsonObject details = null, Vector3? labelAt = null)
            => AddWorldHit(node, node, source, distance, point, details, labelAt);

        internal void AddWorldHit(Node node, Node3D anchor, string source, float distance, Vector3 point, JsonObject details, Vector3? labelAt = null)
            => AddHit(node, source, distance, Vector(point), anchor.GetInstanceId(), anchor.ToLocal((labelAt ?? point) + Vector3.Up * .18f),
                false, details);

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
            var priority = (-distance, -sequence++);
            if (hits.Count == max)
            {
                hits.TryPeek(out _, out var farthest);
                if (priority.CompareTo(farthest) <= 0) return;
                hits.Dequeue();
            }

            var row = details ?? new JsonObject();
            row["path"] = node.GetPath().ToString();
            row["id"] = node.GetInstanceId();
            row["type"] = node.GetType().Name;
            row["source"] = source;
            row["distance"] = distance;
            row["point"] = point;
            var label = row["label"]?.GetValue<string>() ?? node.Name.ToString().Trim('@').Replace('@', '#');
            hits.Enqueue((row, new CameraCastMark(label, anchorNode, anchor, onCanvas)), priority);
        }

        /// <summary>Reports the nearest terrain contact seen on the centre ray.</summary>
        public void SetTerrain(CameraCastContact contact, JsonObject details)
        {
            if (Terrain != null && Terrain["distance"].GetValue<float>() <= contact.Distance) return;
            details["path"] = contact.Node.GetPath().ToString();
            details["distance"] = contact.Distance;
            details["point"] = Vector(contact.Point);
            Terrain = details;
        }

        internal JsonArray ReadHits(out CameraCastMark[] marks)
        {
            var rows = new JsonNode[hits.Count];
            marks = new CameraCastMark[rows.Length];
            var names = new Dictionary<string, int>(StringComparer.Ordinal);
            for (var i = rows.Length - 1; i >= 0; i--)
            {
                var (row, mark) = hits.Dequeue();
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
