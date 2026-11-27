using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using StashInsureAll.Services;
using UnityEngine;
using UnityEngine.UI;

namespace StashInsureAll.UI
{
    public sealed class StashInsureAllButton : MonoBehaviour
    {
        private const string ButtonObjectName = "StashInsureAllButton";

        private SimpleStashPanel _stashPanel;
        private InventoryController _inventoryController;
        private Button _button;
        private bool _busy;

        public static void EnsureOn(SimpleStashPanel stashPanel, InventoryController inventoryController)
        {
            if (stashPanel == null || inventoryController == null)
            {
                return;
            }

            if (Plugin.Settings == null || !Plugin.Settings.Enabled.Value)
            {
                Transform existing = FindExisting(stashPanel);
                if (existing != null)
                {
                    existing.gameObject.SetActive(false);
                }

                return;
            }

            StashInsureAllButton controller = stashPanel.GetComponent<StashInsureAllButton>();
            if (controller == null)
            {
                controller = stashPanel.gameObject.AddComponent<StashInsureAllButton>();
            }

            controller.Bind(stashPanel, inventoryController);
        }

        private static Transform FindExisting(SimpleStashPanel stashPanel)
        {
            GridSortPanel sortPanel = stashPanel.GetComponentInChildren<GridSortPanel>(true);
            if (sortPanel != null && sortPanel.transform.parent != null)
            {
                return sortPanel.transform.parent.Find(ButtonObjectName);
            }

            return stashPanel.transform.Find(ButtonObjectName);
        }

        private void Bind(SimpleStashPanel stashPanel, InventoryController inventoryController)
        {
            _stashPanel = stashPanel;
            _inventoryController = inventoryController;
            EnsureButton();
            if (_button != null)
            {
                _button.gameObject.SetActive(true);
            }
        }

        private void EnsureButton()
        {
            if (_button != null)
            {
                return;
            }

            GridSortPanel sortPanel = _stashPanel.GetComponentInChildren<GridSortPanel>(true);
            if (sortPanel == null || sortPanel.transform.parent == null)
            {
                Plugin.Log.LogWarning("Could not find GridSortPanel to clone for Insure All button.");
                return;
            }

            Transform parent = sortPanel.transform.parent;
            Transform existing = parent.Find(ButtonObjectName);
            GameObject buttonObject = existing != null
                ? existing.gameObject
                : CreateFromSortTemplate(sortPanel, parent);

            _button = buttonObject.GetComponentInChildren<Button>(true);
            if (_button == null)
            {
                Plugin.Log.LogWarning("Cloned Insure All button has no Button component.");
                return;
            }

            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(OnClicked);
            ApplyIcon(buttonObject);
        }

        private static GameObject CreateFromSortTemplate(GridSortPanel sortPanel, Transform parent)
        {
            GameObject clone = Object.Instantiate(sortPanel.gameObject, parent, false);
            clone.name = ButtonObjectName;

            // Drop sort behaviour; we only want the matching visual shell.
            GridSortPanel clonedSort = clone.GetComponent<GridSortPanel>();
            if (clonedSort != null)
            {
                Object.Destroy(clonedSort);
            }

            // Hide any loader spinner the sort button uses.
            foreach (Transform child in clone.GetComponentsInChildren<Transform>(true))
            {
                string childName = child.name.ToLowerInvariant();
                if (childName.Contains("loader") || childName.Contains("progress"))
                {
                    child.gameObject.SetActive(false);
                }
            }

            // Place after the last toolbar control (priority / lock / pin / sort).
            clone.transform.SetAsLastSibling();

            LayoutElement layout = clone.GetComponent<LayoutElement>();
            if (layout == null)
            {
                layout = clone.AddComponent<LayoutElement>();
            }

            RectTransform templateRect = sortPanel.transform as RectTransform;
            RectTransform cloneRect = clone.transform as RectTransform;
            if (templateRect != null && cloneRect != null)
            {
                cloneRect.sizeDelta = templateRect.sizeDelta;
                layout.minWidth = templateRect.sizeDelta.x;
                layout.preferredWidth = templateRect.sizeDelta.x;
                layout.minHeight = templateRect.sizeDelta.y;
                layout.preferredHeight = templateRect.sizeDelta.y;
                layout.flexibleWidth = 0f;
            }

            return clone;
        }

        private static void ApplyIcon(GameObject buttonObject)
        {
            Sprite icon = IconLoader.InsureIcon;
            if (icon == null)
            {
                return;
            }

            Image[] images = buttonObject.GetComponentsInChildren<Image>(true);
            Image iconImage = null;

            // Prefer a child image that looks like the glyph (not the full-button background).
            foreach (Image image in images)
            {
                if (image.gameObject == buttonObject)
                {
                    continue;
                }

                string name = image.gameObject.name.ToLowerInvariant();
                if (name.Contains("icon") || name.Contains("image") || name.Contains("sprite") || name.Contains("label"))
                {
                    iconImage = image;
                    break;
                }
            }

            if (iconImage == null)
            {
                foreach (Image image in images)
                {
                    if (image.gameObject != buttonObject && image.sprite != null)
                    {
                        iconImage = image;
                        break;
                    }
                }
            }

            if (iconImage == null)
            {
                GameObject iconObject = new GameObject("InsureIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconObject.transform.SetParent(buttonObject.transform, false);
                RectTransform rect = iconObject.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(24f, 24f);
                rect.anchoredPosition = Vector2.zero;
                iconImage = iconObject.GetComponent<Image>();
            }

            iconImage.sprite = icon;
            iconImage.preserveAspect = true;
            // Match the cool cyan tint used by neighboring toolbar glyphs.
            iconImage.color = new Color(0.55f, 0.78f, 0.88f, 1f);
            iconImage.raycastTarget = false;

            RectTransform iconRect = iconImage.rectTransform;
            iconRect.sizeDelta = new Vector2(24f, 24f);
        }

        private void OnClicked()
        {
            if (_busy || Plugin.Settings == null || !Plugin.Settings.Enabled.Value)
            {
                return;
            }

            ItemUiContext uiContext = ItemUiContext.Instance;
            if (uiContext == null || _inventoryController == null)
            {
                return;
            }

            InsuranceCompany insurance = uiContext.Session?.InsuranceCompany;
            if (insurance == null)
            {
                Plugin.Log.LogWarning("Insurance company is not available.");
                return;
            }

            List<InsuredItem> items = InsuranceService.BuildInsurableList(_inventoryController, insurance);
            if (items.Count == 0)
            {
                NotificationManager.DisplayWarningNotification("Nothing to insure".Localized());
                return;
            }

            int rubles = InsuranceService.GetPlayerRubles(_inventoryController);
            TraderInsureInteractions interactions = new TraderInsureInteractions(uiContext, insurance, items, rubles);

            _busy = true;
            interactions.LoadAsync(() =>
            {
                _busy = false;
                Vector2 position = Input.mousePosition;
                if (_button != null)
                {
                    RectTransform rect = _button.transform as RectTransform;
                    if (rect != null)
                    {
                        Vector3[] corners = new Vector3[4];
                        rect.GetWorldCorners(corners);
                        position = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
                    }
                }

                uiContext.ContextMenu.Show(position, interactions);
            });
        }
    }
}
