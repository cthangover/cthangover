namespace Cthangover.Core.Mods.HotReload.Impls.LaunchArgs
{
    /// <summary>Result of <c>args.read</c>: the startup engine and user arguments and the effective user arguments.</summary>
    public class LaunchArgsState
    {
        /// <summary>Engine arguments before <c>--</c> at startup.</summary>
        public string[] StartupEngineArgs { get; set; }

        /// <summary>User arguments after <c>--</c> at startup.</summary>
        public string[] StartupUserArgs { get; set; }

        /// <summary>The user arguments later reads see (changed by <c>args.set</c>).</summary>
        public string[] EffectiveUserArgs { get; set; }
    }
}
