namespace Cthangover.Core.Mods.HotReload.Impls.Catalog
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>The short catalogue of registered commands: owner, name, description and availability.</summary>
    public sealed class CommandsCommand : ModDevelopmentCommand<CommandsInput, CommandRow[]>
    {
        /// <inheritdoc />
        public override string Name => "commands";

        /// <inheritdoc />
        public override string Description => "Lists registered commands with owner, short description and availability; optional mod.";

        /// <summary>A read-only observer admitted while a test run is in progress.</summary>
        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTestRun;

        /// <inheritdoc />
        public override Task<CommandRow[]> ExecuteAsync(CommandsInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(ModDevelopmentCommands.Describe(input.Mod).Select(CommandCatalog.Row).ToArray());
    }
}
