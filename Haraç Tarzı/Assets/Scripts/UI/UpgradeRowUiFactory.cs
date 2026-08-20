using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    /// <summary>Geliştirme satırı prefab şablonu — editor ve prefab oluşturma menüsü buradan üretir.</summary>
    public static class UpgradeRowUiFactory
    {
        public const string RootName = "UpgradeRow";

        public static GameObject CreatePrototype()
        {
            AutomationUIStyles.EnsureAssets();

            var card = new GameObject(RootName, typeof(RectTransform), typeof(Image), typeof(LayoutElement), typeof(UpgradeRowEntry));
            var cardLayout = card.GetComponent<LayoutElement>();
            cardLayout.minHeight = 96;
            cardLayout.preferredHeight = 96;
            cardLayout.flexibleWidth = 1;
            cardLayout.minWidth = 200;

            AutomationUIStyles.SetupImage(card.GetComponent<Image>(), AutomationUIStyles.CardBg);

            var border = new GameObject("Border", typeof(RectTransform), typeof(Image));
            border.transform.SetParent(card.transform, false);
            border.transform.SetAsFirstSibling();
            var borderRect = border.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(borderRect);
            borderRect.offsetMin = new Vector2(2, 2);
            borderRect.offsetMax = new Vector2(-2, -2);
            AutomationUIStyles.SetupImage(border.GetComponent<Image>(), AutomationUIStyles.CardBorder);

            var h = card.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(12, 12, 10, 10);
            h.spacing = 12;
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = true;

            var badgeGo = new GameObject("Badge", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badgeGo.transform.SetParent(card.transform, false);
            var badgeLe = badgeGo.GetComponent<LayoutElement>();
            badgeLe.minWidth = 56;
            badgeLe.preferredWidth = 56;
            badgeLe.minHeight = 56;
            badgeLe.preferredHeight = 56;
            AutomationUIStyles.SetupImage(badgeGo.GetComponent<Image>(), AutomationUIStyles.BadgeBg);
            var badgeLabel = AutomationUIStyles.CreateText(badgeGo.transform, "Num", 20, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            AutomationUIStyles.Stretch(badgeLabel.GetComponent<RectTransform>());

            var textCol = new GameObject("TextColumn", typeof(RectTransform), typeof(LayoutElement), typeof(VerticalLayoutGroup));
            textCol.transform.SetParent(card.transform, false);
            var textLe = textCol.GetComponent<LayoutElement>();
            textLe.flexibleWidth = 1;
            textLe.minWidth = 120;
            var textVlg = textCol.GetComponent<VerticalLayoutGroup>();
            textVlg.spacing = 2;
            textVlg.childAlignment = TextAnchor.MiddleLeft;
            textVlg.childControlWidth = true;
            textVlg.childControlHeight = true;
            textVlg.childForceExpandWidth = true;

            var title = AutomationUIStyles.CreateText(textCol.transform, "Title", 22, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 28;
            var subtitle = AutomationUIStyles.CreateText(textCol.transform, "Subtitle", 16, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            subtitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 20;

            var btnGo = new GameObject("BuyButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnGo.transform.SetParent(card.transform, false);
            var btnLe = btnGo.GetComponent<LayoutElement>();
            btnLe.minWidth = 150;
            btnLe.preferredWidth = 150;
            btnLe.minHeight = 52;
            btnLe.preferredHeight = 52;
            var buyImage = btnGo.GetComponent<Image>();
            AutomationUIStyles.SetupImage(buyImage, AutomationUIStyles.BuyReady);
            AutomationUIStyles.SetupButton(btnGo, AutomationUIStyles.BuyReady, AutomationUIStyles.BuyReady * 1.12f);
            var buyLabel = AutomationUIStyles.CreateText(btnGo.transform, "Price", 17, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            buyLabel.horizontalOverflow = HorizontalWrapMode.Overflow;
            buyLabel.verticalOverflow = VerticalWrapMode.Overflow;
            AutomationUIStyles.Stretch(buyLabel.GetComponent<RectTransform>());

            card.GetComponent<UpgradeRowEntry>().WireReferences();
            return card;
        }
    }
}
