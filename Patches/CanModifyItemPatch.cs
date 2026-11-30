using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using HardcoreLoot.Utils;
using SPT.Reflection.Patching;
using System.Collections.Generic;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace HardcoreLoot.Patches
{
    internal class CanModifyItemPatch : ModulePatch
    {
        private static readonly HashSet<CorpseItemController> BotCorpses = [];

        internal static void Register(CorpseItemController owner)
        {
            BotCorpses.Add(owner);
        }

        internal static void Clear()
        {
            BotCorpses.Clear();
        }

        internal static bool IsRestrictedCorpse(CorpseItemController owner)
        {
            return BotCorpses.Contains(owner) && AppliesTo(owner.Side);
        }

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemManipulator), nameof(ItemManipulator.CanModifyItem));
        }

        [PatchPostfix]
        private static void Postfix(Item item, ItemAddress from, ItemController controller, ref Error error, ref bool __result)
        {
            if (!__result || !Plugin.enable || from == null)
            {
                return;
            }

            var gameWorld = Singleton<GameWorld>.Instance;
            var mainPlayer = gameWorld == null ? null : gameWorld.MainPlayer;
            if (mainPlayer == null || controller != mainPlayer.InventoryController)
            {
                return;
            }

            if (from.GetOwner() is not CorpseItemController owner
                || !IsRestrictedCorpse(owner)
                || owner.RootItem is not InventoryEquipment equipment
                || !Plugin.fullUnlootable && !IsProtectedLoot(item, from, equipment))
            {
                return;
            }

            error = new ItemManipulator.CannotLootUnlootableError(new UnlootableComponent(item, item.Template));
            __result = false;
        }

        private static bool IsProtectedLoot(Item item, ItemAddress from, InventoryEquipment equipment)
        {
            var equippedSlot = GetEquipmentSlot(from, equipment);
            var isQuestTurnIn = Plugin.allowQuestTurnIns && QuestTurnInItems.Contains(item.StringTemplateId);
            if (isQuestTurnIn && item is not Backpack && item is not Vest)
            {
                return false;
            }

            if (!isQuestTurnIn && IsProtectedSlot(equippedSlot))
            {
                return true;
            }

            if (Plugin.magazines && item is Magazine)
            {
                return true;
            }

            var checkAmmo = Plugin.looseAmmo || Plugin.boxedAmmo;
            if (checkAmmo && IsProtectedAmmo(item, from))
            {
                return true;
            }

            var protectContents = AreContentsProtected(equippedSlot);
            if (protectContents || Plugin.magazines || checkAmmo)
            {
                var fittedMagazine = Plugin.magazines && item is Weapon weapon ? weapon.GetCurrentMagazine() : null;

                foreach (var child in item.GetAllItems())
                {
                    if (child == item)
                    {
                        continue;
                    }

                    if (protectContents || Plugin.magazines && child is Magazine && child != fittedMagazine || checkAmmo && IsProtectedAmmo(child, child.CurrentAddress))
                    {
                        return true;
                    }
                }
            }

            foreach (var parent in from.GetAllParentItems())
            {
                if (Plugin.magazines && parent is Magazine)
                {
                    return true;
                }

                var parentSlot = GetEquipmentSlot(parent.CurrentAddress, equipment);
                if (AreContentsProtected(parentSlot) || parent is Weapon && IsProtectedSlot(parentSlot))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsProtectedAmmo(Item item, ItemAddress address)
        {
            if (item is AmmoBox)
            {
                return Plugin.boxedAmmo;
            }

            if (item is not Ammo || address == null)
            {
                return false;
            }

            foreach (var parent in address.GetAllParentItems())
            {
                if (parent is AmmoBox)
                {
                    return Plugin.boxedAmmo;
                }

                if (parent is Magazine || parent is Weapon)
                {
                    return false;
                }
            }

            return Plugin.looseAmmo;
        }

        private static string GetEquipmentSlot(ItemAddress address, InventoryEquipment equipment)
        {
            if (address == null)
            {
                return null;
            }

            return address.Container is Slot slot && slot.ParentItem == equipment ? slot.ID : null;
        }

        private static bool AreContentsProtected(string slotId)
        {
            return slotId switch
            {
                "TacticalVest" => Plugin.rigContents,
                "Pockets" => Plugin.pocketContents,
                "Backpack" => Plugin.backpackContents,
                _ => false
            };
        }

        private static bool AppliesTo(EPlayerSide side)
        {
            return side switch
            {
                EPlayerSide.Usec or EPlayerSide.Bear => Plugin.pmc,
                EPlayerSide.Savage => Plugin.scav,
                _ => false
            };
        }

        private static bool IsProtectedSlot(string slotId)
        {
            return slotId switch
            {
                "FirstPrimaryWeapon" => Plugin.slotPrimary,
                "SecondPrimaryWeapon" => Plugin.slotSecondPrimary,
                "Holster" => Plugin.slotHolster,
                "Scabbard" => Plugin.slotMelee,
                "Headwear" => Plugin.slotHelmet,
                "FaceCover" => Plugin.slotFacecover,
                "Earpiece" => Plugin.slotEarpiece,
                "Eyewear" => Plugin.slotEyewear,
                "ArmBand" => Plugin.slotArmband,
                "TacticalVest" => Plugin.slotRig,
                "ArmorVest" => Plugin.slotArmour,
                "Backpack" => Plugin.slotBackpack,
                "Dogtag" => Plugin.slotDogtag,
                _ => false
            };
        }
    }
}
