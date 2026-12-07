namespace Cthangover.Core.Mods.Vision
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using Godot;

    /// <summary>Summarizes an unindexed batch and samples a bounded number of its transforms.</summary>
    internal static class RaycastVisionBatch
    {
        private const int SampleLimit = 16;

        internal static int VisibleCount(MultiMesh mesh)
            => mesh.VisibleInstanceCount < 0 ? mesh.InstanceCount : Math.Min(mesh.VisibleInstanceCount, mesh.InstanceCount);

        internal static void Describe(JsonObject row, MultiMesh mesh, RaycastVisionProbe probe,
            Func<int, (float Distance, JsonArray Point)?> intersect)
        {
            var count = VisibleCount(mesh);
            row["instance_count"] = mesh.InstanceCount;
            row["visible_instance_count"] = count;
            var limit = Math.Min(SampleLimit, count);
            var samples = new List<(int Index, float Distance, JsonArray Point)>(limit);
            var sampled = 0;
            for (; sampled < limit; sampled++)
            {
                if (!probe.TryVisit()) break;
                // Read individual transforms to avoid a whole-buffer readback. Spread reads across a large batch.
                var index = (int)((long)sampled * count / limit);
                if (intersect(index) is { } hit) samples.Add((index, hit.Distance, hit.Point));
            }
            samples.Sort(static (a, b) => a.Distance == b.Distance ? a.Index.CompareTo(b.Index) : a.Distance.CompareTo(b.Distance));
            var nearest = new JsonArray();
            foreach (var (index, distance, point) in samples)
                nearest.Add(new JsonObject { ["index"] = index, ["distance"] = distance, ["point"] = point });
            row["instances_sampled"] = sampled;
            row["instance_sample_partial"] = sampled < count;
            row["nearest_instances"] = nearest;
        }
    }
}
