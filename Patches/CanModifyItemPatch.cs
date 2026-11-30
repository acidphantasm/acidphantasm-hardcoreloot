using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using HardcoreLoot.Models;
using HardcoreLoot.Utils;
using SPT.Reflection.Patching;
using System.Collections.Generic;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace HardcoreLoot.Patches
{
    internal class CanModifyItemPatch : ModulePatch
    {
        private static readonly Dictionary<CorpseItemController, HashSet<string>> BotCorpses = new();
        private static readonly System.Random SlotRandom = new();

        internal static void Register(CorpseItemController owner)
        {
            if (!BotCorpses.ContainsKey(owner))
            {
                BotCorpses.Add(owner, RollUnlockedSlots(owner));
            }
        }

        internal static void Clear()
        {
            BotCorpses.Clear();
        }

        internal static bool IsRestrictedCorpse(CorpseItemController owner)
        {
            return IsRegisteredCorpse(owner) && AppliesTo(owner.Side);
        }

        internal static bool IsRegisteredCorpse(CorpseItemController owner)
        {
            return BotCorpses.ContainsKey(owner);
        }

        internal static SlotLockState GetItemLockState(Item item, CorpseItemController owner)
        {
            if (!Plugin.enable 
                || !Plugin.showSlotLockIcons 
                || !AppliesTo(owner.Side) 
                || !BotCorpses.TryGetValue(owner, out var unlockedSlots)
                || owner.RootItem is not InventoryEquipment equipment)
            {
                return SlotLockState.None;
            }

            var address = item?.CurrentAddress;
            if (address == null || address.GetOwner() != owner)
            {
                return SlotLockState.None;
            }

            if (Plugin.fullUnlootable || IsProtectedLoot(item, address, equipment, unlockedSlots))
            {
                return SlotLockState.Locked;
            }

            return (unlockedSlots != null || IsQuestTurnIn(item)) && IsProtectedLoot(item, address, equipment, null, false)
                ? SlotLockState.Unlocked
                : SlotLockState.None;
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
                || !BotCorpses.TryGetValue(owner, out var unlockedSlots)
                || !AppliesTo(owner.Side)
                || owner.RootItem is not InventoryEquipment equipment
                || !Plugin.fullUnlootable && !IsProtectedLoot(item, from, equipment, unlockedSlots))
            {
                return;
            }

            error = new ItemManipulator.CannotLootUnlootableError(new UnlootableComponent(item, item.Template));
            __result = false;
        }

        private static bool IsProtectedLoot(Item item, ItemAddress from, InventoryEquipment equipment, HashSet<string> unlockedSlots, bool allowQuestException = true)
        {
            var equippedSlot = GetEquipmentSlot(from, equipment);
            var isQuestTurnIn = allowQuestException && IsQuestTurnIn(item);
            if (isQuestTurnIn && item is not Backpack && item is not Vest)
            {
                return false;
            }

            if (!isQuestTurnIn && IsLockedSlot(equippedSlot, unlockedSlots))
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
                if (AreContentsProtected(parentSlot) || parent is Weapon && IsLockedSlot(parentSlot, unlockedSlots))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsQuestTurnIn(Item item)
        {
            return Plugin.allowQuestTurnIns && QuestTurnInItems.Contains(item.StringTemplateId);
        }

        private static bool IsLockedSlot(string slotId, HashSet<string> unlockedSlots)
        {
            return IsProtectedSlot(slotId) && (unlockedSlots == null || !unlockedSlots.Contains(slotId));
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
        
        private static HashSet<string> RollUnlockedSlots(CorpseItemController owner)
        {
            var chance = Plugin.slotUnlockChance;
            var maximum = Plugin.maxUnlockedSlots;
            
            if (!Plugin.enable 
                || chance <= 0 
                || maximum <= 0 
                || !AppliesTo(owner.Side)
                || owner.RootItem is not InventoryEquipment equipment)
            {
                return null;
            }

            var successfulSlots = new List<string>();
            foreach (var slot in equipment.Slots)
            {
                var item = slot.ContainedItem;
                if (item != null && IsProtectedSlot(slot.ID) && !IsQuestTurnIn(item) && SlotRandom.Next(100) < chance)
                {
                    successfulSlots.Add(slot.ID);
                }
            }

            if (successfulSlots.Count == 0)
            {
                return null;
            }

            var unlockedSlots = new HashSet<string>();
            for (var index = 0; index < maximum && index < successfulSlots.Count; index++)
            {
                var selected = successfulSlots.Count > maximum ? SlotRandom.Next(index, successfulSlots.Count) : index;
                var slotId = successfulSlots[selected];
                
                successfulSlots[selected] = successfulSlots[index];
                successfulSlots[index] = slotId;
                unlockedSlots.Add(slotId);
            }

            return unlockedSlots;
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
