using IdleGame.Battle;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class UpgradePanelUI : MonoBehaviour
    {
        const string CanvasName = "IdleGameCanvas";
        const string RowPrefabResourcesPath = "UI/UpgradeRow";
        const string RowPrefabAssetPath = "Assets/Prefabs/UI/UpgradeRow.prefab";

        [SerializeField] GameObject panelRoot;
        [SerializeField] Transform rowListParent;
        [SerializeField] Button closeButton;
        [SerializeField] UpgradeRowEntry rowPrefab;

        bool rowsBuilt;

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();

            if (panelRoot == null)
                panelRoot = gameObject;

            if (panelRoot.transform.Find("Window") == null)
                BuildPanelChrome();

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
            if (IdleUpgradeManager.Instance != null)
                IdleUpgradeManager.Instance.OnUpgradesChanged += RefreshAll;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged += OnMoneyChanged;
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged += RefreshAll;
        }

        void OnDisable()
        {
            if (IdleUpgradeManager.Instance != null)
                IdleUpgradeManager.Instance.OnUpgradesChanged -= RefreshAll;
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

        public static UpgradePanelUI EnsureInstance()
        {
            var existing = FindAnyObjectByType<UpgradePanelUI>(FindObjectsInactive.Include);
            if (existing != null)
                return existing;

            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
                return null;

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            var go = new GameObject("UpgradePanel", typeof(RectTransform));
            go.transform.SetParent(root, false);
            AutomationUIStyles.Stretch(go.GetComponent<RectTransform>());
            go.SetActive(true);
            return go.AddComponent<UpgradePanelUI>();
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

        public void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        void EnsureInitialized()
        {
            EnsureRowListParent();
            StyleExistingChrome();
            BindCloseButton();

            if (!rowsBuilt || rowListParent == null ||
                rowListParent.childCount != IdleUpgradeCatalog.Count)
            {
                BuildRows();
                rowsBuilt = true;
            }
            else
                LayoutRebuilder.ForceRebuildLayoutImmediate(rowListParent as RectTransform);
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
            if (panelRoot == null)
                return;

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
            if (header != null)
            {
                var title = header.Find("Title")?.GetComponent<Text>();
                if (title != null)
                    title.text = "Geliştirmeler";

                var subtitle = header.Find("Subtitle")?.GetComponent<Text>();
                if (subtitle != null)
                    subtitle.text = "Kalıcı kazanç ve seviye bonus güçlendirmeleri";
            }

            var scroll = window.Find("Scroll");
            if (scroll != null)
            {
                var scrollImg = scroll.GetComponent<Image>();
                if (scrollImg != null)
                    AutomationUIStyles.SetupImage(scrollImg, AutomationUIStyles.ScrollBg);
            }
        }

        void BuildRows()
        {
            if (rowListParent == null)
                return;

            for (var i = rowListParent.childCount - 1; i >= 0; i--)
                Destroy(rowListParent.GetChild(i).gameObject);

            var catalog = IdleUpgradeCatalog.Entries;
            for (var i = 0; i < catalog.Length; i++)
                CreateRowEntry(i);

            LayoutRebuilder.ForceRebuildLayoutImmediate(rowListParent as RectTransform);
        }

        UpgradeRowEntry ResolveRowPrefab()
        {
            if (rowPrefab != null)
                return rowPrefab;

#if UNITY_EDITOR
            rowPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<UpgradeRowEntry>(RowPrefabAssetPath);
            if (rowPrefab != null)
                return rowPrefab;
#endif
            rowPrefab = Resources.Load<UpgradeRowEntry>(RowPrefabResourcesPath);
            return rowPrefab;
        }

        void CreateRowEntry(int upgradeId)
        {
            var prefab = ResolveRowPrefab();
            if (prefab == null)
            {
                Debug.LogError(
                    "UpgradeRow prefab bulunamadı. Unity'de: Idle Game → Create Or Update Upgrade Row Prefab");
                return;
            }

            var row = Instantiate(prefab, rowListParent);
            row.name = "UpgradeRow_" + upgradeId;
            row.Initialize(upgradeId);
        }

        void RefreshAll()
        {
            if (rowListParent == null)
                return;

            for (var i = 0; i < rowListParent.childCount; i++)
                rowListParent.GetChild(i).GetComponent<UpgradeRowEntry>()?.Refresh();
        }

        void BuildPanelChrome()
        {
            var overlay = panelRoot.GetComponent<Image>();
            if (overlay == null)
                overlay = panelRoot.AddComponent<Image>();
            AutomationUIStyles.SetupImage(overlay, AutomationUIStyles.Overlay);
            AutomationUIStyles.Stretch(panelRoot.GetComponent<RectTransform>());

            var window = new GameObject("Window", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(panelRoot.transform, false);
            var windowRect = window.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.sizeDelta = new Vector2(680, 860);
            AutomationUIStyles.SetupImage(window.GetComponent<Image>(), AutomationUIStyles.WindowBg);

            var header = new GameObject("Header", typeof(RectTransform), typeof(Image));
            header.transform.SetParent(window.transform, false);
            var headerRect = header.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 1);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.pivot = new Vector2(0.5f, 1);
            headerRect.sizeDelta = new Vector2(0, 96);
            AutomationUIStyles.SetupImage(header.GetComponent<Image>(), AutomationUIStyles.HeaderBg);

            var title = AutomationUIStyles.CreateText(header.transform, "Title", 34, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.45f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = new Vector2(20, 0);
            titleRect.offsetMax = new Vector2(-60, -12);
            title.text = "Geliştirmeler";

            var subtitle = AutomationUIStyles.CreateText(header.transform, "Subtitle", 20, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            var subRect = subtitle.GetComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0, 0);
            subRect.anchorMax = new Vector2(1, 0.42f);
            subRect.offsetMin = new Vector2(20, 10);
            subRect.offsetMax = new Vector2(-60, 0);
            subtitle.text = "Kalıcı kazanç ve seviye bonus güçlendirmeleri";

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
            closeButton = closeGo.GetComponent<Button>();

            var contentRect = PanelListScroll.CreateScrollArea(window.transform);
            rowListParent = contentRect;
        }
    }
}
