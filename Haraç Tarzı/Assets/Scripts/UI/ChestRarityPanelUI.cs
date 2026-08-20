using System.Collections.Generic;
using IdleGame.Army;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    /// <summary>
    /// Sandık sekmesinin sol nadirlik paneli — aktif drop oranları + tüm nadirlikler butonu.
    /// RectTransform ve satır görünümü Inspector'dan özelleştirilebilir; kod yalnızca veriyi günceller.
    /// </summary>
    public class ChestRarityPanelUI : MonoBehaviour
    {
        const float DefaultPanelWidth = 248f;

        [SerializeField] Text titleLabel;
        [SerializeField] Transform rowListParent;
        [SerializeField] Button allRaritiesButton;
        [SerializeField] Text allRaritiesButtonLabel;
        [SerializeField] RectTransform rowTemplate;
        [SerializeField] bool useDynamicAllRaritiesLabel;
        [SerializeField] string allRaritiesLabelFormat = "Tüm nadirlikler ({0}) >";

        readonly List<ChestRarityDisplayEntry> scratch = new();
        readonly List<ChestRarityRowView> rows = new();

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();
            WireFromHierarchy();
            EnsureAllRaritiesListener();
        }

        void OnDestroy()
        {
            RemoveAllRaritiesListener();
        }

        void OnAllRaritiesClicked()
        {
            ChestAllRaritiesPopupUI.EnsureExists();
            ChestAllRaritiesPopupUI.Instance?.Show();
        }

        public static float SidebarWidth
        {
            get
            {
                var panel = Object.FindAnyObjectByType<ChestRarityPanelUI>(FindObjectsInactive.Include);
                return panel != null ? panel.GetPanelWidth() : DefaultPanelWidth;
            }
        }

        public float GetPanelWidth()
        {
            var rect = (RectTransform)transform;
            var width = rect.rect.width;
            return width > 1f ? width : DefaultPanelWidth;
        }

        public void BuildNow()
        {
            AutomationUIStyles.EnsureAssets();

            if (transform.Find("Title") != null)
            {
                WireFromHierarchy();
                EnsureAllRaritiesListener();
                return;
            }

            ApplyDefaultPanelRect();

            var bg = GetComponent<Image>() ?? gameObject.AddComponent<Image>();
            AutomationUIStyles.SetupImage(bg, AutomationUIStyles.WindowBg);

            var vlg = GetComponent<VerticalLayoutGroup>() ?? gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 16, 14);
            vlg.spacing = 10;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            titleLabel = AutomationUIStyles.CreateText(transform, "Title", 16, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            titleLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
            titleLabel.text = "NADİRLİK ORANLARI";

            var listGo = new GameObject("RowList", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            listGo.transform.SetParent(transform, false);
            var listLe = listGo.GetComponent<LayoutElement>();
            listLe.flexibleHeight = 1f;
            listLe.minHeight = 120f;

            var listVlg = listGo.GetComponent<VerticalLayoutGroup>();
            listVlg.spacing = 8;
            listVlg.childAlignment = TextAnchor.UpperCenter;
            listVlg.childControlWidth = true;
            listVlg.childControlHeight = true;
            listVlg.childForceExpandWidth = true;
            listVlg.childForceExpandHeight = false;

            rowListParent = listGo.transform;

            allRaritiesButton = CreateFooterButton(transform, "AllRaritiesButton", out allRaritiesButtonLabel);
            if (allRaritiesButtonLabel != null)
                allRaritiesButtonLabel.text = string.Format(allRaritiesLabelFormat, ChestRarityDisplayUtility.TotalRarityCount);

            WireFromHierarchy();
            EnsureAllRaritiesListener();
        }

        void EnsureAllRaritiesListener()
        {
            if (allRaritiesButton == null)
                return;

            allRaritiesButton.onClick.RemoveListener(OnAllRaritiesClicked);
            allRaritiesButton.onClick.AddListener(OnAllRaritiesClicked);
        }

        void RemoveAllRaritiesListener()
        {
            if (allRaritiesButton != null)
                allRaritiesButton.onClick.RemoveListener(OnAllRaritiesClicked);
        }

        static Button CreateFooterButton(Transform parent, string name, out Text label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var le = go.GetComponent<LayoutElement>();
            le.preferredHeight = 44f;
            le.minHeight = 44f;

            var image = go.GetComponent<Image>();
            AutomationUIStyles.SetupImage(image, AutomationUIStyles.OpenBtn);
            var button = AutomationUIStyles.SetupButton(go, AutomationUIStyles.OpenBtn, AutomationUIStyles.OpenBtn * 1.08f);

            label = AutomationUIStyles.CreateText(go.transform, "Label", 15, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(label.GetComponent<RectTransform>());

            return button;
        }

        void ApplyDefaultPanelRect()
        {
            var rect = (RectTransform)transform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.sizeDelta = new Vector2(DefaultPanelWidth, 0f);
            rect.anchoredPosition = Vector2.zero;
        }

        void WireFromHierarchy()
        {
            titleLabel ??= transform.Find("Title")?.GetComponent<Text>();
            rowListParent ??= transform.Find("RowList");

            if (allRaritiesButton == null)
            {
                allRaritiesButton = transform.Find("AllRaritiesButton")?.GetComponent<Button>();
                allRaritiesButtonLabel = transform.Find("AllRaritiesButton/Label")?.GetComponent<Text>();
            }

            if (useDynamicAllRaritiesLabel)
                RefreshAllRaritiesButtonLabel();
        }

        void RefreshAllRaritiesButtonLabel()
        {
            if (allRaritiesButtonLabel == null || !useDynamicAllRaritiesLabel)
                return;

            var format = string.IsNullOrWhiteSpace(allRaritiesLabelFormat)
                ? "Tüm nadirlikler ({0}) >"
                : allRaritiesLabelFormat;

            allRaritiesButtonLabel.text = string.Format(format, ChestRarityDisplayUtility.TotalRarityCount);
        }

        public void Refresh(int chestLevel)
        {
            if (rowListParent == null)
                return;

            ChestRarityDisplayUtility.GetActiveEntries(chestLevel, scratch);
            EnsureRowCount(scratch.Count);

            for (var i = 0; i < scratch.Count; i++)
                rows[i].Apply(scratch[i]);
        }

        public RectTransform GetRowTemplate()
        {
            return ChestRarityRowSpawner.ResolveTemplate(rowTemplate, rowListParent, rows);
        }

        void EnsureRowCount(int count)
        {
            if (rows.Count == 0)
                AdoptExistingRows();

            var template = GetRowTemplate();

            while (rows.Count < count)
            {
                var rowGo = ChestRarityRowSpawner.CreateRow(rowListParent, template, "RarityRow_" + rows.Count);
                rows.Add(new ChestRarityRowView(rowGo));
            }

            for (var i = 0; i < rows.Count; i++)
                rows[i].Root.gameObject.SetActive(i < count);
        }

        void AdoptExistingRows()
        {
            rows.Clear();
            if (rowListParent == null || rowListParent.childCount == 0)
                return;

            rows.Add(new ChestRarityRowView(rowListParent.GetChild(0).gameObject));

            for (var i = rowListParent.childCount - 1; i >= 1; i--)
                Object.Destroy(rowListParent.GetChild(i).gameObject);
        }
    }
}
