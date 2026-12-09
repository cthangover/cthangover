namespace Cthangover.Core.Mods.HotReload.Impls.Runtime
{
    /// <summary>Result of <c>status</c>: process identity plus the active mod ids.</summary>
    public class RuntimeStatus : ProcessStatus
    {
        /// <summary>Active mod ids, sorted ordinally.</summary>
        public string[] Mods { get; set; }
    }
}
