namespace Cthangover.Core.Mods.HotReload.Impls.TestRuns
{
    using Cthangover.Core.Mods.Testing;

    /// <summary>One case outcome of a run.</summary>
    public sealed class TestsOutcome
    {
        /// <summary>Suite (mod) id.</summary>
        public string Suite { get; init; }

        /// <summary>Case name.</summary>
        public string Test { get; init; }

        /// <summary>Outcome.</summary>
        public ModTestStatus Status { get; init; }

        /// <summary>Wall-clock duration in milliseconds.</summary>
        public double DurationMs { get; init; }

        /// <summary>Failure or skip text, clipped to 1024 characters.</summary>
        public string Message { get; init; }

        /// <summary>Journal lines captured for the case.</summary>
        public int LogLines { get; init; }
    }
}
