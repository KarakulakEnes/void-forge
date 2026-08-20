using System.Collections.Generic;
using IdleGame.Army;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ChestAllRaritiesPopupUI : MonoBehaviour
    {
        public static ChestAllRaritiesPopupUI Instance { get; private set; }

        [SerializeField] Text titleLabel;
        [SerializeField] Text subtitleLabel;
        [SerializeField] Transform rowListParent;
        [SerializeField] Button closeButton;
        [SerializeField] RectTransform rowTemplate;

        readonly List<ChestRarityDisplayEntry> scratch = new();
        readonly List<ChestRarityRowView> rows = new();

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            AutomationUIStyles.EnsureAssets();
            WireFromHierarchy();
            gameObject.SetActive(false);

            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (closeButton != null)
                closeButton.onClick.RemoveListener(Hide);
        }

        public static void EnsureExists()
        {
            if (Instance != null)
                return;

            var canvas = GameObject.Find("IdleGameCanvas");
            if (canvas == null)
                return;

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            var popupRoot = root.Find("ChestAllRaritiesPopup");
            if (popupRoot == null)
            {
                var popupGo = new GameObject("ChestAllRaritiesPopup", typeof(RectTransform), typeof(ChestAllRaritiesPopupUI));
                popupGo.transform.SetParent(root, false);
                popupGo.transform.SetAsLastSibling();
                AutomationUIStyles.Stretch(popupGo.GetComponent<RectTransform>());
                popupRoot = popupGo.transform;
            }
            else if (popupRoot.GetComponent<ChestAllRaritiesPopupUI>() == null)
            {
                popupRoot.gameObject.AddComponent<ChestAllRaritiesPopupUI>();
            }

            Instance?.BuildNow();
        }

        public void BuildNow()
        {
            if (transform.Find("Window") != null)
            {
                WireFromHierarchy();
                return;
            }

            AutomationUIStyles.EnsureAssets();
            AutomationUIStyles.Stretch((RectTransform)transform);

            var overlay = GetComponent<Image>() ?? gameObject.AddComponent<Image>();
            AutomationUIStyles.SetupImage(overlay, AutomationUIStyles.Overlay);

            var window = new GameObject("Window", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            window.transform.SetParent(transform, false);
            var windowRect = window.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.sizeDelta = new Vector2(520f, 640f);
            AutomationUIStyles.SetupImage(window.GetComponent<Image>(), AutomationUIStyles.WindowBg);

            var vlg = window.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 20, 20);
            vlg.spacing = 10;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            titleLabel = AutomationUIStyles.CreateText(window.transform, "Title", 24, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            titleLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;
            titleLabel.text = "Tüm Nadirlikler";

            subtitleLabel = AutomationUIStyles.CreateText(window.transform, "Subtitle", 16, TextAnchor.MiddleCenter, AutomationUIStyles.Subtitle);
            subtitleLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            var scrollGo = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image), typeof(LayoutElement));
            scrollGo.transform.SetParent(window.transform, false);
            scrollGo.GetComponent<LayoutElement>().flexibleHeight = 1f;
            scrollGo.GetComponent<LayoutElement>().minHeight = 420f;
            AutomationUIStyles.SetupImage(scrollGo.GetComponent<Image>(), AutomationUIStyles.ScrollBg);

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(scrollGo.transform, false);
            var viewportRect = viewport.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(viewportRect);
            AutomationUIStyles.SetupImage(viewport.GetComponent<Image>(), Color.white);
            viewport.GetComponent<Mask>().showMaskGraphic = false;

            var content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            var contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(0f, 0f);

            var contentVlg = content.GetComponent<VerticalLayoutGroup>();
            contentVlg.spacing = 6;
            contentVlg.padding = new RectOffset(8, 8, 8, 8);
            contentVlg.childControlWidth = true;
            contentVlg.childControlHeight = true;
            contentVlg.childForceExpandWidth = true;
            contentVlg.childForceExpandHeight = false;

            var fitter = content.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.viewport = viewportRect;
            scroll.content = contentRect;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            rowListParent = content.transform;

            closeButton = CreateCloseButton(window.transform);
            WireFromHierarchy();
        }

        static Button CreateCloseButton(Transform parent)
        {
            var go = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = 48f;
            AutomationUIStyles.SetupImage(go.GetComponent<Image>(), AutomationUIStyles.CloseBtn);
            var button = AutomationUIStyles.SetupButton(go, AutomationUIStyles.CloseBtn, AutomationUIStyles.CloseBtn * 1.08f);
            var label = AutomationUIStyles.CreateText(go.transform, "Label", 20, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(label.GetComponent<RectTransform>());
            label.text = "Kapat";
            return button;
        }

        void WireFromHierarchy()
        {
            var window = transform.Find("Window");
            if (window == null)
                return;

            titleLabel ??= window.Find("Title")?.GetComponent<Text>();
            subtitleLabel ??= window.Find("Subtitle")?.GetComponent<Text>();
            rowListParent ??= window.Find("Scroll/Viewport/Content");
            closeButton ??= window.Find("CloseButton")?.GetComponent<Button>();
        }

        public void Show()
        {
            var chestLevel = ArmyEquipmentManager.Instance != null ? ArmyEquipmentManager.Instance.ChestLevel : 0;
            Refresh(chestLevel);
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        void Refresh(int chestLevel)
        {
            if (rowListParent == null)
                return;

            if (subtitleLabel != null)
                subtitleLabel.text = "Sandık seviyesi " + (chestLevel + 1) + " · aktif drop eşiği ≥ %0.1";

            ChestRarityDisplayUtility.GetAllEntries(chestLevel, scratch);
            EnsureRowCount(scratch.Count);

            for (var i = 0; i < scratch.Count; i++)
                rows[i].Apply(scratch[i]);
        }

        void EnsureRowCount(int count)
        {
            if (rows.Count == 0)
                AdoptExistingRows();

            var template = ChestRarityRowSpawner.ResolveTemplate(
                rowTemplate,
                rowListParent,
                rows);

            if (template == null)
                template = ChestRarityRowSpawner.FindPanelRowTemplate();

            while (rows.Count < count)
            {
                var rowGo = ChestRarityRowSpawner.CreateRow(rowListParent, template, "AllRarityRow_" + rows.Count);
                rows.Add(new ChestRarityRowView(rowGo));
            }

            for (var i = 0; i < rows.Count; i++)
                rows[i].Root.gameObject.SetActive(i < count);
        }

        void AdoptExistingRows()
        {
            rows.Clear();
            if (rowListParent == null)
                return;

            for (var i = 0; i < rowListParent.childCount; i++)
                rows.Add(new ChestRarityRowView(rowListParent.GetChild(i).gameObject));
        }
    }
}
