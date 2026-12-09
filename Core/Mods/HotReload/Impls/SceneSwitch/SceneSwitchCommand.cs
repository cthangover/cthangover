namespace Cthangover.Core.Mods.HotReload.Impls.SceneSwitch
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Cthangover.Core.Scenes;
    using Cthangover.Core.Utils;

    /// <summary>
    /// Requests a normal logical scene transition from the live process. An unknown name is refused and also logged
    /// as the structured diagnostic <c>scene.not_registered</c>, which <c>log.query code=...</c> finds.
    /// </summary>
    public sealed class SceneSwitchCommand : ModDevelopmentCommand<SceneSwitchInput, SceneSwitchOutput>
    {
        /// <inheritdoc />
        public override string Name => "scene.switch";

        /// <inheritdoc />
        public override string Description => "Requests a normal logical scene transition; scene is a mod-registered logical scene name.";

        /// <inheritdoc />
        public override Task<SceneSwitchOutput> ExecuteAsync(SceneSwitchInput input, ModDevelopmentContext context, CancellationToken token)
        {
            var scenes = context.Tree.Root.GetNode<SceneManager>("SceneManager");
            if (!scenes.HasScene(input.Scene))
            {
                var message = "Unknown logical scene: " + input.Scene;
                GameLogger.LogStructured("SCENE", message, LogLevel.Error,
                    new Dictionary<string, object> { ["code"] = "scene.not_registered", ["missing"] = input.Scene });
                throw new ArgumentException($"field 'scene' received \"{input.Scene}\", which no loaded mod registers as a logical scene; use the \"name\" of a scene in mods/*/scenes/*.json.");
            }

            scenes.SwitchScene(input.Scene);
            context.MarkChanged();
            return Task.FromResult(new SceneSwitchOutput { Requested = input.Scene, Scene = scenes.CurrentSceneName });
        }
    }
}
