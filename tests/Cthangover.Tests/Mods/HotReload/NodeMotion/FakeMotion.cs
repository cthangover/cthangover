namespace Cthangover.Tests.Mods.HotReload.NodeMotion
{
    using Cthangover.Core.Mods.HotReload.Impls.NodeMotion;

    /// <summary>A motion whose validity the test controls and which records whether it was killed.</summary>
    public sealed class FakeMotion : INodeMotion
    {
        public bool IsValid { get; set; } = true;

        public bool Killed { get; private set; }

        public void Kill()
        {
            Killed = true;
            IsValid = false;
        }
    }
}
