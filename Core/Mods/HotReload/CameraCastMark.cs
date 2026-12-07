namespace Cthangover.Core.Mods.HotReload
{
    using Godot;

    /// <summary>A label anchor borrowed by instance ID so the overlay cannot keep removed scene objects alive.</summary>
    internal readonly record struct CameraCastMark(string Text, ulong NodeId, Vector3 LocalPoint, bool OnCanvas = false);
}
