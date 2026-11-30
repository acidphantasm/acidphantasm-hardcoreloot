using BepInEx.Configuration;
using System.Collections.Generic;
using System;

namespace HardcoreLoot
{
    internal static class HardcoreLootConfig
    {
        internal static event Action SettingsApplied;
        
        private static int _loadOrder = 100;
        private static readonly Dictionary<ConfigEntryBase, object> RaidSettings = new();
        private static ConfigFile _config;
        
        private const string ConfigGeneral = "1. General";
        private static ConfigEntry<bool> _enable;
        private static ConfigEntry<bool> _fullUnlootable;
        private static ConfigEntry<bool> _allowQuestTurnIns;
        private static ConfigEntry<bool> _lockSettingsDuringRaid;
        
        private const string SideConfig = "2. Corpse Owner";
        private static ConfigEntry<bool> _pmc;
        private static ConfigEntry<bool> _scav;
        
        private const string SlotConfig = "3. Unlootable Slots";
        private static ConfigEntry<bool> _slotPrimary;
        private static ConfigEntry<bool> _slotSecondPrimary;
        private static ConfigEntry<bool> _slotHolster;
        private static ConfigEntry<bool> _slotMelee;
        private static ConfigEntry<bool> _slotFacecover;
        private static ConfigEntry<bool> _slotEarpiece;
        private static ConfigEntry<bool> _slotEyewear;
        private static ConfigEntry<bool> _slotArmband;
        private static ConfigEntry<bool> _slotHelmet;
        private static ConfigEntry<bool> _slotArmour;
        private static ConfigEntry<bool> _slotRig;
        private static ConfigEntry<bool> _slotBackpack;
        private static ConfigEntry<bool> _slotDogtag;

        private const string LootConfig = "4. Unlootable Items and Contents";
        private static ConfigEntry<bool> _magazines;
        private static ConfigEntry<bool> _looseAmmo;
        private static ConfigEntry<bool> _boxedAmmo;
        private static ConfigEntry<bool> _rigContents;
        private static ConfigEntry<bool> _pocketContents;
        private static ConfigEntry<bool> _backpackContents;

        private const string ChanceConfig = "5. Luck Based Options";
        private static ConfigEntry<int> _slotUnlockChance;
        private static ConfigEntry<int> _maxUnlockedSlots;
        private static ConfigEntry<bool> _showSlotLockIcons;
        
        public static void InitConfig(ConfigFile config)
        {
            _config = config;

            // General Settings
            _enable = config.Bind(ConfigGeneral, "Enable Mod", true, new ConfigDescription("Enable or disable this mod.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _fullUnlootable = config.Bind(ConfigGeneral, "Enable Full Unlootable", false, new ConfigDescription("Enable or disable fully unlootable AI Corpses.\n\nCorpses lose the interact prompt if enabled.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _allowQuestTurnIns = config.Bind(ConfigGeneral, "Allow Quest Items", true, new ConfigDescription("Allow selected quest turn-in items on protected corpses. Full corpse protection and container contents rules still apply.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _showSlotLockIcons = config.Bind(ConfigGeneral, "Show Slot Lock Icons", true, new ConfigDescription("Show a closed lock on protected bot loot and an open lock when a chance roll or quest exception makes it lootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _lockSettingsDuringRaid = config.Bind(ConfigGeneral, "Lock Settings During Raid", true, new ConfigDescription("Whether or not to lock configuration changes during raid. \n\nIf this is enabled you cannot eat your dirty little cheese by changing settings while in raid just because you saw something shiny.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            
            // Sides
            _pmc = config.Bind(SideConfig, "All Pmc", true, new ConfigDescription("Unlootable config applies to all Pmc Corpses.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _scav = config.Bind(SideConfig, "All Non-Pmc", false, new ConfigDescription("Unlootable config applies to all Non-Pmc Corpses.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));

            // Slot Settings
            _slotPrimary = config.Bind(SlotConfig, "Primary Weapon", true, new ConfigDescription("Enable to mark slot and contents unlootable", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotSecondPrimary = config.Bind(SlotConfig, "Secondary Weapon", true, new ConfigDescription("Enable to mark slot and contents unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotHolster = config.Bind(SlotConfig, "Holster", true, new ConfigDescription("Enable to mark slot and contents unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotMelee = config.Bind(SlotConfig, "Melee", true, new ConfigDescription("Enable to mark slot unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotFacecover = config.Bind(SlotConfig, "Facecover", true, new ConfigDescription("Enable to mark slot unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotEarpiece = config.Bind(SlotConfig, "Earpiece", true, new ConfigDescription("Enable to mark slot unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotEyewear = config.Bind(SlotConfig, "Eyewear", true, new ConfigDescription("Enable to mark slot unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotArmband = config.Bind(SlotConfig, "Armband", true, new ConfigDescription("Enable to mark slot unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotHelmet = config.Bind(SlotConfig, "Helmet", true, new ConfigDescription("Enable to mark slot and contents unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotArmour = config.Bind(SlotConfig, "Armour", true, new ConfigDescription("Enable to mark slot and contents unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotRig = config.Bind(SlotConfig, "Rig", true, new ConfigDescription("Enable to mark slot unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotBackpack = config.Bind(SlotConfig, "Backpack", true, new ConfigDescription("Enable to mark slot unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _slotDogtag = config.Bind(SlotConfig, "Dogtag", false, new ConfigDescription("Enable to mark slot unlootable.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));

            // Contents
            _magazines = config.Bind(LootConfig, "Magazines and Loaded Ammo", true, new ConfigDescription("Prevent looting magazines or unloading ammo on eligible corpses. Also blocks taking gear that contains a magazine. \n\n If weapon slots are allowed, the weapon can still be taken even if this is enabled. You cannot unload the magazine from the weapon until after you've taken it.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _looseAmmo = config.Bind(LootConfig, "Loose Ammo", true, new ConfigDescription("Prevent looting loose rounds and stacks of ammo on eligible corpses. Also blocks taking gear that contains loose ammo.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _boxedAmmo = config.Bind(LootConfig, "Boxed Ammo", false, new ConfigDescription("Prevent taking or unpacking ammo boxes on eligible corpses. Also blocks taking gear that contains an ammo box.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _rigContents = config.Bind(LootConfig, "Rig Contents", false, new ConfigDescription("Prevent looting items from equipped rigs on eligible corpses. The rig can only be taken while empty and its slot allows looting.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _pocketContents = config.Bind(LootConfig, "Pocket Contents", false, new ConfigDescription("Prevent looting items from pockets on eligible corpses.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _backpackContents = config.Bind(LootConfig, "Backpack Contents", false, new ConfigDescription("Prevent looting items from equipped backpacks on eligible corpses. The backpack can only be taken while empty and its slot allows looting.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            
            // Luck
            _slotUnlockChance = config.Bind(ChanceConfig, "Slot Unlock Chance", 0, new ConfigDescription("Percent chance for each occupied, protected equipment slot to unlock when a bot dies.", new AcceptableValueRange<int>(0, 100), new ConfigurationManagerAttributes { Order = _loadOrder-- }));
            _maxUnlockedSlots = config.Bind(ChanceConfig, "Max Unlocked Slots per Corpse", 3, new ConfigDescription("Maximum number of protected equipment slots that can unlock on each corpse.", new AcceptableValueRange<int>(0, 10), new ConfigurationManagerAttributes { Order = _loadOrder-- }));

            ApplySettings();
            config.SettingChanged += Hardcore_SettingChanged;
        }

        internal static void LockRaidSettings()
        {
            if (!_lockSettingsDuringRaid.Value || RaidSettings.Count != 0)
            {
                return;
            }

            foreach (var setting in _config)
            {
                RaidSettings.Add(setting.Value, setting.Value.BoxedValue);
                SetReadOnly(setting.Value, true);
            }
        }

        internal static void UnlockRaidSettings()
        {
            foreach (var setting in RaidSettings.Keys)
            {
                SetReadOnly(setting, null);
            }

            RaidSettings.Clear();
        }

        private static void SetReadOnly(ConfigEntryBase setting, bool? readOnly)
        {
            foreach (var tag in setting.Description.Tags)
            {
                if (tag is ConfigurationManagerAttributes attributes)
                {
                    attributes.ReadOnly = readOnly;
                }
            }
        }

        private static void Hardcore_SettingChanged(object sender, SettingChangedEventArgs e)
        {
            var setting = e.ChangedSetting;
            if (RaidSettings.TryGetValue(setting, out var raidValue))
            {
                if (!Equals(setting.BoxedValue, raidValue))
                {
                    setting.BoxedValue = raidValue;
                }

                return;
            }

            ApplySettings();
            SettingsApplied?.Invoke();
        }

        private static void ApplySettings()
        {
            Plugin.enable = _enable.Value;
            Plugin.fullUnlootable = _fullUnlootable.Value;
            Plugin.allowQuestTurnIns = _allowQuestTurnIns.Value;
            Plugin.showSlotLockIcons = _showSlotLockIcons.Value;
            
            Plugin.pmc = _pmc.Value;
            Plugin.scav = _scav.Value;
            
            Plugin.slotPrimary = _slotPrimary.Value;
            Plugin.slotSecondPrimary = _slotSecondPrimary.Value;
            Plugin.slotHolster = _slotHolster.Value;
            Plugin.slotMelee = _slotMelee.Value;
            Plugin.slotFacecover = _slotFacecover.Value;
            Plugin.slotEarpiece = _slotEarpiece.Value;
            Plugin.slotEyewear = _slotEyewear.Value;
            Plugin.slotArmband = _slotArmband.Value;
            Plugin.slotHelmet = _slotHelmet.Value;
            Plugin.slotArmour = _slotArmour.Value;
            Plugin.slotRig = _slotRig.Value;
            Plugin.slotBackpack = _slotBackpack.Value;
            Plugin.slotDogtag = _slotDogtag.Value;
            
            Plugin.magazines = _magazines.Value;
            Plugin.looseAmmo = _looseAmmo.Value;
            Plugin.boxedAmmo = _boxedAmmo.Value;
            Plugin.rigContents = _rigContents.Value;
            Plugin.pocketContents = _pocketContents.Value;
            Plugin.backpackContents = _backpackContents.Value;
            
            Plugin.slotUnlockChance = _slotUnlockChance.Value;
            Plugin.maxUnlockedSlots = _maxUnlockedSlots.Value;
        }
    }
}
