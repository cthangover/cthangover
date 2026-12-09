namespace Cthangover.Core.Mods.HotReload.Impls.Errors
{
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Utils;

    /// <summary>Serves the structured warning/error tail, including compiler diagnostics, above a caller's cursor.</summary>
    public sealed class ErrorsPullCommand : ModDevelopmentCommand<ErrorsPullInput, ErrorFeedPage>
    {
        /// <inheritdoc />
        public override string Name => "errors.pull";

        /// <inheritdoc />
        public override string Description => "Returns buffered warnings and compiler errors after since (max 1..512, level warning|error, optional mod); pass the reply's next for the next page.";

        /// <summary>A read-only observer admitted while a test run is in progress.</summary>
        public override ModDevelopmentAvailability Availability => ModDevelopmentAvailability.DuringTestRun;

        /// <inheritdoc />
        public override Task<ErrorFeedPage> ExecuteAsync(ErrorsPullInput input, ModDevelopmentContext context, CancellationToken token)
        {
            var minimum = input.Level == ErrorsPullLevel.Error ? LogLevel.Error : LogLevel.Warning;
            return Task.FromResult(ErrorFeedReader.Read(new ErrorFeedPage(), input.Since, input.Max, minimum, input.Mod));
        }
    }
}
