using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using StashInsureAll.UI;

namespace StashInsureAll.Patches
{
    public sealed class SimpleStashPanelShowPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(SimpleStashPanel), nameof(SimpleStashPanel.Show));
        }

        [PatchPostfix]
        private static void Postfix(SimpleStashPanel __instance, InventoryController inventoryController)
        {
            StashInsureAllButton.EnsureOn(__instance, inventoryController);
        }
    }
}
