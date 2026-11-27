using Cthangover.Core.Mods;
using Cthangover.Core.Mods.Resolvers;
using Godot;

namespace Cthangover.Core.Utils
{
    /// <summary>
    /// Centralised texture-loading pipeline for the mod system. Because Godot's
    /// <c>ResourceLoader</c> cannot load assets embedded inside mod archives,
    /// this utility reads raw image bytes through <see cref="ModManager"/> and
    /// decodes them into <see cref="Godot.Texture2D"/> instances via Godot's
    /// <see cref="Image"/> API. It also performs extension-based key matching
    /// so that callers can omit file extensions when requesting textures.
    /// </summary>
    public static class TextureUtils
    {
        /// <summary>
        /// Loads a texture identified by <paramref name = "imagePath"/> from the
        /// mod group named <paramref name = "groupName"/>. The path is normalised
        /// (slashes, casing, optional extension) before it is matched against
        /// the file manifest maintained by <see cref="ModManager.Instance"/>.
        /// </summary>
        /// <param name = "groupName">
        /// The logical mod group whose file manifest will be searched.
        /// </param>
        /// <param name = "imagePath">
        /// A project-relative path to the image. Leading slashes are stripped,
        /// any <c>groupName/</c> prefix is removed, and the extension may be
        /// omitted. Explicit filenames select that format; logical names select the winning provider.
        /// </param>
        /// <returns>
        /// A decoded <see cref="Texture2D"/>, or <c>null</c> if the path is
        /// blank, no matching file is found, or decoding fails.
        /// </returns>
        public static Texture2D LoadFromModGroup(string groupName, string imagePath)
        {
            using var image = LoadImage(groupName, imagePath, readable: false);
            return image == null ? null : ImageTexture.CreateFromImage(image);
        }

        /// <summary>
        /// Decodes the same dependency/overlay/ZIP-aware image as <see cref="LoadFromModGroup"/>
        /// without uploading it to the GPU. The caller owns the returned image and must dispose it,
        /// including after deriving a cropped or resized authoring thumbnail. A missing named image
        /// retains the normal resource diagnostic; blank paths return null.
        /// </summary>
        public static Image LoadImageFromModGroup(string groupName, string imagePath)
            => LoadImage(groupName, imagePath, readable: true);

        private static Image LoadImage(string groupName, string imagePath, bool readable)
        {
            if (!GameEnvironment.IsRuntime)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return null;
            }

            var entry = ResolveFile(groupName, imagePath);
            if (entry.ModId == null)
            {
                GameLogger.Log("MODS", $"Texture '{imagePath}' was not found in group '{groupName}'", LogLevel.Error);
                return null;
            }

            var bytes = ModManager.Instance.ReadFileBinary(entry.ModId, entry.FullPath);
            var image = TextureImages.Decode(bytes, entry.FullPath, out var error, readable);
            if (image == null)
                GameLogger.Log("MODS", $"Texture '{entry.FullPath}' from '{entry.ModId}' could not be decoded ({error})", LogLevel.Error);
            return image;
        }

        internal static FileEntry ResolveFile(string groupName, string path)
        {
            var normalized = ModPath.Normalize(path);
            var prefix = groupName + "/";
            if (normalized.StartsWith(prefix, System.StringComparison.OrdinalIgnoreCase))
                normalized = normalized.Substring(prefix.Length);

            return ModManager.Instance.GetResolver<FileListResolver>()?.FindTexture(groupName, normalized) ?? default;
        }
    }
}
