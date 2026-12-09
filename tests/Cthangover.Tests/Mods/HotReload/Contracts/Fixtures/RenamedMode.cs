namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    using System.Text.Json.Serialization;

    /// <summary>Closed string set whose wire names are partly pinned, e.g. a hyphenated legacy value.</summary>
    public enum RenamedMode
    {
        Plain,
        [JsonStringEnumMemberName("filtered-support")]
        FilteredSupport,
        ReuseContacts,
    }
}
