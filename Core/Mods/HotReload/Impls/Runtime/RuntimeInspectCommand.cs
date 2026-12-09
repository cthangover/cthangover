namespace Cthangover.Core.Mods.HotReload.Impls.Runtime
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>Reads the status, game time and optionally one detached save slot built from the live runtime.</summary>
    public sealed class RuntimeInspectCommand : ModDevelopmentCommand<RuntimeInspectInput, RuntimeSnapshot>
    {
        /// <inheritdoc />
        public override string Name => "runtime.inspect";

        /// <inheritdoc />
        public override string Description => "Reads the status, game minute and, with mod, that runtime save slot's detached state.";

        /// <inheritdoc />
        public override Task<RuntimeSnapshot> ExecuteAsync(RuntimeInspectInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(RuntimeQuery.Inspect(context.Tree, input.Mod));
    }
}
