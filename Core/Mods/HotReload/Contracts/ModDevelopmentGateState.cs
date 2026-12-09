namespace Cthangover.Core.Mods.HotReload.Contracts
{
    /// <summary>
    /// What is in progress when a request arrives, sampled by the game-side facade from the test runner and the
    /// transition owners. Kept as plain data so the gating rules stay testable without a running game.
    /// </summary>
    public readonly struct ModDevelopmentGateState
    {
        /// <summary>Captures one admission decision's inputs.</summary>
        public ModDevelopmentGateState(bool testRunActive, string transition)
        {
            TestRunActive = testRunActive;
            Transition = transition;
        }

        /// <summary>A test run is in progress.</summary>
        public bool TestRunActive { get; }

        /// <summary>Human-readable name of the transition in progress (e.g. "a game switch"), or null when none is.</summary>
        public string Transition { get; }
    }
}
