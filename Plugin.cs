using HardcoreLoot.Patches;
using BepInEx;

namespace HardcoreLoot
{
    using BepInEx.Logging;

    [BepInPlugin("com.acidphantasm.hardcoreloot", "acidphantasm-HardcoreLoot", "2.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource logSource;
        
        public static bool enable;
        public static bool fullUnlootable;
        public static bool allowQuestTurnIns;
        public static bool showSlotLockIcons;
        
        public static bool pmc;
        public static bool scav;
        
        public static bool slotPrimary;
        public static bool slotSecondPrimary;
        public static bool slotHolster;
        public static bool slotMelee;
        public static bool slotHelmet;
        public static bool slotFacecover;
        public static bool slotEarpiece;
        public static bool slotEyewear;
        public static bool slotArmband;
        public static bool slotRig;
        public static bool slotArmour;
        public static bool slotBackpack;
        
        public static bool magazines;
        public static bool looseAmmo;
        public static bool boxedAmmo;
        public static bool rigContents;
        public static bool pocketContents;
        public static bool slotDogtag;
        public static bool backpackContents;
        
        public static int slotUnlockChance;
        public static int maxUnlockedSlots;

        private void Awake()
        {
            logSource = Logger;
            HardcoreLootConfig.InitConfig(Config);

            new CanModifyItemPatch().Enable();
            new PlayerOnDeadPatch().Enable();
            new GetAvailableActionsPatch().Enable();
            new CreateItemViewPatch().Enable();
            new GridItemViewUpdateInfoPatch().Enable();
            new GridItemViewShowTooltipPatch().Enable();
            new GameWorldStartedPatch().Enable();
            new GameWorldDisposePatch().Enable();
        }
    }
}
