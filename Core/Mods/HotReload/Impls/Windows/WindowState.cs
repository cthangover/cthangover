namespace Cthangover.Core.Mods.HotReload.Impls.Windows
{
    using System.Text.Json.Serialization;

    /// <summary>Result of <c>window.read</c> and <c>window.apply</c>: the live main window after any change.</summary>
    public sealed class WindowState
    {
        /// <summary>Window mode, lower-case Godot name (windowed, minimized, maximized, fullscreen, exclusivefullscreen).</summary>
        public string Mode { get; init; }

        /// <summary>Client size [width, height] in pixels.</summary>
        public int[] Window { get; init; }

        /// <summary>3D render viewport size [width, height] in pixels.</summary>
        public int[] Viewport { get; init; }

        /// <summary>Visible UI rectangle size [width, height] in logical pixels.</summary>
        public float[] UiViewport { get; init; }

        /// <summary>Content scale factor of the root window.</summary>
        public float UiScale { get; init; }

        /// <summary>3D scaling of the root viewport.</summary>
        [JsonPropertyName("render_scale_3d")]
        public float RenderScale3D { get; init; }
    }
}
