using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using HarmonyLib;
using HardcoreLoot.Utils;
using SPT.Reflection.Patching;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace HardcoreLoot.Patches
{
    internal class PlayerOnDeadPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player), nameof(Player.OnDead));
        }

        [PatchPostfix]
        private static void Postfix(Player __instance, Corpse ___Corpse)
        {
            if (__instance.IsYourPlayer
                || __instance.IsGroupedWithMainPlayer()
                || ___Corpse == null)
            {
                return;
            }

            var equipment = __instance.Equipment;
            if (equipment?.Owner is not CorpseItemController owner)
            {
                return;
            }

            CanModifyItemPatch.Register(owner);
        }
    }
}
