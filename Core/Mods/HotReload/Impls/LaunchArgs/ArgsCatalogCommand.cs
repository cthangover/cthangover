namespace Cthangover.Core.Mods.HotReload.Impls.LaunchArgs
{
    using System;
    using System.Linq;
    using System.Runtime.Loader;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Games;
    using Cthangover.Core.Games.LaunchParameters;
    using Cthangover.Core.Utils;

    /// <summary>Lists registered launch parameters with format, documentation and parsed startup/effective values.</summary>
    public sealed class ArgsCatalogCommand : ModDevelopmentCommand<ArgsCatalogInput, ArgsCatalogOutput>
    {
        /// <inheritdoc />
        public override string Name => "args.catalog";

        /// <inheritdoc />
        public override string Description => "Lists registered launch parameter keys, owners, formats, documentation and parsed startup/effective values (optional key).";

        /// <inheritdoc />
        public override Task<ArgsCatalogOutput> ExecuteAsync(ArgsCatalogInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            var startup = GameLaunchArgs.Startup;
            var current = GameLaunchArgs.Current;
            var entries = Reflections.FindAndCreate<LaunchParameter>()
                .Where(parameter => input.Key == null || string.Equals(parameter.Key, input.Key, StringComparison.Ordinal))
                .OrderBy(parameter => parameter.Key, StringComparer.Ordinal)
                .Select(parameter => Entry(parameter, startup, current))
                .ToArray();
            return Task.FromResult(new ArgsCatalogOutput { Parameters = entries });
        }

        private static LaunchParameterEntry Entry(LaunchParameter parameter, GameLaunchArgs startup, GameLaunchArgs current)
        {
            var initial = startup.Bind(parameter);
            var effective = current.Bind(parameter);
            var owner = AssemblyLoadContext.GetLoadContext(parameter.GetType().Assembly) as ModLoadContext;
            return new LaunchParameterEntry
            {
                Key = parameter.Key,
                Owner = owner?.ModId ?? "__core__",
                Documentation = parameter.Documentation,
                Format = parameter.Format,
                StartupSpecified = initial.IsSpecified,
                StartupValue = LaunchArgsSupport.Value(initial.BoxedValue),
                EffectiveSpecified = effective.IsSpecified,
                EffectiveValue = LaunchArgsSupport.Value(effective.BoxedValue),
            };
        }
    }
}
