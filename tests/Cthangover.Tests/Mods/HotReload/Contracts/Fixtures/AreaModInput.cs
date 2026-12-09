namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>area=mod variant.</summary>
    public sealed class AreaModInput : AreaInput
    {
        [RegularExpression("[a-z_]{1,16}")]
        public string Mod { get; init; }

        [Range(1, 100)]
        public int Limit { get; init; } = 20;
    }
}
