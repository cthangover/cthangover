namespace Cthangover.Core.Mods.HotReload.Impls.Windows
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>Arguments of <c>window.apply</c>: a mode, a windowed size (width and height together), or both.</summary>
    public sealed class WindowApplyInput
    {
        /// <summary>Target mode; the current mode when omitted.</summary>
        [Description("Target window mode; the current mode when omitted.")]
        public WindowModeName? Mode { get; init; }

        /// <summary>Windowed client width.</summary>
        [Range(1, int.MaxValue)]
        [Description("Client width in pixels; windowed mode only, together with height.")]
        public int? Width { get; init; }

        /// <summary>Windowed client height.</summary>
        [Range(1, int.MaxValue)]
        [Description("Client height in pixels; windowed mode only, together with width.")]
        public int? Height { get; init; }
    }
}
