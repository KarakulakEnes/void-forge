using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    /// <summary>Oyuncu seviyesi paneli (eski rebirth UI bileşeni adı sahne uyumluluğu için korunur).</summary>
    public class RebirthPanelUI : MonoBehaviour
    {
        const string CanvasName = "IdleGameCanvas";
        const string OverlayName = "Overlay";
        const float HeaderHeight = 108f;
        const float BodyTopGap = 12f;

        [SerializeField] GameObject panelRoot;
        [SerializeField] Button closeButton;
        [SerializeField] Button wipeSaveButton;
        [SerializeField] Text levelValueText;
        [SerializeField] Text xpProgressValueText;
        [SerializeField] Text lifetimeXpValueText;
        [SerializeField] Text bonusValueText;
        [SerializeField] Text nextLevelValueText;

        bool listenersBound;

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();
            EnsureUiBuilt();
            BindListeners();
            Hide();
        }

        void OnEnable()
        {
            if (PlayerLevelManager.Instance != null)
                PlayerLevelManager.Instance.OnLevelChanged += Refresh;
            if (IdleUpgradeManager.Instance != null)
                IdleUpgradeManager.Instance.OnUpgradesChanged += Refresh;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged += OnMoneyChanged;
        }

        void OnDisable()
        {
            if (PlayerLevelManager.Instance != null)
                PlayerLevelManager.Instance.OnLevelChanged -= Refresh;
            if (IdleUpgradeManager.Instance != null)
                IdleUpgradeManager.Instance.OnUpgradesChanged -= Refresh;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged -= OnMoneyChanged;
        }

        void OnMoneyChanged(double _)
        {
            if (panelRoot != null && panelRoot.activeSelf)
                Refresh();
        }

        public static RebirthPanelUI EnsureInstance()
        {
            var existing = FindAnyObjectByType<RebirthPanelUI>(FindObjectsInactive.Include);
            if (existing != null)
                return existing;

            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
                return null;

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            var go = new GameObject("LevelPanel", typeof(RectTransform));
            go.transform.SetParent(root, false);
            go.transform.SetAsLastSibling();
            AutomationUIStyles.Stretch(go.GetComponent<RectTransform>());
            go.SetActive(true);
            return go.AddComponent<RebirthPanelUI>();
        }

        void BindListeners()
        {
            if (listenersBound)
                return;

            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);

            if (wipeSaveButton != null)
                wipeSaveButton.onClick.AddListener(OnWipeSaveClicked);

            listenersBound = true;
        }

        void OnWipeSaveClicked()
        {
            IdleGameSaveManager.Instance?.WipeAndResetRuntime();
            Refresh();
        }

        public void Toggle()
        {
            EnsureUiBuilt();
            BindListeners();

            if (panelRoot == null)
                return;

            var show = !panelRoot.activeSelf;
            panelRoot.SetActive(show);
            if (show)
            {
                transform.SetAsLastSibling();
                ApplyLayoutFix();
                Refresh();
            }
        }

        void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        void Refresh()
        {
            var manager = PlayerLevelManager.Instance;
            if (manager == null)
                return;

            if (levelValueText != null)
                levelValueText.text = manager.PlayerLevel.ToString();
            if (lifetimeXpValueText != null)
                lifetimeXpValueText.text = NumberFormatUtility.Format(manager.LifetimeXp);
            if (bonusValueText != null)
                bonusValueText.text = "+" + manager.BonusPercent.ToString("0.##") + "%";
            if (xpProgressValueText != null)
            {
                xpProgressValueText.text =
                    NumberFormatUtility.Format(manager.XpInCurrentLevel) + " / " +
                    NumberFormatUtility.Format(manager.XpNeededForNextLevel);
            }

            if (nextLevelValueText != null)
            {
                var nextLevel = manager.PlayerLevel + 1;
                var totalNeeded = PlayerLevelEconomy.GetTotalXpRequiredForLevel(nextLevel);
                nextLevelValueText.text =
                    "Sv " + nextLevel + " · toplam " + NumberFormatUtility.Format(totalNeeded);
            }

            var headerSubtitle = panelRoot != null
                ? panelRoot.transform.Find("Window/Header/Subtitle")?.GetComponent<Text>()
                : null;
            if (headerSubtitle != null)
            {
                var perLevel = manager.EffectiveBonusPerLevel * 100f;
                headerSubtitle.text =
                    "Ömür boyu kazanç = XP · seviye başı +%" + perLevel.ToString("0.##") +
                    " · ilerleme sıfırlanmaz";
            }
        }

        void EnsureUiBuilt()
        {
            if (panelRoot == null)
            {
                var existing = transform.Find(OverlayName);
                if (existing != null)
                    panelRoot = existing.gameObject;
            }

            if (levelValueText != null && panelRoot != null)
            {
                ApplyLayoutFix();
                return;
            }

            BuildUi();
            BindListeners();
            ApplyLayoutFix();
        }

        void ApplyLayoutFix()
        {
            if (panelRoot == null)
                return;

            var window = panelRoot.transform.Find("Window") as RectTransform;
            if (window == null)
                return;

            window.sizeDelta = new Vector2(560, 560);

            var header = window.Find("Header") as RectTransform;
            if (header != null)
            {
                header.sizeDelta = new Vector2(0, HeaderHeight);

                var subtitle = header.Find("Subtitle") as RectTransform;
                if (subtitle != null)
                {
                    subtitle.anchorMin = new Vector2(0, 0);
                    subtitle.anchorMax = new Vector2(1, 0.38f);
                    subtitle.offsetMin = new Vector2(20, 6);
                    subtitle.offsetMax = new Vector2(-56, 4);
                }

                var title = header.Find("Title") as RectTransform;
                if (title != null)
                {
                    title.anchorMin = new Vector2(0, 0.4f);
                    title.anchorMax = new Vector2(1, 1);
                    title.offsetMin = new Vector2(20, 0);
                    title.offsetMax = new Vector2(-56, -10);
                }
            }

            var body = window.Find("Body") as RectTransform;
            if (body != null)
            {
                body.offsetMin = new Vector2(24, 72);
                body.offsetMax = new Vector2(-24, -(HeaderHeight + BodyTopGap));
            }
        }

        void BuildUi()
        {
            var hostRect = GetComponent<RectTransform>();
            if (hostRect == null)
                hostRect = gameObject.AddComponent<RectTransform>();
            AutomationUIStyles.Stretch(hostRect);

            var hostImage = GetComponent<Image>();
            if (hostImage != null)
                Destroy(hostImage);

            panelRoot = new GameObject(OverlayName, typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            panelRoot.transform.SetParent(transform, false);
            var overlayRect = panelRoot.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(overlayRect);
            AutomationUIStyles.SetupImage(panelRoot.GetComponent<Image>(), AutomationUIStyles.Overlay);

            var overlayCanvas = panelRoot.AddComponent<Canvas>();
            overlayCanvas.overrideSorting = true;
            overlayCanvas.sortingOrder = 350;
            panelRoot.AddComponent<GraphicRaycaster>();

            var window = new GameObject("Window", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(panelRoot.transform, false);
            var windowRect = window.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.sizeDelta = new Vector2(560, 560);
            AutomationUIStyles.SetupImage(window.GetComponent<Image>(), AutomationUIStyles.WindowBg);

            closeButton = CreateHeader(window.transform);

            var body = new GameObject("Body", typeof(RectTransform));
            body.transform.SetParent(window.transform, false);
            var bodyRect = body.GetComponent<RectTransform>();
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(24, 72);
            bodyRect.offsetMax = new Vector2(-24, -(HeaderHeight + BodyTopGap));

            var y = 8f;
            levelValueText = CreateStatRow(body.transform, "Oyuncu seviyesi", ref y, true);
            bonusValueText = CreateStatRow(body.transform, "Kazanç bonusu", ref y, false);
            xpProgressValueText = CreateStatRow(body.transform, "Sonraki seviye XP", ref y, false);
            nextLevelValueText = CreateStatRow(body.transform, "Sonraki seviye", ref y, false);
            lifetimeXpValueText = CreateStatRow(body.transform, "Toplam XP (ömür boyu altın)", ref y, false);

            wipeSaveButton = CreateActionButton(window.transform, "Kaydı Sil", new Vector2(0, 28), false);
        }

        static Button CreateHeader(Transform window)
        {
            var header = new GameObject("Header", typeof(RectTransform), typeof(Image));
            header.transform.SetParent(window, false);
            var headerRect = header.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 1);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.pivot = new Vector2(0.5f, 1);
            headerRect.sizeDelta = new Vector2(0, HeaderHeight);
            AutomationUIStyles.SetupImage(header.GetComponent<Image>(), AutomationUIStyles.HeaderBg);

            var title = AutomationUIStyles.CreateText(header.transform, "Title", 34, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.4f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = new Vector2(20, 0);
            titleRect.offsetMax = new Vector2(-56, -10);
            title.text = "Oyuncu Seviyesi";

            var subtitle = AutomationUIStyles.CreateText(header.transform, "Subtitle", 18, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            var subRect = subtitle.GetComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0, 0);
            subRect.anchorMax = new Vector2(1, 0.38f);
            subRect.offsetMin = new Vector2(20, 6);
            subRect.offsetMax = new Vector2(-56, 4);
            subtitle.fontSize = 16;
            subtitle.horizontalOverflow = HorizontalWrapMode.Wrap;
            subtitle.text = "Ömür boyu kazanç = XP · seviye başı +%1,5 · ilerleme sıfırlanmaz";

            var closeGo = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(header.transform, false);
            var closeRect = closeGo.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1, 1);
            closeRect.anchorMax = new Vector2(1, 1);
            closeRect.pivot = new Vector2(1, 1);
            closeRect.sizeDelta = new Vector2(44, 44);
            closeRect.anchoredPosition = new Vector2(-10, -10);
            AutomationUIStyles.SetupImage(closeGo.GetComponent<Image>(), AutomationUIStyles.CloseBtn);
            AutomationUIStyles.SetupButton(closeGo, AutomationUIStyles.CloseBtn, new Color(0.55f, 0.22f, 0.24f));
            var closeLabel = AutomationUIStyles.CreateText(closeGo.transform, "X", 26, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(closeLabel.GetComponent<RectTransform>());
            closeLabel.text = "×";

            return closeGo.GetComponent<Button>();
        }

        static Text CreateStatRow(Transform parent, string label, ref float top, bool highlight)
        {
            var row = new GameObject(label, typeof(RectTransform), typeof(Image));
            row.transform.SetParent(parent, false);
            var rowRect = row.GetComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0, 1);
            rowRect.anchorMax = new Vector2(1, 1);
            rowRect.pivot = new Vector2(0.5f, 1);
            rowRect.sizeDelta = new Vector2(0, 56);
            rowRect.anchoredPosition = new Vector2(0, -top);
            top += 62f;
            AutomationUIStyles.SetupImage(row.GetComponent<Image>(), highlight ? AutomationUIStyles.CardOwned : AutomationUIStyles.CardBg);

            var labelText = AutomationUIStyles.CreateText(row.transform, "Label", 20, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            var labelRect = labelText.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0, 0);
            labelRect.anchorMax = new Vector2(0.55f, 1);
            labelRect.offsetMin = new Vector2(16, 0);
            labelRect.offsetMax = Vector2.zero;
            labelText.text = label;

            var valueText = AutomationUIStyles.CreateText(
                row.transform,
                "Value",
                24,
                TextAnchor.MiddleRight,
                highlight ? AutomationUIStyles.Gold : Color.white,
                FontStyle.Bold);
            var valueRect = valueText.GetComponent<RectTransform>();
            valueRect.anchorMin = new Vector2(0.55f, 0);
            valueRect.anchorMax = new Vector2(1, 1);
            valueRect.offsetMin = Vector2.zero;
            valueRect.offsetMax = new Vector2(-16, 0);
            valueText.text = "0";

            return valueText;
        }

        static Button CreateActionButton(Transform parent, string label, Vector2 bottomOffset, bool primary = true)
        {
            var btnGo = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);
            var btnRect = btnGo.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0);
            btnRect.anchorMax = new Vector2(0.5f, 0);
            btnRect.pivot = new Vector2(0.5f, 0);
            btnRect.sizeDelta = new Vector2(170, 48);
            btnRect.anchoredPosition = bottomOffset;
            var normal = primary ? AutomationUIStyles.BuyReady : AutomationUIStyles.CloseBtn;
            AutomationUIStyles.SetupImage(btnGo.GetComponent<Image>(), normal);
            AutomationUIStyles.SetupButton(btnGo, normal, normal * 1.1f);
            var btnLabel = AutomationUIStyles.CreateText(btnGo.transform, "Label", 22, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(btnLabel.GetComponent<RectTransform>());
            btnLabel.text = label;
            return btnGo.GetComponent<Button>();
        }
    }
}
