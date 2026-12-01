using EFT.UI;
using EFT.UI.DragAndDrop;
using HardcoreLoot.Models;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HardcoreLoot.Utils
{
    internal class LootLockBadgeHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private static readonly (LootLockReason Reason, string Message)[] Messages =
        [
            (LootLockReason.FullCorpse, "This corpse is fully unlootable."),
            (LootLockReason.EquipmentSlot, "This equipment slot is protected."),
            (LootLockReason.WeaponSlot, "This part belongs to a weapon in a protected slot."),
            (LootLockReason.ContainerContents, "The contents of this container are protected."),
            (LootLockReason.Magazine, "The Magazines and Loaded Ammo setting protects this loot."),
            (LootLockReason.ContainsMagazine, "This item contains a protected magazine."),
            (LootLockReason.LooseAmmo, "The Loose Ammo setting protects these rounds."),
            (LootLockReason.ContainsLooseAmmo, "This item contains protected loose ammo."),
            (LootLockReason.BoxedAmmo, "The Boxed Ammo setting protects this loot."),
            (LootLockReason.ContainsBoxedAmmo, "This item contains protected boxed ammo."),
            (LootLockReason.QuestException, "This item is lootable because Allow Quest Items is enabled."),
            (LootLockReason.SlotRoll, "This slot unlocked on this corpse's chance roll.")
        ];

        private static LootLockBadgeHover _tooltipOwner;

        private ItemView _itemView;
        private Image _image;
        private SimpleTooltip _tooltip;
        private LootLockReason _reason;
        private bool _hovered;

        internal void Init(ItemView itemView, Image image)
        {
            _itemView = itemView;
            _image = image;
        }

        internal void SetReason(LootLockReason reason)
        {
            if (_reason == reason)
            {
                return;
            }

            _reason = reason;
            if (_hovered)
            {
                ShowTooltip();
            }
        }

        internal bool ContainsPointer()
        {
            if (!_image.isActiveAndEnabled || !_image.raycastTarget)
            {
                return false;
            }

            var canvas = _image.canvas;
            var camera = canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            return RectTransformUtility.RectangleContainsScreenPoint(_image.rectTransform, Input.mousePosition, camera);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            ShowTooltip();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            CloseTooltip();

            var target = eventData.pointerCurrentRaycast.gameObject;
            if (target != null && _itemView is GridItemView gridItemView && gridItemView.IsSearched
                && target.transform.IsChildOf(gridItemView.transform))
            {
                gridItemView.ShowTooltip();
            }
        }

        private void OnDisable()
        {
            _hovered = false;
            CloseTooltip();
        }

        private void ShowTooltip()
        {
            if (_reason == LootLockReason.None)
            {
                CloseTooltip();
                return;
            }

            var context = ItemUiContext.Instance;
            if (context == null || context.Tooltip == null)
            {
                return;
            }

            if (_itemView is GridItemView gridItemView)
            {
                gridItemView.HideTooltip();
            }

            _tooltip = context.Tooltip;
            _tooltip.Close();
            _tooltipOwner = this;
            _tooltip.Show(GetMessage(_reason), null, 0f, null);
        }

        private void CloseTooltip()
        {
            if (_tooltipOwner == this)
            {
                _tooltipOwner = null;
                if (_tooltip != null)
                {
                    _tooltip.Close();
                }
            }

            _tooltip = null;
        }

        private static string GetMessage(LootLockReason reasons)
        {
            var text = new StringBuilder();
            foreach (var (reason, message) in Messages)
            {
                if ((reasons & reason) == LootLockReason.None)
                {
                    continue;
                }

                if (text.Length > 0)
                {
                    text.Append('\n');
                }

                text.Append(message);
            }

            return text.ToString();
        }
    }
}
