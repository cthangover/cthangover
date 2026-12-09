namespace Cthangover.Core.Mods.HotReload.Impls.Windows
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>Reads the live main window: mode, client size, viewport sizes and scales.</summary>
    public sealed class WindowReadCommand : ModDevelopmentCommand<WindowReadInput, WindowState>
    {
        /// <inheritdoc />
        public override string Name => "window.read";

        /// <inheritdoc />
        public override string Description => "Reads the live window mode, client size, 3D and UI viewport sizes, UI scale and 3D render scale.";

        /// <inheritdoc />
        public override Task<WindowState> ExecuteAsync(WindowReadInput input, ModDevelopmentContext context, CancellationToken token)
            => Task.FromResult(WindowSupport.Read(WindowSupport.Root(context)));
    }
}
