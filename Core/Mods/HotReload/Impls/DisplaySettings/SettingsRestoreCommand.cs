namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Undoes one <c>settings.apply</c> by its receipt, restoring only the settings that apply owned, and only if
    /// nothing changed them since (otherwise the newer change must be restored first).
    /// </summary>
    public sealed class SettingsRestoreCommand : ModDevelopmentCommand<SettingsRestoreInput, SettingsChangeOutput>
    {
        private readonly DisplaySettingsReceipts receipts = DisplaySettingsReceipts.Shared;

        /// <inheritdoc />
        public override string Name => "settings.restore";

        /// <inheritdoc />
        public override string Description => "Undoes one settings.apply by its restore_id, restoring only the settings it changed (live and, if persisted, the profile).";

        /// <inheritdoc />
        public override Task<SettingsChangeOutput> ExecuteAsync(SettingsRestoreInput input, ModDevelopmentContext context, CancellationToken token)
        {
            var profile = DisplaySettingsSupport.Profile(context);
            token.ThrowIfCancellationRequested();
            if (!Guid.TryParseExact(input.RestoreId, "D", out var id))
                throw new ArgumentException($"field 'restore_id' received \"{input.RestoreId}\", which is not a receipt: pass the restore_id string a settings.apply reply returned.");
            var receipt = receipts.Find(id)
                ?? throw new ArgumentException($"field 'restore_id' received \"{input.RestoreId}\", which is unknown, already used, or expired (only the newest 32 receipts of this process are kept).");

            var viewport = context.Tree.Root;
            var before = DevelopmentDisplayValues.Capture(viewport);
            var beforeProfile = DevelopmentDisplayValues.ReadProfile(profile);
            if (before.Select(receipt.Mask) != receipt.Effective
                || (receipt.Persisted && beforeProfile.Select(receipt.Mask) != receipt.AppliedProfile))
                throw new InvalidOperationException("the settings this receipt owns have changed since it was issued; restore the newer changes first.");

            var updateProfile = receipt.Persisted && receipt.PreviousProfile != receipt.AppliedProfile;
            DisplaySettingsSupport.Commit(viewport, profile, receipt.Mask, receipt.Previous, receipt.PreviousProfile, before, beforeProfile, updateProfile);
            var after = DevelopmentDisplayValues.Capture(viewport);
            receipts.Remove(receipt);
            if (before != after || updateProfile)
                context.MarkChanged();
            return Task.FromResult(DisplaySettingsSupport.Change(id, before, after, DevelopmentDisplayValues.ReadProfile(profile), receipt.Persisted));
        }
    }
}
