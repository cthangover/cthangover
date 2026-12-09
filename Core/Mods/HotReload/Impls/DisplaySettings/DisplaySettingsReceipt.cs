namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using System;

    /// <summary>
    /// What one <c>settings.apply</c> changed: the owned settings (<see cref="Mask"/>), their live values before and
    /// after, and their profile values before and after, so a restore can verify nothing newer touched them.
    /// </summary>
    internal sealed record DisplaySettingsReceipt(Guid Id, DevelopmentDisplayValues Mask, DevelopmentDisplayValues Previous,
        DevelopmentDisplayValues Effective, DevelopmentDisplayValues PreviousProfile, DevelopmentDisplayValues AppliedProfile,
        bool Persisted);
}
