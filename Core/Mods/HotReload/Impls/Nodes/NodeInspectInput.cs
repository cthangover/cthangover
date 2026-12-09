namespace Cthangover.Core.Mods.HotReload.Impls.Nodes
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>node.inspect</c>.</summary>
    public sealed class NodeInspectInput
    {
        /// <summary>Node to read.</summary>
        [JsonRequired]
        [MinLength(1)]
        [Description("Node path from the root, e.g. /root/SceneManager.")]
        public string Path { get; init; }

        /// <summary>Godot properties to read.</summary>
        [MaxLength(64)]
        [Description("Godot properties to read.")]
        public string[] Properties { get; init; }

        /// <summary>Managed instance fields to read.</summary>
        [MaxLength(64)]
        [Description("Managed (C#) instance fields to read, including private ones.")]
        public string[] Fields { get; init; }

        /// <summary>Also list property descriptors.</summary>
        [Description("Also list the node's property names, types and usage flags.")]
        public bool ListProperties { get; init; }
    }
}
