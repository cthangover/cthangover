using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;
using Cthangover.Core.Bootstrap;
using Cthangover.Core.Utils;

namespace Cthangover.Core.Mods.Resolvers
{
    /// <summary>
    /// Provides a generic file-list collection grouped by directory name.
    /// Iterates all loaded mods in dependency order, recursively
    /// collecting every file under a given directory group. Later mods
    /// override earlier ones for files with the same relative key
    /// (last-in-wins deduplication). Used as a building block by other
    /// resolvers — <see cref="ShaderResolver"/> and
    /// <see cref="TextureResolver"/> both delegate to this resolver for
    /// raw file discovery, then apply their own filtering and processing.
    /// <para/>
    /// Mounted <see cref="ModOverlays"/> are read after every mod and win
    /// silently (overriding is what an edit layer is for, not a conflict);
    /// their entries carry the overlay id, which
    /// <see cref="ModResolutionContext"/> reads like a mod id. The cache is
    /// not invalidated by mounting or by new files: whoever changes the
    /// files calls <see cref="ClearCache"/>.
    /// </summary>
    public class FileListResolver : ModAssetResolver
    {
        /// <inheritdoc />
        public override string Id => "file_list";

        /// <summary>
        /// Per-group file cache. <see cref="ConcurrentDictionary"/> because
        /// <see cref="Collect"/> may be entered concurrently (factories,
        /// parallel tests); the inner dictionaries are built locally and only
        /// published after they are complete, so they stay read-only in the
        /// cache. A plain dictionary here used to corrupt its internal state
        /// when two threads collected the same group at once.
        /// </summary>
        private readonly ConcurrentDictionary<string, Dictionary<string, FileEntry>> _cache = new();
        private readonly ConditionalWeakTable<Dictionary<string, FileEntry>, TextureFileIndex> _textureIndexes = new();

        internal FileEntry FindTexture(string group, string id)
        {
            var files = Collect(group);
            return _textureIndexes.GetValue(files, CreateTextureIndex).FindTexture(id, files);
        }

        private TextureFileIndex CreateTextureIndex(Dictionary<string, FileEntry> files)
            => new(files, TextureProviderPriorities());

        internal Dictionary<string, int> TextureProviderPriorities()
        {
            var priorities = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var mod in Context.GetOrderedModIds())
                priorities[mod] = priorities.Count;
            foreach (var overlay in ModOverlays.All)
                priorities[overlay.Key] = priorities.Count;
            return priorities;
        }

        /// <summary>
        /// Collects all files under the given directory group (e.g.
        /// "shaders", "textures/portraits") from every loaded mod.
        /// Files are keyed by their path relative to the group directory.
        /// Later mods in load order override earlier ones with the same
        /// relative key, overlays override every mod. Caches the result per group.
        /// </summary>
        public Dictionary<string, FileEntry> Collect(string group)
        {
            Context.Initialize();

            if (_cache.TryGetValue(group, out var cached))
                return cached;

            GameLogger.Log("MODS", $"CollectFileList('{group}'): CACHE MISS, collecting from {Context.Mods.Count} mod(s)...");

            var result = new Dictionary<string, FileEntry>();
            var prefix = ModPath.NormalizeDirectory(group);

            foreach (var modId in Context.GetOrderedModIds())
            {
                var provider = Context.Mods[modId].FileProvider;
                var before = result.Count;

                CollectGroupFiles(provider, modId, group, prefix, result, true);

                if (result.Count > before)
                {
                    GameLogger.Log("MODS", $"mod '{modId}' contributed {result.Count - before} file(s) to group '{group}'");
                }
            }

            foreach (var overlay in ModOverlays.All)
                CollectGroupFiles(overlay.Value, overlay.Key, group, prefix, result, false);

            _cache[group] = result;

            GameLogger.Log("MODS", $"CollectFileList('{group}') → {result.Count} file(s), keys=[{string.Join(", ", result.Keys)}]");
            return result;
        }

        /// <inheritdoc />
        public override void ClearCache()
        {
            _cache.Clear();
        }

        private static void CollectGroupFiles(IModFileProvider provider, string modId, string dir, string prefix, Dictionary<string, FileEntry> result, bool recordConflicts)
        {
            var entries = provider.ListFiles(dir).ToList();
            GameLogger.Log("MODS", $"[{modId}]  CollectGroupFiles: dir='{dir}', provider entries count={entries.Count}, prefix='{prefix}'", LogLevel.Debug);
            foreach (var entry in entries)
            {
                if (entry.EndsWith("/"))
                {
                    var subDir = entry.TrimEnd('/');
                    GameLogger.Log("MODS", $"    -> subdir '{subDir}'", LogLevel.Debug);
                    CollectGroupFiles(provider, modId, subDir, prefix, result, recordConflicts);
                }
                else if (entry.StartsWith(prefix))
                {
                    var key = entry.Substring(prefix.Length);
                    if (recordConflicts && result.ContainsKey(key))
                    {
                        GameLogger.Log("MODS", $"conflict: '{key}' in mod '{modId}' overrides previous entry", LogLevel.Warning);
                        AppServices.Current.Conflicts.RecordConflict("file", key, modId, result[key].ModId, false);
                    }
                    result[key] = new FileEntry(modId, entry);
                    GameLogger.Log("MODS", $"    + file '{key}' <- {entry} (mod={modId})", LogLevel.Debug);
                }
                else
                {
                    GameLogger.Log("MODS", $"    SKIP '{entry}': does not start with prefix '{prefix}'", LogLevel.Warning);
                }
            }
        }
    }

    /// <summary>
    /// Static convenience accessor for <see cref="FileListResolver"/>,
    /// proxying through <see cref="ModManager.Instance.GetResolver{T}"/>.
    /// </summary>
    public static class Files
    {
        /// <summary>Collects one directory group's files from all mods, keyed by group-relative path (last mod wins).</summary>
        public static Dictionary<string, FileEntry> Collect(string group)
            => ModManager.Instance.GetResolver<FileListResolver>()?.Collect(group);
    }
}
