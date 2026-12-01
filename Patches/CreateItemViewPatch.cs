using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using HardcoreLoot.Utils;
using SPT.Reflection.Patching;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace HardcoreLoot.Patches
{
    internal class CreateItemViewPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(SlotView), nameof(SlotView.CreateItemView));
        }

        [PatchPostfix]
        private static void Postfix(Item item, ItemView ___ItemView)
        {
            if (___ItemView != null && item != null && !item.NotShownInSlot)
            {
                LootLockBadge.Show(___ItemView, item);
            }
        }
    }
}
