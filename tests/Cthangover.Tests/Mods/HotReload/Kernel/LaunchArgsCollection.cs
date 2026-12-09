namespace Cthangover.Tests.Mods.HotReload.Kernel
{
    /// <summary>
    /// Serializes the test classes that change or depend on the process-wide effective launch arguments
    /// (<c>GameLaunchArgs.SetCurrent</c>), such as the development-control guard of the kernel commands.
    /// </summary>
    [CollectionDefinition(Name)]
    public sealed class LaunchArgsCollection
    {
        public const string Name = "launch-args";
    }
}
