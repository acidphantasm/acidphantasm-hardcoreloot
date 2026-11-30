using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using HardcoreLoot.Utils;
using SPT.Reflection.Patching;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace HardcoreLoot.Patches
{
    internal class GridItemViewUpdateInfoPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GridItemView), nameof(GridItemView.UpdateInfo));
        }

        [PatchPostfix]
        private static void Postfix(GridItemView __instance)
        {
            var item = __instance.Item;
            if (__instance.IsSearched && item?.CurrentAddress is GridItemAddress)
            {
                LootLockBadge.Show(__instance, item, __instance.RectTransform);
            }
        }
    }
}
