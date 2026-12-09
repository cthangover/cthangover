namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    /// <summary>Input whose type graph returns to itself through an array.</summary>
    public sealed class RecursiveInput
    {
        public RecursiveInput[] Children { get; init; }
    }
}
