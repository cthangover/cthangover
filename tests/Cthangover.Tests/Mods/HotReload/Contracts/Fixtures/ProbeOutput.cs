namespace Cthangover.Tests.Mods.HotReload.Contracts.Fixtures
{
    /// <summary>Echo of the bound probe input and the envelope operation id seen by the command.</summary>
    public sealed class ProbeOutput
    {
        public string Name { get; init; }

        public int Limit { get; init; }

        public ProbeMode Mode { get; init; }

        public string OperationId { get; init; }
    }
}
