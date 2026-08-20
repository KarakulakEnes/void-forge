using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class RewardedAdPopupUI : MonoBehaviour
    {
        public static RewardedAdPopupUI Instance { get; private set; }

        const string CanvasName = "IdleGameCanvas";

        [SerializeField] GameObject panelRoot;
        [SerializeField] Text titleLabel;
        [SerializeField] Text descriptionLabel;
        [SerializeField] Text rewardAmountLabel;
        [SerializeField] Text usesLabel;
        [SerializeField] Button watchButton;
        [SerializeField] Text watchButtonLabel;
        [SerializeField] Image watchButtonImage;
        [SerializeField] Button closeButton;

        float previewRefreshTimer;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            AutomationUIStyles.EnsureAssets();
            EnsureRewardedAdManager();
            WireFromHierarchy();

            if (watchButton != null)
                watchButton.onClick.AddListener(OnWatchClicked);
            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);

            Hide();
        }

        void OnDestroy()
        {
            if (watchButton != null)
                watchButton.onClick.RemoveListener(OnWatchClicked);
            if (closeButton != null)
                closeButton.onClick.RemoveListener(Hide);

            if (Instance == this)
                Instance = null;
        }

        void OnEnable()
        {
            if (RewardedAdManager.Instance != null)
                RewardedAdManager.Instance.OnStateChanged += Refresh;

            if (IdleAutomationManager.Instance != null)
                IdleAutomationManager.Instance.OnAutomationChanged += Refresh;

            if (PlayerLevelManager.Instance != null)
                PlayerLevelManager.Instance.OnLevelChanged += Refresh;

            if (IdleUpgradeManager.Instance != null)
                IdleUpgradeManager.Instance.OnUpgradesChanged += Refresh;
        }

        void OnDisable()
        {
            if (RewardedAdManager.Instance != null)
                RewardedAdManager.Instance.OnStateChanged -= Refresh;

            if (IdleAutomationManager.Instance != null)
                IdleAutomationManager.Instance.OnAutomationChanged -= Refresh;

            if (PlayerLevelManager.Instance != null)
                PlayerLevelManager.Instance.OnLevelChanged -= Refresh;

            if (IdleUpgradeManager.Instance != null)
                IdleUpgradeManager.Instance.OnUpgradesChanged -= Refresh;
        }

        void Update()
        {
            if (panelRoot == null || !panelRoot.activeSelf)
                return;

            var manager = RewardedAdManager.Instance;
            if (manager != null && manager.IsWatchingAd)
            {
                Refresh();
                return;
            }

            previewRefreshTimer += Time.unscaledDeltaTime;
            if (previewRefreshTimer < 1f)
                return;

            previewRefreshTimer = 0f;
            Refresh();
        }

        public static RewardedAdPopupUI EnsureInstance()
        {
            if (Instance != null)
                return Instance;

            var existing = FindAnyObjectByType<RewardedAdPopupUI>(FindObjectsInactive.Include);
            if (existing != null)
                return existing;

            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
                return null;

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            var go = new GameObject("RewardedAdPanel", typeof(RectTransform));
            go.transform.SetParent(root, false);
            go.transform.SetAsLastSibling();
            return go.AddComponent<RewardedAdPopupUI>();
        }

        public void Toggle()
        {
            if (panelRoot != null && panelRoot.activeSelf)
                Hide();
            else
                Show();
        }

        public void Show()
        {
            EnsureUiBuilt();
            transform.SetAsLastSibling();
            panelRoot.SetActive(true);
            Refresh();
        }

        public void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        public void BuildNow()
        {
            if (transform.Find("Overlay") != null)
            {
                WireFromHierarchy();
                return;
            }

            BuildUi();
        }

        void OnWatchClicked()
        {
            RewardedAdManager.Instance?.TryStartWatchAd();
            Refresh();
        }

        void Refresh()
        {
            var manager = RewardedAdManager.Instance;
            if (manager == null)
                return;

            var reward = manager.GetPreviewReward();
            var perSecond = IdleAutomatedIncomeCalculator.GetAutomatedGoldPerSecond();
            var hasIncome = perSecond > 0d;

            if (descriptionLabel != null)
            {
                descriptionLabel.text = hasIncome
                    ? "Otomatik kazanç satırlarına göre 1 saatlik gelir (reklam simülasyonu)."
                    : "Önce en az bir kazanç satırını otomatikleştir.";
            }

            if (rewardAmountLabel != null)
            {
                rewardAmountLabel.text = hasIncome
                    ? "+" + NumberFormatUtility.Format(reward) + " altın"
                    : "+0 altın";
            }

            if (usesLabel != null)
                usesLabel.text = "Bugün kalan hak: " + manager.RemainingUsesToday + " / " + RewardedAdManager.DailyLimit;

            var canWatch = manager.CanStartWatch();

            if (watchButton != null)
                watchButton.interactable = canWatch && !manager.IsWatchingAd;

            if (watchButtonLabel != null)
            {
                if (manager.IsWatchingAd)
                    watchButtonLabel.text = "İzleniyor… " + Mathf.CeilToInt(manager.WatchSecondsRemaining) + " sn";
                else if (manager.RemainingUsesToday <= 0)
                    watchButtonLabel.text = "Yarın tekrar dene";
                else if (!hasIncome)
                    watchButtonLabel.text = "Reklam izle";
                else
                    watchButtonLabel.text = "Reklam izle (" + RewardedAdManager.SimulatedAdWatchSeconds.ToString("0") + " sn)";
            }

            if (watchButtonImage != null)
            {
                watchButtonImage.color = manager.IsWatchingAd
                    ? AutomationUIStyles.OpenBtn
                    : canWatch
                        ? AutomationUIStyles.BuyReady
                        : AutomationUIStyles.BuyLocked;
            }
        }

        void EnsureUiBuilt()
        {
            if (panelRoot == null)
                BuildUi();

            WireFromHierarchy();
        }

        void WireFromHierarchy()
        {
            panelRoot ??= transform.Find("Overlay")?.gameObject;
            if (panelRoot == null)
                return;

            var window = panelRoot.transform.Find("Window");
            if (window == null)
                return;

            titleLabel ??= window.Find("Title")?.GetComponent<Text>();
            descriptionLabel ??= window.Find("Description")?.GetComponent<Text>();
            rewardAmountLabel ??= window.Find("RewardAmount")?.GetComponent<Text>();
            usesLabel ??= window.Find("Uses")?.GetComponent<Text>();
            watchButton ??= window.Find("WatchButton")?.GetComponent<Button>();
            watchButtonLabel ??= window.Find("WatchButton/Label")?.GetComponent<Text>();
            watchButtonImage ??= window.Find("WatchButton")?.GetComponent<Image>();
            closeButton ??= window.Find("Header/CloseButton")?.GetComponent<Button>();
        }

        void BuildUi()
        {
            AutomationUIStyles.Stretch((RectTransform)transform);

            panelRoot = new GameObject("Overlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            panelRoot.transform.SetParent(transform, false);
            AutomationUIStyles.Stretch(panelRoot.GetComponent<RectTransform>());
            AutomationUIStyles.SetupImage(panelRoot.GetComponent<Image>(), AutomationUIStyles.Overlay);

            var overlayCanvas = panelRoot.AddComponent<Canvas>();
            overlayCanvas.overrideSorting = true;
            overlayCanvas.sortingOrder = 420;
            panelRoot.AddComponent<GraphicRaycaster>();

            var window = new GameObject("Window", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            window.transform.SetParent(panelRoot.transform, false);
            var windowRect = window.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.pivot = new Vector2(0.5f, 0.5f);
            windowRect.sizeDelta = new Vector2(520f, 360f);
            AutomationUIStyles.SetupImage(window.GetComponent<Image>(), AutomationUIStyles.WindowBg);

            var vlg = window.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(24, 24, 20, 20);
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var header = new GameObject("Header", typeof(RectTransform), typeof(LayoutElement));
            header.transform.SetParent(window.transform, false);
            header.GetComponent<LayoutElement>().preferredHeight = 40f;

            titleLabel = AutomationUIStyles.CreateText(header.transform, "Title", 28, TextAnchor.MiddleLeft, AutomationUIStyles.Gold, FontStyle.Bold);
            var titleRect = titleLabel.GetComponent<RectTransform>();
            titleRect.anchorMin = Vector2.zero;
            titleRect.anchorMax = Vector2.one;
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = new Vector2(-48f, 0f);
            titleLabel.text = "Reklam ödülü";

            var closeGo = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(header.transform, false);
            var closeRect = closeGo.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1f, 0.5f);
            closeRect.anchorMax = new Vector2(1f, 0.5f);
            closeRect.pivot = new Vector2(1f, 0.5f);
            closeRect.sizeDelta = new Vector2(40f, 40f);
            closeRect.anchoredPosition = Vector2.zero;
            AutomationUIStyles.SetupImage(closeGo.GetComponent<Image>(), AutomationUIStyles.CloseBtn);
            AutomationUIStyles.SetupButton(closeGo, AutomationUIStyles.CloseBtn, AutomationUIStyles.CloseBtn * 1.1f);
            closeButton = closeGo.GetComponent<Button>();
            var closeLabel = AutomationUIStyles.CreateText(closeGo.transform, "X", 24, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(closeLabel.GetComponent<RectTransform>());
            closeLabel.text = "×";

            descriptionLabel = CreateBlock(window.transform, "Description", 18, Color.white, 52f);
            rewardAmountLabel = CreateBlock(window.transform, "RewardAmount", 32, AutomationUIStyles.Gold, 48f, FontStyle.Bold);
            usesLabel = CreateBlock(window.transform, "Uses", 17, AutomationUIStyles.Subtitle, 28f);

            watchButton = CreateWatchButton(window.transform, out watchButtonLabel, out watchButtonImage);
        }

        static Text CreateBlock(Transform parent, string name, int size, Color color, float height, FontStyle style = FontStyle.Normal)
        {
            var text = AutomationUIStyles.CreateText(parent, name, size, TextAnchor.MiddleLeft, color, style);
            var le = text.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        static Button CreateWatchButton(Transform parent, out Text label, out Image image)
        {
            var go = new GameObject("WatchButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = 52f;
            image = go.GetComponent<Image>();
            AutomationUIStyles.SetupImage(image, AutomationUIStyles.BuyReady);
            AutomationUIStyles.SetupButton(go, AutomationUIStyles.BuyReady, AutomationUIStyles.BuyReady * 1.08f);
            label = AutomationUIStyles.CreateText(go.transform, "Label", 20, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(label.GetComponent<RectTransform>());
            return go.GetComponent<Button>();
        }

        static void EnsureRewardedAdManager()
        {
            if (RewardedAdManager.Instance != null)
                return;

            var go = new GameObject("RewardedAdManager");
            go.AddComponent<RewardedAdManager>();
        }
    }
}
