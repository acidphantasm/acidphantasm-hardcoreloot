using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using HardcoreLoot.Models;
using HardcoreLoot.Patches;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HardcoreLoot.Utils
{
    internal static class LootLockBadge
    {
        private const string ClosedLockName = "icon_lock";
        private const string OpenLockName = "icon_status_unlocked";
        private static readonly Dictionary<ItemView, LootLockBadgeHover> Badges = new();
        private static readonly AccessTools.FieldRef<ItemView, CompositeDisposable> ItemViewLifetime = AccessTools.FieldRefAccess<ItemView, CompositeDisposable>("CompositeDisposable");

        private static Sprite _closedLock;
        private static Sprite _openLock;
        private static bool _warnedAboutMissingSprites;

        internal static void CacheSpritesOnRaidStart()
        {
            if (_closedLock == null)
            {
                _closedLock = Resources.Load<Sprite>(ClosedLockName);
            }

            if (_openLock == null)
            {
                _openLock = Resources.Load<Sprite>(OpenLockName);
            }

            CacheLoadedSprites();

            if (!_warnedAboutMissingSprites && (_closedLock == null || _openLock == null))
            {
                _warnedAboutMissingSprites = true;
                var missing = _closedLock == null && _openLock == null
                    ? $"{ClosedLockName}, {OpenLockName}"
                    : _closedLock == null 
                        ? ClosedLockName 
                        : OpenLockName;
                Plugin.logSource.LogWarning($"Slot lock sprites were unavailable at raid start ({missing}). Affected badges will stay hidden until the sprites are cached.");
            }
        }

        internal static bool IsPointerOverBadge(ItemView itemView)
        {
            return Badges.TryGetValue(itemView, out var badge) && badge.ContainsPointer();
        }

        internal static void Show(ItemView itemView, Item item)
        {
            if (Badges.TryGetValue(itemView, out var existingBadge))
            {
                if (!existingBadge.gameObject.activeSelf)
                {
                    existingBadge.gameObject.SetActive(true);
                }
                return;
            }

            if (item.CurrentAddress?.GetOwner() is not CorpseItemController owner || !CanModifyItemPatch.IsRegisteredCorpse(owner))
            {
                return;
            }

            var badge = new GameObject("Hardcore Loot Lock Badge", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)badge.transform;
            var topLeft = new Vector2(0f, 1f);
            rect.SetParent(itemView.RectTransform, false);
            rect.anchorMin = topLeft;
            rect.anchorMax = topLeft;
            rect.pivot = topLeft;
            rect.anchoredPosition = new Vector2(2f, -2f);
            rect.sizeDelta = new Vector2(24f, 24f);

            var image = badge.GetComponent<Image>();
            var hover = badge.AddComponent<LootLockBadgeHover>();
            hover.Init(itemView, image);
            image.raycastTarget = false;
            image.preserveAspect = true;

            void Refresh()
            {
                var state = CanModifyItemPatch.GetItemLockState(item, owner, out var reason);
                if (state == SlotLockState.None)
                {
                    image.enabled = false;
                    image.raycastTarget = false;
                    hover.SetReason(LootLockReason.None);
                    return;
                }

                var locked = state == SlotLockState.Locked;
                image.sprite = locked ? _closedLock : _openLock;
                image.color = locked ? new Color32(130, 40, 40, 255) : new Color32(120, 190, 140, 255);
                image.enabled = image.sprite != null;
                image.raycastTarget = image.enabled;
                hover.SetReason(image.enabled ? reason : LootLockReason.None);
            }

            Badges.Add(itemView, hover);
            
            HardcoreLootConfig.SettingsApplied += Refresh;
            
            ItemViewLifetime(itemView).AddDisposable(() =>
            {
                HardcoreLootConfig.SettingsApplied -= Refresh;
                Badges.Remove(itemView);
                badge.SetActive(false);
                Object.Destroy(badge);
            });
            
            Refresh();
        }

        private static void CacheLoadedSprites()
        {
            if (_closedLock != null && _openLock != null)
            {
                return;
            }

            foreach (var sprite in Resources.FindObjectsOfTypeAll<Sprite>())
            {
                if (_closedLock == null && sprite.name == ClosedLockName)
                {
                    _closedLock = sprite;
                }
                else if (_openLock == null && sprite.name == OpenLockName)
                {
                    _openLock = sprite;
                }

                if (_closedLock != null && _openLock != null)
                {
                    break;
                }
            }
        }
    }
}
