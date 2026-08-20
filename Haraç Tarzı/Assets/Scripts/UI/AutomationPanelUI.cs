using IdleGame.Battle;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class AutomationPanelUI : MonoBehaviour
    {
        [SerializeField] GameObject panelRoot;
        [SerializeField] Transform rowListParent;
        [SerializeField] Button closeButton;

        bool rowsBuilt;

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();

            if (panelRoot == null)
                panelRoot = gameObject;

            EnsureRowListParent();
            StyleExistingChrome();
            BindCloseButton();

            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);

            panelRoot.SetActive(false);
        }

        void Start()
        {
            EnsureInitialized();
        }

        void OnEnable()
        {
            if (IdleAutomationManager.Instance != null)
                IdleAutomationManager.Instance.OnAutomationChanged += RefreshAll;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged += OnMoneyChanged;
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged += RefreshAll;
        }

        void OnDisable()
        {
            if (IdleAutomationManager.Instance != null)
                IdleAutomationManager.Instance.OnAutomationChanged -= RefreshAll;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged -= OnMoneyChanged;
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged -= RefreshAll;
        }

        void OnMoneyChanged(double _)
        {
            if (panelRoot != null && panelRoot.activeSelf)
                RefreshAll();
        }

        public void Toggle()
        {
            if (panelRoot == null)
                return;

            var show = !panelRoot.activeSelf;
            panelRoot.SetActive(show);
            if (show)
            {
                EnsureInitialized();
                RefreshAll();
            }
        }

        void EnsureInitialized()
        {
            EnsureRowListParent();
            StyleExistingChrome();
            BindCloseButton();

            if (!rowsBuilt || NeedsRowRebuild())
            {
                ClearAutoRows();
                BuildRows();
                rowsBuilt = true;
            }
            else
                LayoutRebuilder.ForceRebuildLayoutImmediate(rowListParent as RectTransform);
        }

        bool NeedsRowRebuild()
        {
            if (rowListParent == null || rowListParent.childCount == 0)
                return false;

            var first = rowListParent.GetChild(0) as RectTransform;
            return first != null && first.rect.width < 120f;
        }

        void ClearAutoRows()
        {
            if (rowListParent == null)
                return;

            for (var i = rowListParent.childCount - 1; i >= 0; i--)
            {
                var child = rowListParent.GetChild(i);
                if (child.name.StartsWith("AutoRow_"))
                    Destroy(child.gameObject);
            }
        }

        void EnsureRowListParent()
        {
            if (rowListParent == null && panelRoot != null)
            {
                var content = panelRoot.transform.Find("Window/Scroll/Viewport/Content");
                if (content == null)
                    content = panelRoot.transform.Find("Window/Scroll/Content");
                if (content != null)
                    rowListParent = content;
            }

            PanelListScroll.EnsureConfigured(panelRoot != null ? panelRoot.transform : null, ref rowListParent);
            ConfigureRowListParent();
        }

        void ConfigureRowListParent()
        {
            if (rowListParent == null)
                return;

            var contentRect = rowListParent as RectTransform;
            if (contentRect != null)
            {
                contentRect.anchorMin = new Vector2(0f, 1f);
                contentRect.anchorMax = new Vector2(1f, 1f);
                contentRect.pivot = new Vector2(0.5f, 1f);
                contentRect.anchoredPosition = Vector2.zero;
                contentRect.sizeDelta = new Vector2(0f, 0f);
            }

            var vlg = rowListParent.GetComponent<VerticalLayoutGroup>();
            if (vlg == null)
                vlg = rowListParent.gameObject.AddComponent<VerticalLayoutGroup>();

            vlg.spacing = 10;
            vlg.padding = new RectOffset(6, 6, 6, 12);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var fitter = rowListParent.GetComponent<ContentSizeFitter>();
            if (fitter == null)
                fitter = rowListParent.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        public void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        void BindCloseButton()
        {
            if (closeButton != null || panelRoot == null)
                return;

            var close = panelRoot.transform.Find("Window/Header/CloseButton");
            if (close == null)
                close = panelRoot.transform.Find("Window/CloseButton");
            if (close != null)
                closeButton = close.GetComponent<Button>();
        }

        void StyleExistingChrome()
        {
            var overlay = panelRoot.GetComponent<Image>();
            if (overlay != null)
                AutomationUIStyles.SetupImage(overlay, AutomationUIStyles.Overlay);

            var window = panelRoot.transform.Find("Window");
            if (window == null)
                return;

            var windowImg = window.GetComponent<Image>();
            if (windowImg != null)
                AutomationUIStyles.SetupImage(windowImg, AutomationUIStyles.WindowBg);

            var header = window.Find("Header");
            if (header == null)
            {
                CreateHeader(window);
                return;
            }

            var scroll = window.Find("Scroll");
            if (scroll != null)
            {
                var scrollImg = scroll.GetComponent<Image>();
                if (scrollImg != null)
                    AutomationUIStyles.SetupImage(scrollImg, AutomationUIStyles.ScrollBg);
            }
        }

        void CreateHeader(Transform window)
        {
            var oldTitle = window.Find("Title");
            if (oldTitle != null)
                Destroy(oldTitle.gameObject);

            var oldClose = window.Find("CloseButton");

            var header = new GameObject("Header", typeof(RectTransform), typeof(Image));
            header.transform.SetParent(window, false);
            header.transform.SetAsFirstSibling();
            var headerRect = header.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 1);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.pivot = new Vector2(0.5f, 1);
            headerRect.sizeDelta = new Vector2(0, 96);
            AutomationUIStyles.SetupImage(header.GetComponent<Image>(), AutomationUIStyles.HeaderBg);

            var accent = new GameObject("Accent", typeof(RectTransform), typeof(Image));
            accent.transform.SetParent(header.transform, false);
            var accentRect = accent.GetComponent<RectTransform>();
            accentRect.anchorMin = new Vector2(0, 0);
            accentRect.anchorMax = new Vector2(1, 0);
            accentRect.pivot = new Vector2(0.5f, 0);
            accentRect.sizeDelta = new Vector2(0, 3);
            AutomationUIStyles.SetupImage(accent.GetComponent<Image>(), AutomationUIStyles.Gold);

            var title = AutomationUIStyles.CreateText(header.transform, "Title", 34, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.45f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = new Vector2(20, 0);
            titleRect.offsetMax = new Vector2(-60, -12);
            title.text = "Otomatikleştirme";

            var subtitle = AutomationUIStyles.CreateText(header.transform, "Subtitle", 20, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            var subRect = subtitle.GetComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0, 0);
            subRect.anchorMax = new Vector2(1, 0.42f);
            subRect.offsetMin = new Vector2(20, 10);
            subRect.offsetMax = new Vector2(-60, 0);
            subtitle.text = "Birimlerin kendi kendine çalışmasını satın al";

            if (oldClose != null)
            {
                oldClose.SetParent(header.transform, false);
                var closeRect = oldClose.GetComponent<RectTransform>();
                closeRect.anchorMin = new Vector2(1, 1);
                closeRect.anchorMax = new Vector2(1, 1);
                closeRect.pivot = new Vector2(1, 1);
                closeRect.sizeDelta = new Vector2(44, 44);
                closeRect.anchoredPosition = new Vector2(-10, -10);
                var closeImg = oldClose.GetComponent<Image>();
                if (closeImg != null)
                    AutomationUIStyles.SetupImage(closeImg, AutomationUIStyles.CloseBtn);
            }

            var scroll = window.Find("Scroll");
            if (scroll != null)
            {
                var scrollRect = scroll.GetComponent<RectTransform>();
                scrollRect.offsetMax = new Vector2(-16, -104);
            }
        }

        void BuildRows()
        {
            if (rowListParent == null)
                return;

            for (var i = rowListParent.childCount - 1; i >= 0; i--)
                Destroy(rowListParent.GetChild(i).gameObject);

            for (var row = 1; row <= 10; row++)
                CreateRowEntry(row);

            LayoutRebuilder.ForceRebuildLayoutImmediate(rowListParent as RectTransform);
        }

        void CreateRowEntry(int rowNumber)
        {
            var card = new GameObject("AutoRow_" + rowNumber, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(rowListParent, false);

            var cardRect = card.GetComponent<RectTransform>();
            cardRect.localScale = Vector3.one;

            var cardLayout = card.GetComponent<LayoutElement>();
            cardLayout.minHeight = 96;
            cardLayout.preferredHeight = 96;
            cardLayout.flexibleWidth = 1;
            cardLayout.minWidth = 200;

            var cardBg = card.GetComponent<Image>();
            AutomationUIStyles.SetupImage(cardBg, AutomationUIStyles.CardBg);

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
            badgeLe.flexibleWidth = 0;
            var badgeBg = badgeGo.GetComponent<Image>();
            AutomationUIStyles.SetupImage(badgeBg, AutomationUIStyles.BadgeBg);
            var badgeLabel = AutomationUIStyles.CreateText(badgeGo.transform, "Num", 24, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            AutomationUIStyles.Stretch(badgeLabel.GetComponent<RectTransform>());

            var textCol = new GameObject("TextColumn", typeof(RectTransform), typeof(LayoutElement), typeof(VerticalLayoutGroup));
            textCol.transform.SetParent(card.transform, false);
            var textLe = textCol.GetComponent<LayoutElement>();
            textLe.flexibleWidth = 1;
            textLe.minWidth = 120;
            textLe.preferredWidth = 200;
            var textVlg = textCol.GetComponent<VerticalLayoutGroup>();
            textVlg.spacing = 2;
            textVlg.childAlignment = TextAnchor.MiddleLeft;
            textVlg.childControlWidth = true;
            textVlg.childControlHeight = true;
            textVlg.childForceExpandWidth = true;
            textVlg.childForceExpandHeight = false;

            var title = AutomationUIStyles.CreateText(textCol.transform, "Title", 24, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            var titleLe = title.gameObject.AddComponent<LayoutElement>();
            titleLe.preferredHeight = 30;
            titleLe.minHeight = 30;
            var subtitle = AutomationUIStyles.CreateText(textCol.transform, "Subtitle", 17, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            var subLe = subtitle.gameObject.AddComponent<LayoutElement>();
            subLe.preferredHeight = 22;
            subLe.minHeight = 22;

            var btnGo = new GameObject("BuyButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnGo.transform.SetParent(card.transform, false);
            var btnLe = btnGo.GetComponent<LayoutElement>();
            btnLe.minWidth = 130;
            btnLe.preferredWidth = 130;
            btnLe.minHeight = 52;
            btnLe.preferredHeight = 52;
            btnLe.flexibleWidth = 0;
            var buyImage = btnGo.GetComponent<Image>();
            AutomationUIStyles.SetupImage(buyImage, AutomationUIStyles.BuyReady);
            var buyButton = AutomationUIStyles.SetupButton(btnGo, AutomationUIStyles.BuyReady, AutomationUIStyles.BuyReady * 1.12f);
            var buyLabel = AutomationUIStyles.CreateText(btnGo.transform, "Price", 18, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(buyLabel.GetComponent<RectTransform>());

            card.AddComponent<AutomationRowEntry>().Setup(
                rowNumber, cardBg, badgeBg, badgeLabel, title, subtitle, buyButton, buyLabel, buyImage);
        }

        void RefreshAll()
        {
            if (rowListParent == null)
                return;

            for (var i = 0; i < rowListParent.childCount; i++)
                rowListParent.GetChild(i).GetComponent<AutomationRowEntry>()?.Refresh();
        }
    }
}
