namespace Cthangover.Core.Mods.HotReload.Impls.Nodes
{
    /// <summary>One entry of a node's Godot property list.</summary>
    public sealed class NodePropertyDescriptor
    {
        /// <summary>Property name.</summary>
        public string Name { get; init; }

        /// <summary>Godot <c>Variant.Type</c> name.</summary>
        public string Type { get; init; }

        /// <summary>Godot <c>PropertyUsageFlags</c> bits.</summary>
        public int Usage { get; init; }
    }
}
