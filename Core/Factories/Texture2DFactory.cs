using System.Collections.Generic;
using System.IO;
using Cthangover.Core.Mods;
using Cthangover.Core.Utils;
using Godot;

namespace Cthangover.Core.Factories
{
    /// <summary>Resolves mod textures using the shared provider priority and retains native compression on upload.</summary>
    public abstract class Texture2DFactory : PrefabFactory<Texture2D>
    {
        protected Texture2DFactory(string factoryKey, int fallbackCacheSize)
            : base(factoryKey, fallbackCacheSize) { }

        /// <summary>The mod texture formats admitted by this factory's group index.</summary>
        protected override List<string> Extensions => ModConfig.Instance.TextureExtensions;

        /// <inheritdoc />
        protected override Texture2D LoadAsset(string id)
        {
            var entry = TextureUtils.ResolveFile(GroupName, id);
            if (entry.ModId == null)
                return null;
            var bytes = ModManager.Instance.ReadFileBinary(entry.ModId, entry.FullPath);
            return ConvertFromBytes(id, bytes, Path.GetExtension(entry.FullPath));
        }

        /// <summary>Uploads a provider image and releases its temporary CPU storage.</summary>
        protected override Texture2D ConvertFromBytes(string id, byte[] data, string extension)
        {
            using var image = TextureImages.Decode(data, extension, out var error);
            if (image != null)
                return ImageTexture.CreateFromImage(image);
            GameLogger.Log("FACTORY", $"Could not decode texture '{id}' ({extension}, {error})", LogLevel.Error);
            return null;
        }
    }
}
