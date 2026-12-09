namespace Cthangover.Core.Mods.HotReload.Impls.Diagnose
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Mods.HotReload.Impls.Errors;
    using Cthangover.Core.Mods.HotReload.Impls.Inspect;
    using Cthangover.Core.Mods.HotReload.Impls.Runtime;
    using Cthangover.Core.Utils;

    /// <summary>Returns the process context, a bounded error page and optionally one mod's compiler/cache facts in one call.</summary>
    public sealed class DiagnoseCommand : ModDevelopmentCommand<DiagnoseInput, DiagnoseOutput>
    {
        /// <inheritdoc />
        public override string Name => "diagnose";

        /// <inheritdoc />
        public override string Description => "Startup phase, active game and recent warnings/errors in one reply; optional mod (adds its state and cache), since (cursor) and limit 1..100.";

        /// <inheritdoc />
        public override Task<DiagnoseOutput> ExecuteAsync(DiagnoseInput input, ModDevelopmentContext context, CancellationToken token)
        {
            var result = ErrorFeedReader.Read(new DiagnoseOutput(), input.Since, input.Limit, LogLevel.Warning, input.Mod);
            result.Status = RuntimeQuery.Fill(new ProcessStatus(), context.Tree);
            if (input.Mod != null)
            {
                result.Mod = ModFacts.Mod(input.Mod);
                result.Cache = ModFacts.Compilation(input.Mod);
            }
            return Task.FromResult(result);
        }
    }
}
