namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Text.Json.Serialization;

    /// <summary>area=node variant.</summary>
    public sealed class AreaNodeInput : AreaInput
    {
        [JsonRequired]
        public string Path { get; init; }
    }
}
