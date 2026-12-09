namespace Cthangover.Core.Mods.HotReload.Impls.Inspect
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>Paging and text search shared by the areas that return lists.</summary>
    public abstract class InspectPageInput : InspectInput
    {
        /// <summary>Case-insensitive substring filter.</summary>
        [Description("Case-insensitive part of a name, path or key.")]
        public string Query { get; init; }

        /// <summary>Page start.</summary>
        [Range(0, int.MaxValue)]
        public int Offset { get; init; }

        /// <summary>Page size.</summary>
        [Range(1, 100)]
        public int Limit { get; init; } = 20;
    }
}
