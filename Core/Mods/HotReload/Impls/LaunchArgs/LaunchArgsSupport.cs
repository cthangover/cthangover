namespace Cthangover.Core.Mods.HotReload.Impls.LaunchArgs
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text.Json.Nodes;
    using Cthangover.Core.Games;

    /// <summary>Projections of launch arguments shared by the <c>args.*</c> commands; no command logic.</summary>
    internal static class LaunchArgsSupport
    {
        /// <summary>Fills <paramref name="state"/> with the startup arguments and the effective <paramref name="current"/> list.</summary>
        internal static T Fill<T>(T state, GameLaunchArgs current) where T : LaunchArgsState
        {
            var startup = GameLaunchArgs.Startup;
            state.StartupEngineArgs = startup.EngineArgs.ToArray();
            state.StartupUserArgs = startup.UserArgs.ToArray();
            state.EffectiveUserArgs = current.UserArgs.ToArray();
            return state;
        }

        /// <summary>A parsed parameter value as JSON; unknown value types fall back to their invariant text.</summary>
        internal static JsonNode Value(object value) => value switch
        {
            null => null,
            bool boolean => JsonValue.Create(boolean),
            string text => JsonValue.Create(text),
            int number => JsonValue.Create(number),
            long number => JsonValue.Create(number),
            float number => JsonValue.Create(number),
            double number => JsonValue.Create(number),
            decimal number => JsonValue.Create(number),
            IEnumerable<string> list => new JsonArray(list.Select(item => (JsonNode)item).ToArray()),
            JsonNode json => json.DeepClone(),
            _ => JsonValue.Create(Convert.ToString(value, CultureInfo.InvariantCulture)),
        };
    }
}
