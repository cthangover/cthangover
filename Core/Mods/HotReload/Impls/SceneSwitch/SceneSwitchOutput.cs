namespace Cthangover.Core.Mods.HotReload.Impls.SceneSwitch
{
    /// <summary>
    /// Result of <c>scene.switch</c>. The switch is requested, not finished: <see cref="Scene"/> may still name the
    /// previous scene; poll <c>status</c> for the new one and for readiness.
    /// </summary>
    public sealed class SceneSwitchOutput
    {
        /// <summary>The scene name as requested.</summary>
        public string Requested { get; init; }

        /// <summary>The scene manager's current scene right after the request.</summary>
        public string Scene { get; init; }
    }
}
