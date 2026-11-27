using Cthangover.Core.Utils;
using Godot;

namespace Cthangover.Core.Scenes.TscnBuild.ExtResourceBuilders
{
    /// <summary>Builds <see cref="Texture2D"/> from provider image bytes, including compressed DDS.</summary>
    public class TextureExtResourceBuilder : IExtResourceBuilder
    {
        /// <summary>Handles <c>[ext_resource type="Texture2D"]</c> entries (the registry's default for unhandled types).</summary>
        public string ResourceType => "Texture2D";

        /// <summary>Decodes the referenced image and uploads it in its native format.</summary>
        public Resource Build(byte[] data, string path)
        {
            using var image = TextureImages.Decode(data, path, out _);
            return image == null ? null : ImageTexture.CreateFromImage(image);
        }
    }
}
