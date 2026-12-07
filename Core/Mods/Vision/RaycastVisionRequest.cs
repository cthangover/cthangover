namespace Cthangover.Core.Mods.Vision
{
    using Godot;

    /// <summary>Settings for a single raycast vision query in an active viewport.</summary>
    public sealed record RaycastVisionRequest
    {
        public string Dimension { get; init; } = "auto";
        public float Depth { get; init; } = 10;
        public float Radius { get; init; }
        public int Scan { get; init; } = 100;
        public int Max { get; init; } = 10;
        public string At { get; init; } = "center";
        public string Area { get; init; } = "point";
        public float ScreenRadius { get; init; } = 32;
        public Vector2? ScreenSize { get; init; }
        public bool Labels { get; init; } = true;
        public bool Ui { get; init; } = true;
        public int UiMax { get; init; } = 5;
    }
}
