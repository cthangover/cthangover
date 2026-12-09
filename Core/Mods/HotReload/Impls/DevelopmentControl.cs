namespace Cthangover.Core.Mods.HotReload.Impls
{
    using Cthangover.Core.Games;
    using Cthangover.Core.Games.LaunchParameters;

    /// <summary>
    /// The one guard for commands that a process launched with <c>--no-development-control</c> must refuse
    /// (<c>tests.*</c>, <c>log.*</c>, <c>app.quit</c>). Both the startup and the effective launch arguments are
    /// checked: <c>args.set</c> can add the switch at run time but can never remove the startup one. The refusal
    /// carries the stable code <see cref="DisabledCode"/> so a client can tell it from an ordinary mistake.
    /// </summary>
    internal static class DevelopmentControl
    {
        /// <summary>The reply code of the refusal.</summary>
        internal const string DisabledCode = "development_control_disabled";

        /// <summary>True when either the startup or the effective arguments carry <c>--no-development-control</c>.</summary>
        internal static bool IsDisabled => GameLaunchArgs.Startup.Contains<NoDevelopmentControlParameter>()
            || GameLaunchArgs.Current.Contains<NoDevelopmentControlParameter>();

        /// <summary>Refuses with <see cref="DisabledCode"/> when development control is disabled.</summary>
        internal static void Ensure()
        {
            if (IsDisabled)
                throw new ModDevelopmentRefusalException(DisabledCode,
                    "development control is disabled for this process (--no-development-control); start the game without that switch to use this command.");
        }
    }
}
