namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// <c>area=node</c>: with <c>path</c>, a snapshot of that node (as <c>node.inspect</c>); otherwise a bounded
    /// breadth-first search of the tree filtered by type, id, group and query.
    /// </summary>
    public sealed class InspectNodeInput : InspectPageInput
    {
        /// <summary>Exact node path from the root; switches to single-node inspection.</summary>
        [Description("Exact node path from the root; returns that node's snapshot instead of a search page.")]
        public string Path { get; init; }

        /// <summary>Part of the node's CLR type name (search).</summary>
        [Description("Part of the node's full CLR type name.")]
        public string Type { get; init; }

        /// <summary>Godot instance id (search).</summary>
        [Description("Godot instance id.")]
        public ulong? Id { get; init; }

        /// <summary>Node group (search).</summary>
        [Description("Godot node group.")]
        public string Group { get; init; }

        /// <summary>Godot properties to read (with path).</summary>
        [MaxLength(64)]
        [Description("Godot properties to read; requires path.")]
        public string[] Properties { get; init; }

        /// <summary>Managed instance fields to read (with path).</summary>
        [MaxLength(64)]
        [Description("Managed instance fields to read; requires path.")]
        public string[] Fields { get; init; }

        /// <summary>Also list property names, types and usage flags (with path).</summary>
        [Description("Also list the node's property names, types and usage flags; requires path.")]
        public bool ListProperties { get; init; }
    }
}
