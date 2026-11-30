using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace HardcoreLoot.Patches
{
    internal class GetAvailableActionsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InteractionContextHelper), nameof(InteractionContextHelper.GetAvailableActions), [typeof(GamePlayerOwner), typeof(LootItem)]);
        }

        [PatchPrefix]
        private static bool Prefix(GamePlayerOwner owner, LootItem lootItem, ref AvailableInteractionState __result)
        {
            if (!Plugin.enable 
                || !Plugin.fullUnlootable 
                || owner == null 
                || owner.Player == null 
                || !owner.Player.IsYourPlayer
                || lootItem is not Corpse corpse 
                || corpse.ItemOwner is not CorpseItemController corpseOwner
                || !CanModifyItemPatch.IsRestrictedCorpse(corpseOwner))
            {
                return true;
            }

            __result = null;
            return false;
        }
    }
}
