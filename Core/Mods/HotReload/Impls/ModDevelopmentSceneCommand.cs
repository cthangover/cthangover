namespace Cthangover.Core.Mods.HotReload.Impls
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Nodes;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Scenes;
    using Cthangover.Core.Utils;

    /// <summary>Requests a normal logical scene transition from the live process.</summary>
    public sealed class ModDevelopmentSceneCommand : IModDevelopmentCommand
    {
        /// <inheritdoc />
        public IReadOnlyCollection<string> Commands { get; } = new[] { "scene.switch" };

        /// <inheritdoc />
        public string Description { get; } = "scene.switch: requests a normal logical scene transition from the live process; scene is a mod-registered logical scene name.";

        /// <inheritdoc />
        public Task<JsonNode> ExecuteAsync(ModDevelopmentContext context, string command, CancellationToken token)
        {
            var scene = context.Require("scene");
            var scenes = context.Tree.Root.GetNode<SceneManager>("SceneManager");
            if (!scenes.HasScene(scene))
            {
                var message = "Unknown logical scene: " + scene;
                GameLogger.LogStructured("SCENE", message, LogLevel.Error,
                    new Dictionary<string, object> { ["code"] = "scene.not_registered", ["missing"] = scene });
                throw new ArgumentException(message);
            }
            scenes.SwitchScene(scene);
            context.MarkChanged();
            return Task.FromResult<JsonNode>(new JsonObject { ["requested"] = scene, ["scene"] = scenes.CurrentSceneName });
        }
    }
}
