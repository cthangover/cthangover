namespace Cthangover.Core.Mods.HotReload
{
    using Godot;

    /// <summary>One physics contact, measured along the path of the cast centre.</summary>
    public readonly record struct CameraCastContact(Node3D Node, float Distance, Vector3 Point);
}
