namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.Json;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Bootstrap;
    using Cthangover.Core.Games;
    using Cthangover.Core.Games.LaunchParameters;
    using Cthangover.Core.Scenes;
    using Godot;

    /// <summary>Authorizes process exit while the dispatcher still owns the live game and response.</summary>
    public sealed class ModDevelopmentQuitCommand : IModDevelopmentCommand
    {
        /// <summary>Names the terminal application command.</summary>
        public IReadOnlyCollection<string> Commands { get; } = new[] { "app.quit" };

        /// <summary>Describes the normal shutdown and the only explicit override for unsaved state.</summary>
        public string Description { get; } = "app.quit: requests normal application shutdown after the reply is sent. Requires operation_id. Unsaved data blocks shutdown unless destroy_unsaved_data_and_accept_loss=true is explicitly supplied with human consent.";

        internal static bool Matches(JsonObject request) =>
            request["command"] is JsonValue value && value.TryGetValue<string>(out var name) && name == "app.quit"
            && (request["provider"] == null || request["provider"] is JsonValue provider
                && provider.TryGetValue<string>(out var owner) && owner.Length == 0);

        /// <summary>Reports the potential loss before allowing the dispatcher to schedule shutdown.</summary>
        public Task<JsonNode> ExecuteAsync(ModDevelopmentContext context, string command, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (GameLaunchArgs.Startup.Contains<NoDevelopmentControlParameter>()
                || GameLaunchArgs.Current.Contains<NoDevelopmentControlParameter>())
                throw new InvalidOperationException("Development control is disabled for this process.");
            if (!Guid.TryParse(context.Require("operation_id"), out _))
                throw new ArgumentException("operation_id must be a GUID.");

            var discard = context.Request["destroy_unsaved_data_and_accept_loss"]?.GetValue<bool>() == true;
            var scene = SceneManager.GetCurrentSceneName();
            var current = context.Tree.CurrentScene;
            var inGame = !string.IsNullOrEmpty(scene)
                && (current?.HasMeta("shell_kind") == true || current?.IsInGroup("main_event_chain") == true);
            var unsaved = UnsavedState.Describe().Concat(inGame
                ? UnsavedState.DescribeGameplay(scene) : Array.Empty<string>()).Distinct().ToArray();
            context.Succeeded = unsaved.Length == 0 || discard;
            return Task.FromResult<JsonNode>(new JsonObject
            {
                ["accepted"] = context.Succeeded,
                ["operation_id"] = context.Request["operation_id"]?.DeepClone(),
                ["unsaved"] = JsonSerializer.SerializeToNode(unsaved),
                ["lost"] = JsonSerializer.SerializeToNode(context.Succeeded ? unsaved : Array.Empty<string>()),
                ["code"] = context.Succeeded ? "shutdown_accepted" : "unsaved_state"
            });
        }
    }
}
