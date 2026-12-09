namespace Cthangover.Core.Mods.HotReload
{
    using System;

    /// <summary>
    /// When a development command may run besides the quiet state. Each command declares its own flags, so the set
    /// of commands admitted during a test run or a transition follows the loaded mods instead of a kernel list.
    /// <para>
    /// The gate reads the flags as follows: during a test run only commands with <see cref="DuringTestRun"/> pass.
    /// During a transition (hot reload, game switch, mod set reload) a command passes with
    /// <see cref="DuringTransition"/>, or with <see cref="DuringTestRun"/> while a test run is active too — test-run
    /// observers keep reading the run that drives the transition. A command declared available during a test run
    /// must not change the process: calling <see cref="ModDevelopmentContext.MarkChanged"/> from it is a contract
    /// violation reported to the caller. Diagnostic bookkeeping such as a journal bookmark is not a change and does
    /// not call it, so such commands may declare <see cref="DuringTestRun"/>.
    /// </para>
    /// </summary>
    [Flags]
    public enum ModDevelopmentAvailability
    {
        /// <summary>Runs only while neither a test run nor a transition is in progress.</summary>
        None = 0,

        /// <summary>A read-only observer admitted while a test run is in progress.</summary>
        DuringTestRun = 1,

        /// <summary>Admitted while a game transition is in progress, even without a test run.</summary>
        DuringTransition = 2,
    }
}
