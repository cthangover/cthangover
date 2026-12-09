namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    /// <summary>The case a running test run is executing.</summary>
    public sealed class TestRunProgress
    {
        /// <summary>Suite (mod) id.</summary>
        public string Suite { get; init; }

        /// <summary>Case name.</summary>
        public string Test { get; init; }

        /// <summary>One-based position within the suite.</summary>
        public int Index { get; init; }

        /// <summary>Cases in the suite.</summary>
        public int Total { get; init; }

        /// <summary>Wall seconds since the case started.</summary>
        public double CaseSeconds { get; init; }
    }
}
