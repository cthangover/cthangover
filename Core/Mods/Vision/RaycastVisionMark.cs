namespace Cthangover.Core.Mods.Vision
{
    using Godot;

    /// <summary>A label anchor borrowed by instance ID so the overlay cannot keep removed scene objects alive.</summary>
    internal readonly record struct RaycastVisionMark(string Text, ulong NodeId, Vector3 LocalPoint, bool OnCanvas = false);
}
