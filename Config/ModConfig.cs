using BepInEx.Configuration;

namespace StashInsureAll.Config
{
    public sealed class ModConfig
    {
        public ConfigEntry<bool> Enabled { get; }
        public ConfigEntry<bool> ExcludeSecureContainer { get; }
        public ConfigEntry<bool> ExcludeSpecialSlots { get; }

        public ModConfig(ConfigFile config)
        {
            Enabled = config.Bind(
                "General",
                "Enabled",
                true,
                "Enable stash Insure All button and insurance exclusions.");

            ExcludeSecureContainer = config.Bind(
                "Insurance",
                "ExcludeSecureContainer",
                true,
                "Skip the secure container and everything inside it for Insure All.");

            ExcludeSpecialSlots = config.Bind(
                "Insurance",
                "ExcludeSpecialSlots",
                true,
                "Skip items in special slots (and nested contents) for Insure All.");
        }
    }
}
