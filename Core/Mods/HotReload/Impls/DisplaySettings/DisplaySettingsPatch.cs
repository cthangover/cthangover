namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Explicit display values of <c>settings.apply</c>; omitted members stay as they are.</summary>
    public sealed class DisplaySettingsPatch
    {
        /// <summary>Frame cap.</summary>
        [Range(0, 1000)]
        [Description("Frame cap; 0 is uncapped.")]
        public int? MaxFps { get; init; }

        /// <summary>Vsync on or off.</summary>
        [Description("Vsync on or off.")]
        public bool? VsyncEnabled { get; init; }

        /// <summary>3D render scale.</summary>
        [Range(0.25, 1)]
        [JsonPropertyName("render_scale_3d")]
        [Description("3D render scale.")]
        public float? RenderScale3D { get; init; }
    }
}
