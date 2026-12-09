namespace Cthangover.Core.Mods.HotReload.Impls.LaunchArgs
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Games;
    using Cthangover.Core.Games.LaunchParameters;
    using Cthangover.Core.Utils;

    /// <summary>
    /// Replaces the effective user argument list that later reads (and commands consulting launch switches) see.
    /// The startup list never changes. Every argument is checked against the registered parameters first, so an
    /// invalid value is refused without changing anything.
    /// </summary>
    public sealed class ArgsSetCommand : ModDevelopmentCommand<ArgsSetInput, ArgsSetOutput>
    {
        /// <inheritdoc />
        public override string Name => "args.set";

        /// <inheritdoc />
        public override string Description => "Replaces the effective user argument list (arguments: array of complete argument strings) for later reads.";

        /// <inheritdoc />
        public override Task<ArgsSetOutput> ExecuteAsync(ArgsSetInput input, ModDevelopmentContext context, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            var arguments = input.Arguments;
            for (var index = 0; index < arguments.Length; index++)
            {
                if (arguments[index] == null || arguments[index].Contains('\0'))
                    throw new ArgumentException($"field 'arguments[{index}]' must be a string without NUL characters.");
            }

            var current = GameLaunchArgs.Current;
            if (current.UserArgs.SequenceEqual(arguments, StringComparer.Ordinal))
                return Task.FromResult(LaunchArgsSupport.Fill(new ArgsSetOutput(), current));

            foreach (var definition in Reflections.FindAndCreate<LaunchParameter>())
            {
                for (var index = 0; index < arguments.Length; index++)
                {
                    if (definition.ParseOccurrence(arguments[index]) is { IsSpecified: false })
                        throw new ArgumentException($"field 'arguments[{index}]' received \"{arguments[index]}\", an invalid --{definition.Key} value; expected {definition.Format}.");
                }
            }

            var next = current.WithArguments(arguments.ToList());
            GameLaunchArgs.SetCurrent(next);
            context.MarkChanged();
            var result = LaunchArgsSupport.Fill(new ArgsSetOutput(), next);
            result.PreviousUserArgs = current.UserArgs.ToArray();
            return Task.FromResult(result);
        }
    }
}
