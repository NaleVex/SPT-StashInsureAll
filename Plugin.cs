using BepInEx;
using BepInEx.Logging;
using StashInsureAll.Config;
using StashInsureAll.Patches;

namespace StashInsureAll
{
    [BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
    [BepInDependency("com.SPT.core", BepInDependency.DependencyFlags.HardDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public static Plugin Instance { get; private set; }
        public static ManualLogSource Log { get; private set; }
        public static ModConfig Settings { get; private set; }

        private void Awake()
        {
            Instance = this;
            Log = Logger;
            Settings = new ModConfig(Config);

            new SimpleStashPanelShowPatch().Enable();
            new CanAddToInsuranceQueuePatch().Enable();

            Log.LogInfo($"{PluginInfo.Name} v{PluginInfo.Version} loaded.");
        }
    }

    public static class PluginInfo
    {
        public const string Guid = "com.funapple.stashinsureall";
        public const string Name = "FunApple-StashInsureAll";
        public const string Version = "1.0.3";
    }
}
