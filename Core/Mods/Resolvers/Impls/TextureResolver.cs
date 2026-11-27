using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using Cthangover.Core.Bootstrap;
using Cthangover.Core.Utils;
using Godot;

namespace Cthangover.Core.Mods.Resolvers
{
    /// <summary>
    /// Collects and resolves provider textures, including native compressed DDS.
    /// Textures are grouped into logical directories defined by
    /// <see cref="ModConfig.TextureGroups"/> (e.g. "textures/portraits",
    /// "textures/backgrounds"). Files are collected via
    /// <see cref="FileListResolver"/>, filtered by the configured
    /// texture extensions, and deduplicated — later mods in load order
    /// override earlier ones with the same logical name.
    ///
    /// Resolution decodes the raw image bytes into a Godot
    /// <see cref="ImageTexture"/> and caches the result in memory.
    /// </summary>
    public class TextureResolver : ModAssetResolver
    {
        /// <inheritdoc />
        public override string Id => "textures";

        /// <summary>
        /// Collected file entries. The reference is written once after the
        /// build completes, hence <c>volatile</c> so other threads observe the
        /// fully-populated dictionary instead of a stale null.
        /// </summary>
        private volatile Dictionary<string, FileEntry> _fileCache;

        /// <summary>
        /// Resolved Godot textures, keyed by logical name.
        /// <see cref="ConcurrentDictionary"/> because <see cref="Resolve"/> and
        /// <see cref="ClearCache"/> may run from different threads; a plain
        /// dictionary corrupts under concurrent writes.
        /// </summary>
        private readonly ConcurrentDictionary<string, (FileEntry Source, ImageTexture Texture)> _resolvedCache = new();

        /// <summary>
        /// Collects all texture file entries from every configured
        /// texture group directory. Deduplicates by logical name
        /// (filename without extension) — later mods in load order win.
        /// Caches the result for subsequent calls.
        /// </summary>
        public Dictionary<string, FileEntry> Collect()
        {
            Context.Initialize();

            if (_fileCache != null)
                return _fileCache;

            var result = new Dictionary<string, FileEntry>(StringComparer.OrdinalIgnoreCase);
            var textureGroups = ModConfig.Instance.TextureGroups;
            var textureExts = ModConfig.Instance.GetTextureExtensionSet();

            var fileListResolver = Context.GetResolver<FileListResolver>();
            if (fileListResolver == null)
            {
                _fileCache = result;
                return result;
            }

            var priorities = fileListResolver.TextureProviderPriorities();
            foreach (var group in textureGroups)
            {
                var files = fileListResolver.Collect(group);
                foreach (var kvp in files)
                {
                    var ext = Path.GetExtension(kvp.Key);
                    if (textureExts.Contains(ext))
                    {
                        var textureName = Path.GetFileNameWithoutExtension(kvp.Key);
                        var previous = result.GetValueOrDefault(textureName);
                        if (!TextureFileIndex.Prefers(kvp.Value, previous, priorities))
                            continue;
                        if (previous.ModId != null && previous.ModId != kvp.Value.ModId)
                        {
                            GameLogger.Log("MODS", $"texture conflict: '{textureName}' from mod '{kvp.Value.ModId}' overrides previous", LogLevel.Warning);
                            AppServices.Current.Conflicts.RecordConflict("texture", textureName, kvp.Value.ModId, result[textureName].ModId, false);
                        }
                        result[textureName] = kvp.Value;
                    }
                }
            }

            _fileCache = result;
            GameLogger.Log("MODS", $"CollectTextures → {result.Count} texture(s)");

            return result;
        }

        /// <summary>Resolves a logical texture or explicit filename and caches the renderer-ready resource.</summary>
        public Texture2D Resolve(string textureName)
        {
            if (string.IsNullOrWhiteSpace(textureName))
                return null;
            var cached = TryGetCached(textureName);
            if (cached != null)
                return cached;

            var entry = FindEntry(textureName);
            if (entry.ModId == null)
            {
                GameLogger.Log("MODS", $"ResolveTexture: '{textureName}' not found in any mod", LogLevel.Error);
                return null;
            }

            using var image = Decode(entry);
            if (image == null)
                return null;

            var texture = ImageTexture.CreateFromImage(image);
            if (texture == null)
                return null;
            var winner = _resolvedCache.GetOrAdd(textureName, (entry, texture));
            if (winner.Texture != texture)
                texture.Dispose();
            return winner.Texture;
        }

        private FileEntry FindEntry(string name)
        {
            var normalized = ModPath.Normalize(name);
            var explicitFile = ModConfig.Instance.GetTextureExtensionSet().Contains(Path.GetExtension(normalized));
            if (!explicitFile && !normalized.Contains('/'))
                return Collect().GetValueOrDefault(normalized);

            var files = Context.GetResolver<FileListResolver>();
            if (files == null)
                return default;
            var priorities = files.TextureProviderPriorities();
            FileEntry selected = default;
            foreach (var group in ModConfig.Instance.TextureGroups)
            {
                var prefix = group + "/";
                var id = normalized.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? normalized[prefix.Length..] : normalized;
                var candidate = files.FindTexture(group, id);
                if (candidate.ModId != null && TextureFileIndex.Prefers(candidate, selected, priorities))
                    selected = candidate;
            }

            if (selected.ModId == null && !explicitFile)
                return Collect().GetValueOrDefault(Path.GetFileName(normalized));
            return selected;
        }

        private Image Decode(FileEntry entry)
        {
            var data = Context.ReadFileBinary(entry.ModId, entry.FullPath);
            var image = TextureImages.Decode(data, entry.FullPath, out var error);
            if (image == null)
                GameLogger.Log("MODS", $"ResolveTexture: '{entry.FullPath}' from '{entry.ModId}' could not be decoded ({error})", LogLevel.Error);
            return image;
        }

        internal int RefreshImage(string mod, string path)
        {
            var refreshed = 0;
            foreach (var pair in _resolvedCache)
            {
                var previous = pair.Value.Source;
                var selected = FindEntry(pair.Key);
                if ((previous.ModId != mod || previous.FullPath != path)
                    && (selected.ModId != mod || selected.FullPath != path))
                    continue;
                if (selected.ModId == null)
                {
                    _resolvedCache.TryRemove(pair);
                    continue;
                }

                var texture = pair.Value.Texture;
                if (!GodotObject.IsInstanceValid(texture))
                    continue;
                using var image = Decode(selected);
                if (image == null)
                    throw new InvalidOperationException("Image import failed: " + selected.FullPath);
                texture.SetImage(image);
                _resolvedCache.TryUpdate(pair.Key, (selected, texture), pair.Value);
                refreshed++;
            }
            return refreshed;
        }

        internal void RefreshIndex() => _fileCache = null;

        /// <summary>Returns the borrowed cached texture without resolving a file or decoding bytes.</summary>
        public Texture2D TryGetCached(string textureName)
            => textureName != null && _resolvedCache.TryGetValue(textureName, out var cached) ? cached.Texture : null;

        /// <inheritdoc />
        public override void ClearCache()
        {
            _fileCache = null;
            _resolvedCache.Clear();
        }
    }

    /// <summary>
    /// Static convenience accessor for <see cref="TextureResolver"/>,
    /// proxying through <see cref="ModManager.Instance.GetResolver{T}"/>.
    /// </summary>
    public static class Textures
    {
        /// <summary>Collects texture file entries from every configured texture group, keyed by basename.</summary>
        public static Dictionary<string, FileEntry> Collect()
            => ModManager.Instance.GetResolver<TextureResolver>()?.Collect();

        /// <summary>Decodes and caches the named texture; null on miss or decode failure.</summary>
        public static Texture2D Resolve(string name)
            => ModManager.Instance.GetResolver<TextureResolver>()?.Resolve(name);

        /// <summary>Returns the already-decoded texture instance, or null when not cached.</summary>
        public static Texture2D TryGetCached(string name)
            => ModManager.Instance.GetResolver<TextureResolver>()?.TryGetCached(name);
    }
}
