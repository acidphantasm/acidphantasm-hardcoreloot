using System;

namespace HardcoreLoot.Models
{
    [Flags]
    internal enum LootLockReason
    {
        None = 0,
        FullCorpse = 1 << 0,
        EquipmentSlot = 1 << 1,
        WeaponSlot = 1 << 2,
        ContainerContents = 1 << 3,
        Magazine = 1 << 4,
        ContainsMagazine = 1 << 5,
        LooseAmmo = 1 << 6,
        ContainsLooseAmmo = 1 << 7,
        BoxedAmmo = 1 << 8,
        ContainsBoxedAmmo = 1 << 9,
        QuestException = 1 << 10,
        SlotRoll = 1 << 11
    }
}
