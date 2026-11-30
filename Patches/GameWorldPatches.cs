using EFT;
using HarmonyLib;
using HardcoreLoot.Utils;
using SPT.Reflection.Patching;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace HardcoreLoot.Patches
{
    internal class GameWorldDisposePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));
        }

        [PatchPrefix]
        private static void Prefix()
        {
            CanModifyItemPatch.Clear();
            HardcoreLootConfig.UnlockRaidSettings();
        }
    }

    internal class GameWorldStartedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted));
        }

        [PatchPrefix]
        private static void Prefix()
        {
            HardcoreLootConfig.LockRaidSettings();
        }

        [PatchPostfix]
        private static void Postfix()
        {
            LootLockBadge.CacheSpritesOnRaidStart();
        }
    }
}
