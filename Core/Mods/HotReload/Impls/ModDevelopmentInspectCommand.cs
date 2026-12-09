namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.Compilation;
    using Cthangover.Core.Mods.HotReload.Impls.Inspect;
    using Cthangover.Core.Mods.HotReload.Impls.Nodes;
    using Cthangover.Core.Mods.HotReload.Impls.Runtime;
    using Cthangover.Core.Mods.Resolvers;
    using Godot;

    /// <summary>
    /// Queries live nodes and registry/cache facts without resolving resource payloads. One command with a
    /// polymorphic input: <c>area</c> selects the reader and each area validates only its own arguments. The result is
    /// one form of <see cref="InspectOutput"/> per area and selector; the node, runtime and mod forms are shared with
    /// <c>node.inspect</c>, <c>runtime.inspect</c> and <c>diagnose</c> so each fact has one shape everywhere.
    /// </summary>
    public sealed class ModDevelopmentInspectCommand : ModDevelopmentCommand<InspectInput, InspectOutput>
    {
        private const int NodeScanLimit = 10000;

        /// <inheritdoc />
        public override string Name => "inspect";

        /// <inheritdoc />
        public override string Description => "Reads paged node, cache, runtime, resource or mod data selected by area; node with path inspects one node.";

        /// <summary>Returns a detached snapshot on the game thread with bounded list results.</summary>
        public override Task<InspectOutput> ExecuteAsync(InspectInput input, ModDevelopmentContext context, CancellationToken token)
        {
            InspectOutput result = input switch
            {
                InspectNodeInput node => node.Path != null
                    ? NodeSnapshotReader.Read(context.Tree, node.Path, node.Properties, node.ListProperties, node.Fields)
                    : InspectNodes(context.Tree, node),
                InspectCacheInput cache => cache.Mod == null ? InspectCompilationCache(cache.Query, cache.Offset, cache.Limit) : ModFacts.Compilation(cache.Mod),
                InspectRuntimeInput runtime => InspectRuntime(context.Tree, runtime),
                InspectResourceInput resource => InspectResources(resource),
                InspectModInput mod => mod.Mod == null ? InspectMods(mod.Query, mod.Offset, mod.Limit) : ModFacts.Mod(mod.Mod),
                _ => throw new ArgumentException("Unsupported inspection area."),
            };
            return Task.FromResult(result);
        }

        private static InspectCompilationPage InspectCompilationCache(string query, int offset, int limit)
        {
            var ids = ModAssemblyCache.CurrentArtifacts.Keys.Union(ModAssemblyCache.Decisions.Keys, StringComparer.OrdinalIgnoreCase)
                .Order(StringComparer.Ordinal).Where(id => Contains(id, query));
            var (entries, next) = Page(ids.Select(ModFacts.Compilation), offset, limit);
            return new InspectCompilationPage
            {
                Entries = entries, NextOffset = next, Root = ModAssemblyCache.CacheRoot, Enabled = ModConfig.Instance.UseAssemblyCache,
            };
        }

        private static InspectModPage InspectMods(string query, int offset, int limit)
        {
            var mods = ModRegistry.Instance.Mods;
            var ids = mods.Keys.Order(StringComparer.Ordinal).Where(id => Contains(id, query) || Contains(mods[id].Name, query));
            var (entries, next) = Page(ids.Select(ModFacts.Mod), offset, limit);
            return new InspectModPage { Entries = entries, NextOffset = next };
        }

        private static RuntimeSnapshot InspectRuntime(SceneTree tree, InspectRuntimeInput input)
        {
            if (input.Fields != null && input.Mod == null)
                throw new ArgumentException("field 'fields' selects top-level fields of a save slot's state and requires 'mod' (the slot id, e.g. __core__).");
            var result = RuntimeQuery.Inspect(tree, input.Mod);
            if (result.State is JsonObject state && input.Fields != null)
            {
                var selected = new JsonObject();
                foreach (var field in input.Fields)
                {
                    if (state.TryGetPropertyValue(field, out var value))
                        selected[field] = value?.DeepClone();
                }
                result.State = selected;
            }
            return result;
        }

        private static InspectNodePage InspectNodes(SceneTree tree, InspectNodeInput input)
        {
            if (input.Properties != null || input.Fields != null || input.ListProperties)
                throw new ArgumentException("fields 'properties', 'fields' and 'list_properties' read one node and require 'path'; without a path area=node searches the tree.");
            var (query, offset, limit) = (input.Query, input.Offset, input.Limit);
            using var groupName = input.Group == null ? null : new StringName(input.Group);
            var entries = new List<InspectNodeEntry>();
            var visited = 0;
            var matches = 0;
            var pending = new Queue<Node>();
            pending.Enqueue(tree.Root);
            while (pending.Count != 0 && visited < NodeScanLimit && entries.Count < limit + 1)
            {
                var node = pending.Dequeue();
                visited++;
                var nodeType = node.GetType();
                var path = node.GetPath().ToString();
                if ((!input.Id.HasValue || node.GetInstanceId() == input.Id) && Contains(path, query)
                    && Contains(nodeType.FullName, input.Type) && (groupName == null || node.IsInGroup(groupName))
                    && ++matches > offset)
                {
                    entries.Add(new InspectNodeEntry { Id = node.GetInstanceId(), Path = path, Type = nodeType.FullName, Children = node.GetChildCount() });
                }

                var searchableChildren = Math.Min(node.GetChildCount(), NodeScanLimit - visited - pending.Count);
                for (var child = 0; child < searchableChildren; child++)
                    pending.Enqueue(node.GetChild(child));
            }

            return new InspectNodePage
            {
                Entries = entries.Take(limit).ToArray(),
                NextOffset = entries.Count > limit ? offset + limit : null,
                ScanTruncated = visited == NodeScanLimit,
            };
        }

        private static InspectResourcePage InspectResources(InspectResourceInput input)
        {
            var kind = input.Kind == InspectResourceKind.Shader ? "shader" : "texture";
            var entries = input.Kind == InspectResourceKind.Shader ? Shaders.Collect() : Textures.Collect();
            if (entries == null)
                return new InspectResourcePage { Entries = Array.Empty<InspectResourceEntry>() };

            var (page, next) = Page(ResourceEntries(entries, kind, input.Mod, input.Key, input.Query), input.Offset, input.Limit);
            return new InspectResourcePage { Entries = page, NextOffset = next };
        }

        private static IEnumerable<InspectResourceEntry> ResourceEntries(Dictionary<string, FileEntry> entries, string kind,
            string mod, string key, string query)
        {
            foreach (var resourceKey in entries.Keys.Order(StringComparer.Ordinal))
            {
                var entry = entries[resourceKey];
                if ((mod != null && !string.Equals(entry.ModId, mod, StringComparison.OrdinalIgnoreCase))
                    || (key != null && !string.Equals(resourceKey, key, StringComparison.OrdinalIgnoreCase))
                    || (!Contains(resourceKey, query) && !Contains(entry.FullPath, query)))
                    continue;

                yield return new InspectResourceEntry
                {
                    Key = resourceKey,
                    Kind = kind,
                    Mod = entry.ModId,
                    Path = entry.FullPath,
                    Cached = kind == "texture" ? Textures.TryGetCached(resourceKey) != null : Shaders.TryGetCached(resourceKey) != null,
                };
            }
        }

        private static (T[] Entries, int? Next) Page<T>(IEnumerable<T> items, int offset, int limit)
        {
            var window = items.Skip(offset).Take(limit + 1).ToList();
            return (window.Take(limit).ToArray(), window.Count > limit ? offset + limit : null);
        }

        private static bool Contains(string value, string query)
            => string.IsNullOrWhiteSpace(query) || (value?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false);
    }
}
