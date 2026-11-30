using HardcoreLoot.Patches;
using BepInEx;

namespace HardcoreLoot
{
    [BepInPlugin("com.acidphantasm.hardcoreloot", "acidphantasm-HardcoreLoot", "2.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static bool enable;
        public static bool fullUnlootable;
        public static bool allowQuestTurnIns;
        public static int slotUnlockChance;
        public static int maxUnlockedSlots;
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
        public static bool pmc;
        public static bool scav;
        public static bool magazines;
        public static bool looseAmmo;
        public static bool boxedAmmo;
        public static bool rigContents;
        public static bool pocketContents;
        public static bool slotDogtag;
        public static bool backpackContents;

        private void Awake()
        {
            HardcoreLootConfig.InitConfig(Config);

            new CanModifyItemPatch().Enable();
            new PlayerOnDeadPatch().Enable();
            new GetAvailableActionsPatch().Enable();
            new GameWorldStartedPatch().Enable();
            new GameWorldDisposePatch().Enable();
        }
    }
}
