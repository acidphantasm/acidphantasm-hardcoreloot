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

        internal static SlotLockState GetItemLockState(Item item, CorpseItemController owner, out LootLockReason reason)
        {
            reason = LootLockReason.None;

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

            reason = Plugin.fullUnlootable ? LootLockReason.FullCorpse : GetLootBlockReason(item, address, equipment, unlockedSlots, true, true);
            if (reason != LootLockReason.None)
            {
                return SlotLockState.Locked;
            }

            var questTurnIn = IsQuestTurnIn(item);
            if (unlockedSlots == null && !questTurnIn || GetLootBlockReason(item, address, equipment, null, false) == LootLockReason.None)
            {
                return SlotLockState.None;
            }

            var mainPlayerController = Singleton<GameWorld>.Instance?.MainPlayer?.InventoryController;
            if (mainPlayerController == null || ItemManipulator.Remove(item, mainPlayerController, true).Failed)
            {
                return SlotLockState.None;
            }

            reason = questTurnIn && GetLootBlockReason(item, address, equipment, unlockedSlots, false) != LootLockReason.None
                ? LootLockReason.QuestException
                : LootLockReason.SlotRoll;
            
            return SlotLockState.Unlocked;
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
                || !Plugin.fullUnlootable && GetLootBlockReason(item, from, equipment, unlockedSlots) == LootLockReason.None)
            {
                return;
            }

            error = new ItemManipulator.CannotLootUnlootableError(new UnlootableComponent(item, item.Template));
            __result = false;
        }

        private static LootLockReason GetLootBlockReason(Item item, ItemAddress from, InventoryEquipment equipment, HashSet<string> unlockedSlots,
            bool allowQuestException = true, bool collectAllReasons = false)
        {
            var equippedSlot = GetEquipmentSlot(from, equipment);
            var isQuestTurnIn = allowQuestException && IsQuestTurnIn(item);
            if (isQuestTurnIn && item is not Backpack && item is not Vest)
            {
                return LootLockReason.None;
            }

            var reasons = LootLockReason.None;
            bool StopAfter(LootLockReason reason)
            {
                reasons |= reason;
                return !collectAllReasons;
            }

            if (!isQuestTurnIn && IsLockedSlot(equippedSlot, unlockedSlots) && StopAfter(LootLockReason.EquipmentSlot))
            {
                return reasons;
            }

            if (Plugin.magazines && item is Magazine && StopAfter(LootLockReason.Magazine))
            {
                return reasons;
            }

            var checkAmmo = Plugin.looseAmmo || Plugin.boxedAmmo;
            if (checkAmmo)
            {
                var ammoReason = GetAmmoBlockReason(item, from);
                if (ammoReason != LootLockReason.None && StopAfter(ammoReason))
                {
                    return reasons;
                }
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

                    if (protectContents && StopAfter(LootLockReason.ContainerContents))
                    {
                        return reasons;
                    }

                    if (Plugin.magazines && child is Magazine && child != fittedMagazine && StopAfter(LootLockReason.ContainsMagazine))
                    {
                        return reasons;
                    }

                    if (checkAmmo)
                    {
                        var ammoReason = GetAmmoBlockReason(child, child.CurrentAddress) switch
                        {
                            LootLockReason.LooseAmmo => LootLockReason.ContainsLooseAmmo,
                            LootLockReason.BoxedAmmo => LootLockReason.ContainsBoxedAmmo,
                            _ => LootLockReason.None
                        };
                        if (ammoReason != LootLockReason.None && StopAfter(ammoReason))
                        {
                            return reasons;
                        }
                    }
                }
            }

            foreach (var parent in from.GetAllParentItems())
            {
                if (Plugin.magazines && parent is Magazine && StopAfter(LootLockReason.Magazine))
                {
                    return reasons;
                }

                var parentSlot = GetEquipmentSlot(parent.CurrentAddress, equipment);
                if (AreContentsProtected(parentSlot) && StopAfter(LootLockReason.ContainerContents))
                {
                    return reasons;
                }

                if (parent is Weapon && IsLockedSlot(parentSlot, unlockedSlots) && StopAfter(LootLockReason.WeaponSlot))
                {
                    return reasons;
                }
            }

            return reasons;
        }

        private static bool IsQuestTurnIn(Item item)
        {
            return Plugin.allowQuestTurnIns && QuestTurnInItems.Contains(item.StringTemplateId);
        }

        private static bool IsLockedSlot(string slotId, HashSet<string> unlockedSlots)
        {
            return IsProtectedSlot(slotId) && (unlockedSlots == null || !unlockedSlots.Contains(slotId));
        }

        private static LootLockReason GetAmmoBlockReason(Item item, ItemAddress address)
        {
            if (item is AmmoBox)
            {
                return Plugin.boxedAmmo ? LootLockReason.BoxedAmmo : LootLockReason.None;
            }

            if (item is not Ammo || address == null)
            {
                return LootLockReason.None;
            }

            foreach (var parent in address.GetAllParentItems())
            {
                if (parent is AmmoBox)
                {
                    return Plugin.boxedAmmo ? LootLockReason.BoxedAmmo : LootLockReason.None;
                }

                if (parent is Magazine || parent is Weapon)
                {
                    return LootLockReason.None;
                }
            }

            return Plugin.looseAmmo ? LootLockReason.LooseAmmo : LootLockReason.None;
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
