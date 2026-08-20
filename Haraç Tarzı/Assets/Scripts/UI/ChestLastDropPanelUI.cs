using System.Text;
using IdleGame.Army;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    /// <summary>
    /// Son açılan sandık eşyasını gösterir. Panel düzeni Inspector'dan ayarlanır; kod yalnızca veriyi yazar.
    /// </summary>
    public class ChestLastDropPanelUI : MonoBehaviour
    {
        [SerializeField] GameObject contentRoot;
        [SerializeField] Text titleLabel;
        [SerializeField] Image rarityIcon;
        [SerializeField] Image itemPreviewImage;
        [SerializeField] Text itemNameLabel;
        [SerializeField] Text statsLabel;
        [SerializeField] Text metaLabel;
        [SerializeField] Text statusLabel;
        [SerializeField] Text summaryLabel;
        [SerializeField] Text emptyStateLabel;
        [SerializeField] string defaultTitle = "SON AÇILAN";

        void Awake()
        {
            WireFromHierarchy();
            if (titleLabel != null && string.IsNullOrEmpty(titleLabel.text))
                titleLabel.text = defaultTitle;

            ShowEmpty();
        }

        void WireFromHierarchy()
        {
            contentRoot ??= transform.Find("Content")?.gameObject;
            titleLabel ??= transform.Find("Title")?.GetComponent<Text>();
            titleLabel ??= transform.Find("Content/Title")?.GetComponent<Text>();

            rarityIcon ??= transform.Find("RarityIcon")?.GetComponent<Image>();
            rarityIcon ??= transform.Find("Content/RarityIcon")?.GetComponent<Image>();
            rarityIcon ??= transform.Find("Content/Header/RarityIcon")?.GetComponent<Image>();

            itemPreviewImage ??= transform.Find("ItemPreview")?.GetComponent<Image>();
            itemPreviewImage ??= transform.Find("Content/ItemPreview")?.GetComponent<Image>();

            itemNameLabel ??= transform.Find("ItemName")?.GetComponent<Text>();
            itemNameLabel ??= transform.Find("Content/ItemName")?.GetComponent<Text>();
            itemNameLabel ??= transform.Find("Content/Header/ItemName")?.GetComponent<Text>();

            statsLabel ??= transform.Find("Stats")?.GetComponent<Text>();
            statsLabel ??= transform.Find("Content/Stats")?.GetComponent<Text>();

            metaLabel ??= transform.Find("Meta")?.GetComponent<Text>();
            metaLabel ??= transform.Find("Content/Meta")?.GetComponent<Text>();

            statusLabel ??= transform.Find("Status")?.GetComponent<Text>();
            statusLabel ??= transform.Find("Content/Status")?.GetComponent<Text>();

            summaryLabel ??= transform.Find("Summary")?.GetComponent<Text>();
            summaryLabel ??= transform.Find("Content/Summary")?.GetComponent<Text>();

            emptyStateLabel ??= transform.Find("EmptyState")?.GetComponent<Text>();
            emptyStateLabel ??= transform.Find("Content/EmptyState")?.GetComponent<Text>();
        }

        public void ApplyBatchResult(ChestOpenBatchResult result)
        {
            if (result.openedCount <= 0)
                return;

            if (result.stoppedForReplace && result.lastRolled.IsValid)
            {
                ShowItem(result.lastRolled, "Daha iyi eşya çıktı — karşılaştırın.");
                return;
            }

            if (result.openedCount == 1 && result.lastRolled.IsValid && result.autoSoldCount == 0 && result.equippedCount == 1)
            {
                ShowItem(result.lastRolled, "Boş slota takıldı.");
                return;
            }

            if (result.openedCount == 1 && result.autoSoldCount == 1 && result.lastRolled.IsValid)
            {
                var extra = result.autoSellGold > 0d
                    ? " +" + NumberFormatUtility.Format(result.autoSellGold) + " altın"
                    : null;
                ShowItem(result.lastRolled, "Düşük nadirlik — otomatik satıldı.", extra);
                return;
            }

            if (result.lastRolled.IsValid)
            {
                ShowItem(result.lastRolled);
                SetSummaryText(BuildBatchSummary(result));
                return;
            }

            ShowSummaryOnly(BuildBatchSummary(result));
        }

        public void ShowItem(ArmyItemInstance item, string status = null, string extraStatusSuffix = null)
        {
            if (!item.IsValid)
            {
                ShowEmpty();
                return;
            }

            WireFromHierarchy();
            SetContentVisible(true);

            var rarityColor = ItemRarityCatalog.GetColor(item.rarity);
            if (itemNameLabel != null)
            {
                itemNameLabel.text = item.GetDisplayName();
                itemNameLabel.color = rarityColor;
            }

            if (rarityIcon != null)
            {
                var icon = ItemRarityIconSet.GetIcon(item.rarity);
                rarityIcon.sprite = icon;
                rarityIcon.enabled = icon != null;
                rarityIcon.color = icon != null ? Color.white : rarityColor;
            }

            if (itemPreviewImage != null)
            {
                var slotIcon = ItemSlotIconSet.GetIcon(item.slot, item.rarity);
                itemPreviewImage.sprite = slotIcon;
                itemPreviewImage.enabled = slotIcon != null;
                itemPreviewImage.color = Color.white;
                itemPreviewImage.preserveAspect = true;
            }

            if (statsLabel != null)
                statsLabel.text = ArmyStatsFormatter.FormatEquipmentSummary(item.GetStats());

            if (metaLabel != null)
            {
                var className = ArmyClassCatalog.Get(item.classType).displayName;
                var slotName = ItemSlotTypeExtensions.GetDisplayName(item.slot);
                metaLabel.text = className + " · " + slotName + " · +" + item.upgradeLevel;
            }

            SetStatusText(status, extraStatusSuffix);
            SetSummaryText(null);
        }

        public void ShowSummaryOnly(string summary)
        {
            WireFromHierarchy();
            SetContentVisible(true);

            ClearItemFields();
            SetStatusText(null);
            SetSummaryText(summary);
        }

        public void ShowEmpty()
        {
            WireFromHierarchy();
            SetContentVisible(false);
            ClearItemFields();
            SetStatusText(null);
            SetSummaryText(null);

            if (emptyStateLabel != null)
                emptyStateLabel.gameObject.SetActive(true);
        }

        void SetContentVisible(bool hasDrop)
        {
            if (contentRoot != null)
                contentRoot.SetActive(hasDrop);

            if (emptyStateLabel != null)
                emptyStateLabel.gameObject.SetActive(!hasDrop);
        }

        void ClearItemFields()
        {
            if (itemNameLabel != null)
                itemNameLabel.text = string.Empty;

            if (statsLabel != null)
                statsLabel.text = string.Empty;

            if (metaLabel != null)
                metaLabel.text = string.Empty;

            if (rarityIcon != null)
            {
                rarityIcon.sprite = null;
                rarityIcon.enabled = false;
            }

            if (itemPreviewImage != null)
            {
                itemPreviewImage.sprite = null;
                itemPreviewImage.enabled = false;
            }
        }

        void SetStatusText(string status, string suffix = null)
        {
            if (statusLabel == null)
                return;

            if (string.IsNullOrEmpty(status))
            {
                statusLabel.text = string.Empty;
                statusLabel.gameObject.SetActive(false);
                return;
            }

            statusLabel.gameObject.SetActive(true);
            statusLabel.text = string.IsNullOrEmpty(suffix) ? status : status + suffix;
        }

        void SetSummaryText(string summary)
        {
            if (summaryLabel == null)
                return;

            if (string.IsNullOrEmpty(summary))
            {
                summaryLabel.text = string.Empty;
                summaryLabel.gameObject.SetActive(false);
                return;
            }

            summaryLabel.gameObject.SetActive(true);
            summaryLabel.text = summary;
        }

        static string BuildBatchSummary(ChestOpenBatchResult result)
        {
            var sb = new StringBuilder();
            sb.Append(result.openedCount);
            sb.Append(" sandık açıldı");

            if (result.autoSoldCount > 0)
            {
                sb.Append(" · ");
                sb.Append(result.autoSoldCount);
                sb.Append(" düşük nadirlik satıldı");
                if (result.autoSellGold > 0d)
                    sb.Append(" (+" + NumberFormatUtility.Format(result.autoSellGold) + " altın)");
            }

            if (result.equippedCount > 0)
            {
                sb.Append(" · ");
                sb.Append(result.equippedCount);
                sb.Append(" boş slota takıldı");
            }

            return sb.ToString();
        }
    }
}
