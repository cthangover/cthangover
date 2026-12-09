namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Flat probe input covering required, ranged, enum, array and nested members.</summary>
    public sealed class ProbeInput
    {
        [JsonRequired]
        [Description("Name echoed back.")]
        public string Name { get; init; }

        [Range(1, 50)]
        public int Limit { get; init; } = 30;

        [Range(0, int.MaxValue)]
        public int Offset { get; init; }

        public ProbeMode Mode { get; init; } = ProbeMode.Fast;

        [MaxLength(3)]
        public string[] Tags { get; init; }

        public ProbeNested Nested { get; init; }
    }
}
