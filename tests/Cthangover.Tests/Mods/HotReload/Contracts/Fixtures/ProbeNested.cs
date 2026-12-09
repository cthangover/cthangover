namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>Nested object of the probe input, so field paths get a parent segment.</summary>
    public sealed class ProbeNested
    {
        [Range(0, 9)]
        public int Depth { get; init; }
    }
}
