using IdleGame.Army;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ArmyEquipmentRowUI : MonoBehaviour
    {
        const float RowHeight = 58f;
        const float SlotColumnWidth = 72f;
        const float UpgradeColumnWidth = 96f;

        [SerializeField] Text slotLabel;
        [SerializeField] Text itemLabel;
        [SerializeField] Text statsLabel;
        [SerializeField] Button upgradeButton;
        [SerializeField] Text upgradeButtonLabel;
        [SerializeField] Image upgradeButtonImage;

        ArmyClassType classType;
        ItemSlotType slot;
        bool wired;
        bool compact;

        public void Bind(
            Text slot,
            Text item,
            Text stats,
            Button upgradeBtn,
            Text upgradeLabel,
            Image upgradeImg)
        {
            slotLabel = slot;
            itemLabel = item;
            statsLabel = stats;
            upgradeButton = upgradeBtn;
            upgradeButtonLabel = upgradeLabel;
            upgradeButtonImage = upgradeImg;
            wired = true;
            RegisterUpgradeClick();
        }

        public void SetCompact(bool isCompact) => compact = isCompact;

        public void WireFromHierarchy()
        {
            var content = transform.Find("Content");
            if (content != null)
            {
                slotLabel ??= transform.Find("Slot")?.GetComponent<Text>();
                itemLabel ??= content.Find("Item")?.GetComponent<Text>();
                statsLabel ??= content.Find("Stats")?.GetComponent<Text>();
            }
            else
            {
                var top = transform.Find("Top");
                slotLabel ??= top?.Find("Slot")?.GetComponent<Text>() ?? transform.Find("Slot")?.GetComponent<Text>();
                itemLabel ??= top?.Find("Item")?.GetComponent<Text>();
                statsLabel ??= transform.Find("Stats")?.GetComponent<Text>();
            }

            upgradeButton ??= transform.Find("Upgrade")?.GetComponent<Button>();
            upgradeButtonLabel ??= transform.Find("Upgrade/Label")?.GetComponent<Text>();
            upgradeButtonImage ??= upgradeButton != null ? upgradeButton.GetComponent<Image>() : null;

            wired = slotLabel != null && itemLabel != null;
            RegisterUpgradeClick();
        }

        void RegisterUpgradeClick()
        {
            if (upgradeButton == null)
                return;

            upgradeButton.onClick.RemoveListener(OnUpgradeClicked);
            upgradeButton.onClick.AddListener(OnUpgradeClicked);
        }

        public void SetSlot(ArmyClassType type, ItemSlotType slotType)
        {
            classType = type;
            slot = slotType;
            EnsureRowStructure();
            WireFromHierarchy();
            NormalizeRowLayout();

            if (slotLabel != null)
                slotLabel.text = ItemSlotTypeExtensions.GetDisplayName(slot);

            gameObject.SetActive(true);
            Refresh();
        }

        public void EnsureRowStructure()
        {
            if (HasValidStructure())
                return;

            AutomationUIStyles.EnsureAssets();
            ClearRowChildren();
            RemoveAllLayoutGroups();

            var rowLayout = GetComponent<LayoutElement>() ?? gameObject.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = RowHeight;
            rowLayout.minHeight = RowHeight;
            rowLayout.flexibleWidth = 1f;

            var hlg = GetComponent<HorizontalLayoutGroup>();
            if (hlg == null)
                hlg = gameObject.AddComponent<HorizontalLayoutGroup>();

            if (hlg == null)
                return;

            hlg.padding = new RectOffset(8, 8, 6, 6);
            hlg.spacing = 6;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            slotLabel = AutomationUIStyles.CreateText(transform, "Slot", 15, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle, FontStyle.Bold);
            var slotLe = slotLabel.gameObject.AddComponent<LayoutElement>();
            slotLe.preferredWidth = SlotColumnWidth;
            slotLe.minWidth = SlotColumnWidth;

            var content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            content.transform.SetParent(transform, false);
            var contentLe = content.GetComponent<LayoutElement>();
            contentLe.flexibleWidth = 1f;
            contentLe.minWidth = 80f;
            var contentVlg = content.GetComponent<VerticalLayoutGroup>();
            contentVlg.spacing = 2;
            contentVlg.childAlignment = TextAnchor.MiddleLeft;
            contentVlg.childControlWidth = true;
            contentVlg.childControlHeight = true;
            contentVlg.childForceExpandWidth = true;
            contentVlg.childForceExpandHeight = false;

            itemLabel = AutomationUIStyles.CreateText(content.transform, "Item", 14, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            itemLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            statsLabel = AutomationUIStyles.CreateText(content.transform, "Stats", 12, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            statsLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            var btnGo = new GameObject("Upgrade", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnGo.transform.SetParent(transform, false);
            var btnLe = btnGo.GetComponent<LayoutElement>();
            btnLe.preferredWidth = UpgradeColumnWidth;
            btnLe.minWidth = UpgradeColumnWidth;
            btnLe.preferredHeight = 40f;

            upgradeButtonImage = btnGo.GetComponent<Image>();
            AutomationUIStyles.SetupImage(upgradeButtonImage, AutomationUIStyles.BuyReady);
            upgradeButton = AutomationUIStyles.SetupButton(btnGo, AutomationUIStyles.BuyReady, AutomationUIStyles.BuyReady * 1.08f);

            upgradeButtonLabel = AutomationUIStyles.CreateText(btnGo.transform, "Label", 13, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(upgradeButtonLabel.rectTransform);
            upgradeButtonLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
            upgradeButtonLabel.verticalOverflow = VerticalWrapMode.Truncate;

            wired = true;
            RegisterUpgradeClick();
        }

        public void NormalizeRowLayout()
        {
            EnsureRowStructure();

            var rowRect = transform as RectTransform;
            if (rowRect == null)
                return;

            var rowLayout = GetComponent<LayoutElement>() ?? gameObject.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = RowHeight;
            rowLayout.minHeight = RowHeight;
            rowLayout.flexibleWidth = 1f;

            rowRect.localScale = Vector3.one;
            rowRect.anchorMin = new Vector2(0f, 0.5f);
            rowRect.anchorMax = new Vector2(1f, 0.5f);
            rowRect.pivot = new Vector2(0.5f, 0.5f);
            rowRect.anchoredPosition = Vector2.zero;
            rowRect.sizeDelta = new Vector2(0f, RowHeight);
        }

        bool HasValidStructure()
        {
            return transform.Find("Content") != null
                   && transform.Find("Upgrade") != null
                   && transform.Find("Slot") != null
                   && GetComponent<HorizontalLayoutGroup>() != null
                   && GetComponent<VerticalLayoutGroup>() == null;
        }

        void ClearRowChildren()
        {
            for (var i = transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(transform.GetChild(i).gameObject);
        }

        void RemoveAllLayoutGroups()
        {
            var verticalGroups = GetComponents<VerticalLayoutGroup>();
            for (var i = 0; i < verticalGroups.Length; i++)
                Object.DestroyImmediate(verticalGroups[i]);

            var horizontalGroups = GetComponents<HorizontalLayoutGroup>();
            for (var i = 0; i < horizontalGroups.Length; i++)
                Object.DestroyImmediate(horizontalGroups[i]);
        }

        public void Refresh()
        {
            if (!wired)
                WireFromHierarchy();

            if (!wired)
                return;

            var equipment = ArmyEquipmentManager.Instance;
            if (equipment == null)
            {
                SetEmpty();
                return;
            }

            var item = equipment.GetEquipped(classType, slot);
            if (!item.IsValid)
            {
                SetEmpty();
                return;
            }

            if (itemLabel != null)
            {
                itemLabel.text = item.GetDisplayName();
                itemLabel.color = ItemRarityCatalog.GetColor(item.rarity);
            }

            if (statsLabel != null)
                statsLabel.text = ArmyStatsFormatter.FormatEquipmentSummary(item.GetStats());

            RefreshUpgradeButton(item);
        }

        void SetEmpty()
        {
            if (itemLabel != null)
            {
                itemLabel.text = "Boş";
                itemLabel.color = AutomationUIStyles.Subtitle;
            }

            if (statsLabel != null)
                statsLabel.text = "—";

            if (upgradeButton != null)
                upgradeButton.interactable = false;

            if (upgradeButtonLabel != null)
                upgradeButtonLabel.text = "—";

            if (upgradeButtonImage != null)
                upgradeButtonImage.color = AutomationUIStyles.BuyLocked;
        }

        void RefreshUpgradeButton(ArmyItemInstance item)
        {
            if (upgradeButton == null)
                return;

            var equipment = ArmyEquipmentManager.Instance;
            if (equipment == null || !item.IsValid)
            {
                SetEmpty();
                return;
            }

            var mult = ArmyUpgradeBatchSettings.Multiplier;
            var canAfford = equipment.CanAffordItemUpgrade(classType, slot, mult);
            if (upgradeButtonLabel != null)
            {
                var cost = NumberFormatUtility.Format(equipment.GetItemUpgradeCost(classType, slot, mult));
                if (mult > 1)
                {
                    var endLevel = item.upgradeLevel + mult;
                    upgradeButtonLabel.text = "↑" + item.upgradeLevel + "→" + endLevel + "\n" + cost;
                }
                else
                {
                    upgradeButtonLabel.text = "↑" + item.upgradeLevel + "\n" + cost;
                }
            }

            upgradeButton.interactable = canAfford;
            if (upgradeButtonImage != null)
                upgradeButtonImage.color = canAfford ? AutomationUIStyles.BuyReady : AutomationUIStyles.BuyLocked;
        }

        void OnUpgradeClicked()
        {
            var mult = ArmyUpgradeBatchSettings.Multiplier;
            ArmyEquipmentManager.Instance?.TryUpgradeEquippedItem(classType, slot, mult);
            Refresh();
        }
    }
}
