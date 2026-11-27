using System;
using System.Collections.Generic;
using System.IO;
using Cthangover.Core.Mods;
using Cthangover.Core.Mods.Resolvers;

namespace Cthangover.Core.Utils
{
    /// <summary>
    /// Indexes texture keys in their original order. Exact spelling is case-sensitive;
    /// dot-prefix aliases are case-insensitive, and an earlier alias beats a later exact key.
    /// </summary>
    public sealed class TextureFileIndex
    {
        private readonly List<string> keys = new();
        private readonly Dictionary<string, int> exact = new(StringComparer.Ordinal);
        private readonly Dictionary<string, int> prefixes = new(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, FileEntry> paths;
        private Dictionary<string, FileEntry> stems;

        /// <summary>Builds one immutable index for a collected file-list snapshot and its permitted extensions.</summary>
        public TextureFileIndex(IEnumerable<string> fileKeys, ISet<string> extensions)
        {
            foreach (var key in fileKeys)
            {
                if (!extensions.Contains(Path.GetExtension(key))) continue;
                var index = keys.Count;
                keys.Add(key);
                exact.TryAdd(key, index);
                for (var dot = key.IndexOf('.'); dot >= 0; dot = key.IndexOf('.', dot + 1))
                    prefixes.TryAdd(key.Substring(0, dot), index);
            }
        }

        /// <summary>Returns the first permitted key matching the exact id or id followed by a dot; null on a miss.</summary>
        public string Find(string id)
        {
            if (id == null) return null;
            var index = exact.TryGetValue(id, out var literal) ? literal : int.MaxValue;
            if (prefixes.TryGetValue(id, out var prefix)) index = Math.Min(index, prefix);
            return index == int.MaxValue ? null : keys[index];
        }

        internal TextureFileIndex(IReadOnlyDictionary<string, FileEntry> files, IReadOnlyDictionary<string, int> providers)
            : this(Array.Empty<string>(), ModConfig.Instance.GetTextureExtensionSet())
        {
            paths = new(StringComparer.OrdinalIgnoreCase);
            stems = new(StringComparer.OrdinalIgnoreCase);
            var extensions = ModConfig.Instance.GetTextureExtensionSet();
            foreach (var pair in files)
            {
                var extension = Path.GetExtension(pair.Key);
                if (!extensions.Contains(extension))
                    continue;
                Record(paths, pair.Key, pair.Value, providers);
                Record(stems, pair.Key[..^extension.Length], pair.Value, providers);

                // Legacy dot aliases remain available for old sources. DDS files only
                // contribute their exact name and stem, including baked sidecars.
                if (extension.Equals(".dds", StringComparison.OrdinalIgnoreCase))
                    continue;
                var index = keys.Count;
                keys.Add(pair.Key);
                for (var dot = pair.Key.IndexOf('.'); dot >= 0; dot = pair.Key.IndexOf('.', dot + 1))
                    prefixes.TryAdd(pair.Key[..dot], index);
            }
        }

        internal FileEntry FindTexture(string id, IReadOnlyDictionary<string, FileEntry> files)
        {
            if (ModConfig.Instance.GetTextureExtensionSet().Contains(Path.GetExtension(id)))
                return paths.GetValueOrDefault(id);
            if (stems.TryGetValue(id, out var entry))
                return entry;
            return prefixes.TryGetValue(id, out var prefix) ? files[keys[prefix]] : default;
        }

        internal static bool Prefers(FileEntry candidate, FileEntry previous, IReadOnlyDictionary<string, int> providers)
        {
            if (previous.ModId == null)
                return true;
            var order = providers.GetValueOrDefault(candidate.ModId).CompareTo(providers.GetValueOrDefault(previous.ModId));
            return order != 0 ? order > 0 : ExtensionRank(candidate.FullPath) <= ExtensionRank(previous.FullPath);
        }

        private static int ExtensionRank(string path)
        {
            var extension = Path.GetExtension(path);
            var extensions = ModConfig.Instance.TextureExtensions;
            for (var i = 0; i < extensions.Count; i++)
                if (string.Equals(extensions[i], extension, StringComparison.OrdinalIgnoreCase))
                    return i;
            return int.MaxValue;
        }

        private static void Record(Dictionary<string, FileEntry> index, string key, FileEntry candidate,
            IReadOnlyDictionary<string, int> providers)
        {
            if (Prefers(candidate, index.GetValueOrDefault(key), providers))
                index[key] = candidate;
        }
    }
}
