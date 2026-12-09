namespace Cthangover.Core.Mods.HotReload.Impls.Journal
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>log.mark</c>.</summary>
    public sealed class LogMarkInput
    {
        /// <summary>Bookmark name; marking an existing name moves that bookmark.</summary>
        [JsonRequired]
        [MinLength(1)]
        [MaxLength(64)]
        [Description("Bookmark name; an existing bookmark of that name is replaced. At most 128 bookmarks per process.")]
        public string Name { get; init; }
    }
}
