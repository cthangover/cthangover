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
        private readonly PriorityQueue<Action<CancellationToken>, (float Distance, int Sequence)> work = new();
        private readonly PriorityQueue<(JsonObject Row, CameraCastMark Mark), (float Distance, int Sequence)> hits = new();
        private readonly Dictionary<(ulong Cell, int Tier), int> estimates = new();
        private readonly HashSet<(ulong Cell, int Tier, int Index)> instances = new();
        private readonly HashSet<ulong> claimed = new();
        private readonly List<CameraCastContact> centreRay = new();
        private int sequence;
        private int discovered;
        private int traversed;
        private int tested;

        /// <summary>Active camera and its query volume. The camera is borrowed only during this command.</summary>
        public Camera3D Camera { get; }
        public CameraCastVolume Volume { get; }

        /// <summary>Physics contacts of the centre ray observed within the search budget.</summary>
        public IReadOnlyList<CameraCastContact> CentreRay => centreRay;

        internal string StoppedBy { get; private set; } = "distance";
        internal bool Incomplete { get; set; }
        internal int Visited => tested;
        internal int WorkVisited => traversed + discovered;
        internal int Shown => hits.Count;
        internal JsonObject Terrain { get; private set; }

        internal CameraCastProbe(Camera3D camera, CameraCastVolume volume, int max, int scan)
        {
            Camera = camera;
            Volume = volume;
            this.max = max;
            this.scan = scan;
        }

        /// <summary>Leaves a subtree's visual results to its owning provider.</summary>
        public void ClaimSubtree(Node node) => claimed.Add(node.GetInstanceId());

        internal bool IsClaimed(Node node) => claimed.Contains(node.GetInstanceId());

        /// <summary>Bounds the coarse traversal of cells, groups and ordinary scene nodes.</summary>
        public bool TryDiscover()
        {
            if (discovered == DiscoveryLimit)
            {
                Incomplete = true;
                return false;
            }
            discovered++;
            return true;
        }

        /// <summary>Whether the group contributes visible geometry under the active camera's batch ranges.</summary>
        public bool IsVisible(GeometryInstance3D node)
        {
            if (!node.IsVisibleInTree() || (node.Layers & Camera.CullMask) == 0
                || node.CastShadow == GeometryInstance3D.ShadowCastingSetting.ShadowsOnly)
                return false;

            var distance = Volume.Origin.DistanceTo((node.GlobalTransform * node.GetAabb()).GetCenter());
            return distance >= Math.Max(0, node.VisibilityRangeBegin - node.VisibilityRangeBeginMargin)
                && (node.VisibilityRangeEnd == 0 || distance <= node.VisibilityRangeEnd + node.VisibilityRangeEndMargin);
        }

        /// <summary>Queues a subtree or candidate at a conservative lower bound on its first contact distance.</summary>
        public void Enqueue(float lowerBound, Action<CancellationToken> examine)
        {
            if (lowerBound >= 0 && lowerBound <= Volume.Depth)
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
                if (hit.Element.Row["source"].GetValue<string>() == "instance_bounds") sum--;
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
                    StoppedBy = "scan_limit";
                    return;
                }
                if (hits.Count == max && hits.TryPeek(out _, out var farthest) && next.Distance >= -farthest.Distance)
                {
                    StoppedBy = "result_limit";
                    return;
                }
                if (traversed == WorkLimit)
                {
                    StoppedBy = "work_limit";
                    return;
                }
                traversed++;
                work.Dequeue()(token);
            }
        }

        internal void RecordCentreRay(CameraCastContact contact) => centreRay.Add(contact);

        /// <summary>Records a visited hit and keeps only the nearest requested results across all sources.</summary>
        public void Add(Node3D node, string source, float distance, Vector3 point, JsonObject details = null)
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
            row["type"] = node.GetType().Name;
            row["source"] = source;
            row["distance"] = distance;
            row["point"] = Vector(point);
            var label = row["label"]?.GetValue<string>() ?? node.Name.ToString().Trim('@').Replace('@', '#');
            hits.Enqueue((row, new CameraCastMark(label, node.GetInstanceId(), node.ToLocal(point + Vector3.Up * .18f))), priority);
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
                if (names[mark.Text] > 1) mark = mark with { Text = $"{mark.Text}#{mark.NodeId:x}" };
                marks[i] = mark;
                rows[i]["label"] = mark.Text;
            }
            return new JsonArray(rows);
        }

        internal static JsonArray Vector(Vector3 value) => new(value.X, value.Y, value.Z);
    }
}
