using System;
using System.Reflection;
using EFT.UI.Insurance;
using HarmonyLib;
using SPT.Reflection.Patching;
using StashInsureAll.Services;

namespace StashInsureAll.Patches
{
    /// <summary>
    /// Blocks excluded gear (secure container / special slots) from entering the insure queue.
    /// Covers raid-prep Insure All without rebinding its UI listeners.
    /// </summary>
    public sealed class CanAddToInsuranceQueuePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InsuranceCompany), nameof(InsuranceCompany.CanAddToQueue));
        }

        [PatchPrefix]
        private static bool Prefix(InsuredItem item, ref bool __result)
        {
            try
            {
                if (Plugin.Settings == null || !Plugin.Settings.Enabled.Value)
                {
                    return true;
                }

                if (item?.Item != null && InsureExclusion.ShouldExcludeFromInsureAll(item.Item))
                {
                    __result = false;
                    return false;
                }
            }
            catch (Exception ex)
            {
                Plugin.Log?.LogError($"CanAddToInsuranceQueuePatch failed, falling back to vanilla: {ex}");
            }

            return true;
        }
    }
}
