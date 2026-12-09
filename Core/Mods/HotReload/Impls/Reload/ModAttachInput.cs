namespace Cthangover.Core.Mods.HotReload.Impls.Reload
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    /// <summary>Arguments of <c>mod.attach</c>, and the base of <c>mod.reload</c>'s.</summary>
    public class ModAttachInput
    {
        /// <summary>The development mod to stage.</summary>
        [JsonRequired]
        [RegularExpression(ModIdArgument.Pattern)]
        [Description("Id of the installed folder mod to stage with its affected dependencies.")]
        public string Mod { get; init; }

        /// <summary>Save and restore the live scene around the change.</summary>
        [Description("Save the live scene to a checkpoint and restore it after the change.")]
        public bool Checkpoint { get; init; }
    }
}
