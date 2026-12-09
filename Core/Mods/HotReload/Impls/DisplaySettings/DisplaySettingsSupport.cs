namespace Cthangover.Core.Mods.HotReload.Impls.DisplaySettings
{
    using System;
    using Cthangover.Core.Settings;
    using Cthangover.Core.Utils;
    using Godot;

    /// <summary>The guard, atomic commit and reply projection shared by <c>settings.*</c>; no command logic.</summary>
    internal static class DisplaySettingsSupport
    {
        /// <summary>The settings profile; refuses without a running game window.</summary>
        internal static SettingsData Profile(ModDevelopmentContext context)
        {
            if (!GameEnvironment.IsRuntime || GameData.Instance?.Settings is not SettingsData profile || context.Tree?.Root == null)
                throw new InvalidOperationException("display settings require a running game window with a loaded settings profile.");
            return profile;
        }

        /// <summary>The live and profile values.</summary>
        internal static T Describe<T>(T reply, DevelopmentDisplayValues effective, DevelopmentDisplayValues profile) where T : SettingsReadOutput
        {
            reply.Effective = effective.ToOutput();
            reply.Profile = profile.ToOutput();
            return reply;
        }

        /// <summary>The reply of an apply or restore.</summary>
        internal static SettingsChangeOutput Change(Guid id, DevelopmentDisplayValues before, DevelopmentDisplayValues after,
            DevelopmentDisplayValues profile, bool persisted)
        {
            var reply = Describe(new SettingsChangeOutput(), after, profile);
            reply.Previous = before.ToOutput();
            reply.RestoreId = id.ToString("D");
            reply.Persisted = persisted;
            return reply;
        }

        /// <summary>
        /// Applies <paramref name="live"/> and optionally saves <paramref name="wantedProfile"/>; on any failure restores
        /// the previous live and profile values of the masked settings before rethrowing, so a patch is all or nothing.
        /// </summary>
        internal static void Commit(Viewport viewport, SettingsData profile, DevelopmentDisplayValues mask,
            DevelopmentDisplayValues live, DevelopmentDisplayValues wantedProfile, DevelopmentDisplayValues previous,
            DevelopmentDisplayValues previousProfile, bool writeProfile)
        {
            try
            {
                live.Apply(viewport);
                if (writeProfile)
                {
                    wantedProfile.UpdateProfile(profile, mask);
                    profile.Save();
                }
            }
            catch
            {
                if (writeProfile)
                    previousProfile.UpdateProfile(profile, mask);
                previous.Select(mask).Apply(viewport);
                throw;
            }
        }
    }
}
