using EFT.UI.DragAndDrop;
using HarmonyLib;
using HardcoreLoot.Utils;
using SPT.Reflection.Patching;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace HardcoreLoot.Patches
{
    internal class GridItemViewShowTooltipPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GridItemView), nameof(GridItemView.ShowTooltip));
        }

        [PatchPrefix]
        private static bool Prefix(GridItemView __instance)
        {
            return !LootLockBadge.IsPointerOverBadge(__instance);
        }
    }
}
