using IdleGame.Battle;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class UpgradeRowEntry : MonoBehaviour
    {
        [SerializeField] Image cardBackground;
        [SerializeField] Image badgeBackground;
        [SerializeField] Text badgeLabel;
        [SerializeField] Text titleLabel;
        [SerializeField] Text subtitleLabel;
        [SerializeField] Button buyButton;
        [SerializeField] Text buyLabel;
        [SerializeField] Image buyImage;

        int upgradeId;

        public void WireReferences()
        {
            if (cardBackground == null)
                cardBackground = GetComponent<Image>();

            var badge = transform.Find("Badge");
            if (badge != null)
            {
                if (badgeBackground == null)
                    badgeBackground = badge.GetComponent<Image>();
                if (badgeLabel == null)
                    badgeLabel = badge.Find("Num")?.GetComponent<Text>();
            }

            var textCol = transform.Find("TextColumn");
            if (textCol != null)
            {
                if (titleLabel == null)
                    titleLabel = textCol.Find("Title")?.GetComponent<Text>();
                if (subtitleLabel == null)
                    subtitleLabel = textCol.Find("Subtitle")?.GetComponent<Text>();
            }

            var buy = transform.Find("BuyButton");
            if (buy != null)
            {
                if (buyButton == null)
                    buyButton = buy.GetComponent<Button>();
                if (buyImage == null)
                    buyImage = buy.GetComponent<Image>();
                if (buyLabel == null)
                    buyLabel = buy.Find("Price")?.GetComponent<Text>();
            }
        }

        public void Initialize(int id)
        {
            WireReferences();
            upgradeId = id;

            if (buyButton != null)
            {
                buyButton.onClick.RemoveListener(OnBuyClicked);
                buyButton.onClick.AddListener(OnBuyClicked);
            }

            Refresh();
        }

        void OnDestroy()
        {
            if (buyButton != null)
                buyButton.onClick.RemoveListener(OnBuyClicked);
        }

        void OnBuyClicked()
        {
            IdleUpgradeManager.Instance?.TryPurchase(upgradeId);
            Refresh();
        }

        public void Refresh()
        {
            WireReferences();

            var manager = IdleUpgradeManager.Instance;
            if (manager == null || badgeLabel == null || titleLabel == null || subtitleLabel == null)
                return;

            var entry = IdleUpgradeCatalog.Get(upgradeId);
            var owned = manager.IsPurchased(upgradeId);
            var campaignLocked = entry.effectType == IdleUpgradeEffectType.RowIncomeMultiplier &&
                                 CampaignManager.Instance != null &&
                                 !CampaignManager.Instance.IsRowUnlockedByCampaign(entry.rowNumber);

            badgeLabel.text = (upgradeId + 1).ToString();
            GetDisplayTexts(entry, out var title, out var subtitle);
            titleLabel.text = title;
            subtitleLabel.text = campaignLocked ? "Kampanya boss'u geçilince açılır" : subtitle;

            if (owned)
            {
                AutomationUIStyles.SetupImage(cardBackground, AutomationUIStyles.CardOwned);
                AutomationUIStyles.SetupImage(badgeBackground, AutomationUIStyles.BuyOwned);
                badgeLabel.color = Color.white;
                if (buyLabel != null)
                    buyLabel.text = "✓ Alındı";
                if (buyImage != null)
                    buyImage.color = AutomationUIStyles.BuyOwned;
                if (buyButton != null)
                    buyButton.interactable = false;
                return;
            }

            AutomationUIStyles.SetupImage(cardBackground, AutomationUIStyles.CardBg);
            AutomationUIStyles.SetupImage(badgeBackground, AutomationUIStyles.BadgeBg);
            badgeLabel.color = AutomationUIStyles.Gold;

            if (buyLabel != null)
                buyLabel.text = campaignLocked ? "🔒" : NumberFormatUtility.Format(entry.cost);
            var canAfford = !campaignLocked &&
                            CurrencyManager.Instance != null &&
                            CurrencyManager.Instance.Money >= entry.cost;
            if (buyButton != null)
                buyButton.interactable = canAfford;
            if (buyImage != null)
                buyImage.color = canAfford ? AutomationUIStyles.BuyReady : AutomationUIStyles.BuyLocked;
        }

        static void GetDisplayTexts(IdleUpgradeEntry entry, out string title, out string subtitle)
        {
            switch (entry.effectType)
            {
                case IdleUpgradeEffectType.RowIncomeMultiplier:
                case IdleUpgradeEffectType.AllRowsIncomeMultiplier:
                    title = entry.GetTitle();
                    subtitle = entry.GetSubtitle();
                    return;
                case IdleUpgradeEffectType.LevelBonusPerLevel:
                    title = "Seviye bonus gücü";
                    subtitle = "Seviye başı +%" + (entry.levelBonusAdd * 100f).ToString("0") + " ekstra";
                    return;
                default:
                    title = entry.GetTitle();
                    subtitle = entry.GetSubtitle();
                    return;
            }
        }

#if UNITY_EDITOR
        void Reset() => WireReferences();

        void OnValidate() => WireReferences();
#endif
    }
}
