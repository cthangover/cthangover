namespace Cthangover.Core.Mods.HotReload.Impls.Vision
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Arguments of <c>vision.raycast</c>. <c>dimension</c> is a pattern-checked string rather than an enum because its
    /// wire values (<c>2d</c>, <c>3d</c>) start with digits, which enum member names cannot.
    /// </summary>
    public sealed class VisionRaycastInput
    {
        /// <summary>World to read.</summary>
        [RegularExpression("auto|2d|3d")]
        [Description("auto (3D when a Camera3D is active), 2d or 3d.")]
        public string Dimension { get; init; } = "auto";

        /// <summary>3D ray length in metres.</summary>
        [Range(0.01, 100)]
        [Description("3D ray length in metres.")]
        public float Depth { get; init; } = 10;

        /// <summary>3D swept-sphere radius in metres.</summary>
        [Range(0, 8)]
        [Description("3D swept-sphere radius in metres; 0 for a thin ray.")]
        public float Radius { get; init; }

        /// <summary>Node visit budget.</summary>
        [Range(1, 256)]
        [Description("Maximum candidates visited.")]
        public int Scan { get; init; } = 100;

        /// <summary>Result budget.</summary>
        [Range(1, 64)]
        [Description("Maximum hits returned.")]
        public int Max { get; init; } = 10;

        /// <summary>Area centre.</summary>
        [Description("Centre of the screen area.")]
        public VisionAt At { get; init; } = VisionAt.Center;

        /// <summary>Screen area shape.</summary>
        [Description("Screen area for 2D and screen UI.")]
        public VisionArea Area { get; init; } = VisionArea.Point;

        /// <summary>Circle radius in pixels.</summary>
        [Range(1, 4096)]
        [Description("Radius in logical pixels for area=circle.")]
        public float ScreenRadius { get; init; } = 32;

        /// <summary>Rectangle size in pixels.</summary>
        [MinLength(2)]
        [MaxLength(2)]
        [Description("[width, height] in logical pixels (1..4096 each); required for area=rect.")]
        public float[] Size { get; init; }

        /// <summary>Show player labels.</summary>
        [Description("Show matching player labels over the hits; false clears them.")]
        public bool Labels { get; init; } = true;

        /// <summary>Include screen UI.</summary>
        [Description("Also read screen UI controls.")]
        public bool Ui { get; init; } = true;

        /// <summary>Screen UI result budget in 3D.</summary>
        [Range(1, 20)]
        [Description("Maximum screen UI hits in 3D, reported separately.")]
        public int UiMax { get; init; } = 5;
    }
}
