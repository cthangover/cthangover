namespace Cthangover.Core.Mods.HotReload.Impls.LaunchArgs
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Games;

    /// <summary>Reads the startup engine/user arguments and the effective user arguments.</summary>
    public sealed class ArgsReadCommand : ModDevelopmentCommand<ArgsReadInput, LaunchArgsState>
    {
        /// <inheritdoc />
        public override string Name => "args.read";

        /// <inheritdoc />
        public override string Description => "Shows the startup engine and user arguments and the effective user arguments.";

        /// <inheritdoc />
        public override Task<LaunchArgsState> ExecuteAsync(ArgsReadInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            return Task.FromResult(LaunchArgsSupport.Fill(new LaunchArgsState(), GameLaunchArgs.Current));
        }
    }
}
