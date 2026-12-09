namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    /// <summary>Confirms that a run's report was released.</summary>
    public sealed class TestsAcknowledgeOutput
    {
        /// <summary>The released run.</summary>
        public string RunId { get; init; }

        /// <summary>Always true.</summary>
        public bool Acknowledged { get; init; }
    }
}
