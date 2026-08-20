using IdleGame.Battle;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class AutomationRowEntry : MonoBehaviour
    {
        int rowNumber;
        Image cardBackground;
        Image badgeBackground;
        Text badgeLabel;
        Text titleLabel;
        Text subtitleLabel;
        Button buyButton;
        Text buyLabel;
        Image buyImage;

        public void Setup(
            int row,
            Image cardBg,
            Image badgeBg,
            Text badge,
            Text title,
            Text subtitle,
            Button button,
            Text label,
            Image buyBtnImage)
        {
            rowNumber = row;
            cardBackground = cardBg;
            badgeBackground = badgeBg;
            badgeLabel = badge;
            titleLabel = title;
            subtitleLabel = subtitle;
            buyButton = button;
            buyLabel = label;
            buyImage = buyBtnImage;

            badgeLabel.text = row.ToString();
            buyButton.onClick.AddListener(OnBuyClicked);
            Refresh();
        }

        void OnDestroy()
        {
            if (buyButton != null)
                buyButton.onClick.RemoveListener(OnBuyClicked);
        }

        void OnBuyClicked()
        {
            IdleAutomationManager.Instance?.TryPurchaseAutomation(rowNumber);
            Refresh();
        }

        public void Refresh()
        {
            var manager = IdleAutomationManager.Instance;
            if (manager == null)
                return;

            var name = manager.GetRowDisplayName(rowNumber);
            var owned = manager.IsAutomated(rowNumber);
            manager.TryGetAutomationCost(rowNumber, out var cost);
            var campaignLocked = CampaignManager.Instance != null &&
                                 !CampaignManager.Instance.IsRowUnlockedByCampaign(rowNumber);

            titleLabel.text = name;
            subtitleLabel.text = campaignLocked
                ? "Kampanya boss'u geçilince açılır"
                : owned
                    ? "Bu birim sürekli çalışıyor"
                    : "Satın alınca tıklamaya gerek kalmaz";

            if (owned)
            {
                AutomationUIStyles.SetupImage(cardBackground, AutomationUIStyles.CardOwned);
                AutomationUIStyles.SetupImage(badgeBackground, AutomationUIStyles.BuyOwned);
                badgeLabel.color = Color.white;
                buyLabel.text = "✓ Aktif";
                buyImage.color = AutomationUIStyles.BuyOwned;
                buyButton.interactable = false;
                return;
            }

            AutomationUIStyles.SetupImage(cardBackground, AutomationUIStyles.CardBg);
            AutomationUIStyles.SetupImage(badgeBackground, AutomationUIStyles.BadgeBg);
            badgeLabel.color = AutomationUIStyles.Gold;

            buyLabel.text = campaignLocked ? "🔒" : NumberFormatUtility.Format(cost);
            var canAfford = !campaignLocked &&
                            CurrencyManager.Instance != null &&
                            CurrencyManager.Instance.Money >= cost;
            buyButton.interactable = canAfford;
            buyImage.color = canAfford ? AutomationUIStyles.BuyReady : AutomationUIStyles.BuyLocked;
        }
    }
}
