namespace Cthangover.Core.Games.LaunchParameters
{
    using System.Globalization;
    using Godot;

    /// <summary>Overrides the saved mode and size for this launch only.</summary>
    public sealed class WindowResolutionParameter : LaunchParameter<Vector2I>
    {
        /// <summary>Creates the absent parameter.</summary>
        public WindowResolutionParameter() { }

        /// <summary>Accepts a positive client width and height in pixels.</summary>
        public WindowResolutionParameter(string raw) : this(ParseSize(raw)) { }

        private WindowResolutionParameter(Vector2I size) : base(size, size != Vector2I.Zero) { }

        /// <inheritdoc />
        public override string Key => "window-resolution";

        /// <inheritdoc />
        public override string Format => "WIDTHxHEIGHT";

        /// <inheritdoc />
        public override string Documentation => "Starts in a window of the requested client size without changing the saved display profile.";

        private static Vector2I ParseSize(string raw)
        {
            var parts = raw?.Split('x');
            if (parts?.Length == 2
                && int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var width) && width > 0
                && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var height) && height > 0)
                return new Vector2I(width, height);
            return Vector2I.Zero;
        }
    }
}
