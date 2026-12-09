namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using System.Text.Json.Serialization;

    /// <summary>Display values as replied; a member is null when it is unknown (vsync headless) or not part of the patch.</summary>
    public sealed class DisplayValues
    {
        /// <summary>Frame cap; 0 is uncapped.</summary>
        public int? MaxFps { get; init; }

        /// <summary>Whether vsync is on.</summary>
        public bool? VsyncEnabled { get; init; }

        /// <summary>Godot vsync mode, lower case.</summary>
        public string VsyncMode { get; init; }

        /// <summary>3D render scale.</summary>
        [JsonPropertyName("render_scale_3d")]
        public float? RenderScale3D { get; init; }
    }
}
