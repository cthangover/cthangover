namespace Cthangover.Core.Mods.HotReload.Impls.SceneSwitch
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>scene.switch</c>.</summary>
    public sealed class SceneSwitchInput
    {
        /// <summary>Logical scene name.</summary>
        [JsonRequired]
        [MinLength(1)]
        [Description("Logical scene name registered by a mod (the \"name\" in mods/*/scenes/*.json).")]
        public string Scene { get; init; }
    }
}
