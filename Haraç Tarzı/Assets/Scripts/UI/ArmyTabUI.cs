using System;
using IdleGame.Army;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ArmyTabUI : MonoBehaviour
    {
        [SerializeField] Transform cardGrid;
        [SerializeField] ArmySummaryPanelUI summaryPanel;
        [SerializeField] ArmyClassDetailUI classDetail;

        readonly ArmyClassCard[] cards = new ArmyClassCard[ArmyClassCatalog.ClassCount];

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();
            EnsureRosterManager();
            WireFromHierarchy();
            RefreshAll();
        }

        void OnEnable()
        {
            if (ArmyRosterManager.Instance != null)
                ArmyRosterManager.Instance.OnRosterChanged += RefreshAll;

            if (ArmyEquipmentManager.Instance != null)
                ArmyEquipmentManager.Instance.OnEquipmentChanged += RefreshAll;

            RefreshAll();
        }

        void OnDisable()
        {
            if (ArmyRosterManager.Instance != null)
                ArmyRosterManager.Instance.OnRosterChanged -= RefreshAll;

            if (ArmyEquipmentManager.Instance != null)
                ArmyEquipmentManager.Instance.OnEquipmentChanged -= RefreshAll;
        }

        /// <summary>Editor menüsünden eksik parçaları ekler; mevcut düzeni silmez.</summary>
        public void BuildNow()
        {
            CreateLayoutIfMissing();
            BuildCardsIfMissing();
            EnsureDetailOverlay(createIfMissing: true);
            WireFromHierarchy();
            RefreshAll();
        }

        void EnsureRosterManager()
        {
            if (ArmyRosterManager.Instance != null)
                return;

            var go = new GameObject("ArmyRosterManager");
            go.AddComponent<ArmyRosterManager>();
        }

        void WireFromHierarchy()
        {
            if (cardGrid == null)
                cardGrid = transform.Find("Body/LeftColumn/ClassGrid") ?? transform.Find("ClassGrid");

            if (summaryPanel == null)
                summaryPanel = GetComponentInChildren<ArmySummaryPanelUI>(true);

            if (classDetail == null)
                classDetail = GetComponentInChildren<ArmyClassDetailUI>(true);

            WireSummaryPanelIfNeeded();
            WireCards();
        }

        void WireSummaryPanelIfNeeded()
        {
            if (summaryPanel == null)
                return;

            var panelRoot = summaryPanel.transform;
            if (summaryPanel.powerValueText != null)
                return;

            summaryPanel.Configure(
                panelRoot.Find("PowerValue")?.GetComponent<Text>(),
                panelRoot.Find("Health/Value")?.GetComponent<Text>(),
                panelRoot.Find("Armor/Value")?.GetComponent<Text>(),
                panelRoot.Find("Dps/Value")?.GetComponent<Text>(),
                panelRoot.Find("CritChance/Value")?.GetComponent<Text>(),
                panelRoot.Find("CritDamage/Value")?.GetComponent<Text>(),
                panelRoot.Find("StatBonus/Value")?.GetComponent<Text>(),
                panelRoot.Find("HealChance/Value")?.GetComponent<Text>(),
                panelRoot.Find("HealAmount/Value")?.GetComponent<Text>());
        }

        void WireCards()
        {
            if (cardGrid == null)
                return;

            var found = cardGrid.GetComponentsInChildren<ArmyClassCard>(true);
            for (var i = 0; i < cards.Length; i++)
                cards[i] = null;

            foreach (var card in found)
            {
                var index = (int)card.ClassType;
                if (index < 0 || index >= cards.Length)
                    continue;

                cards[index] = card;
                card.BindClick(OnCardClicked);
            }
        }

        void CreateLayoutIfMissing()
        {
            if (transform.Find("Body") != null)
                return;

            var bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(transform, false);
            var bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(12f, 16f);
            bodyRect.offsetMax = new Vector2(-12f, -16f);

            var left = CreateColumn(bodyGo.transform, "LeftColumn", new Vector2(0f, 0f), new Vector2(0.58f, 1f));
            var right = CreateColumn(bodyGo.transform, "RightColumn", new Vector2(0.6f, 0f), new Vector2(1f, 1f));

            CreateClassGrid(left);
            CreateSummaryPanel(right);
        }

        void BuildCardsIfMissing()
        {
            if (cardGrid == null)
                return;

            if (cardGrid.GetComponentsInChildren<ArmyClassCard>(true).Length >= ArmyClassCatalog.ClassCount)
                return;

            for (var i = cardGrid.childCount - 1; i >= 0; i--)
                DestroyImmediateSafe(cardGrid.GetChild(i).gameObject);

            foreach (var info in ArmyClassCatalog.All)
                CreateCard(info);

            LayoutRebuilder.ForceRebuildLayoutImmediate(cardGrid as RectTransform);
        }

        void EnsureDetailOverlay(bool createIfMissing)
        {
            if (classDetail != null)
                return;

            var existing = transform.Find("ArmyClassDetail");
            if (existing != null)
            {
                classDetail = existing.GetComponent<ArmyClassDetailUI>();
                if (classDetail == null)
                    classDetail = existing.gameObject.AddComponent<ArmyClassDetailUI>();
                return;
            }

            if (!createIfMissing)
                return;

            var detailGo = new GameObject("ArmyClassDetail", typeof(RectTransform), typeof(Image));
            detailGo.transform.SetParent(transform, false);
            detailGo.transform.SetAsLastSibling();

            var detailRect = detailGo.GetComponent<RectTransform>();
            detailRect.anchorMin = Vector2.zero;
            detailRect.anchorMax = Vector2.one;
            detailRect.offsetMin = Vector2.zero;
            detailRect.offsetMax = Vector2.zero;

            classDetail = detailGo.AddComponent<ArmyClassDetailUI>();
            classDetail.BuildNow();
        }

        static Transform CreateColumn(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            var col = new GameObject(name, typeof(RectTransform));
            col.transform.SetParent(parent, false);
            var rect = col.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return col.transform;
        }

        void CreateClassGrid(Transform parent)
        {
            var gridGo = new GameObject("ClassGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridGo.transform.SetParent(parent, false);
            var gridRect = gridGo.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(gridRect);

            var grid = gridGo.GetComponent<GridLayoutGroup>();
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.spacing = new Vector2(12f, 12f);
            grid.padding = new RectOffset(4, 4, 4, 4);
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.cellSize = new Vector2(260f, 300f);

            cardGrid = gridGo.transform;
        }

        void CreateSummaryPanel(Transform parent)
        {
            var panelGo = new GameObject("ArmySummaryPanel", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            panelGo.transform.SetParent(parent, false);
            var panelRect = panelGo.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(panelRect);
            AutomationUIStyles.SetupImage(panelGo.GetComponent<Image>(), AutomationUIStyles.WindowBg);

            var vlg = panelGo.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 16, 16);
            vlg.spacing = 10;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var title = AutomationUIStyles.CreateText(panelGo.transform, "PanelTitle", 24, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;
            title.text = "Ordu gücü";

            var power = AutomationUIStyles.CreateText(panelGo.transform, "PowerValue", 40, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            power.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;

            var hint = AutomationUIStyles.CreateText(panelGo.transform, "Hint", 16, TextAnchor.MiddleCenter, AutomationUIStyles.Subtitle);
            hint.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;
            hint.text = "Tüm sınıfların katkıları toplanır";

            CreateSummaryStatRow(panelGo.transform, "Health", "Toplam can");
            CreateSummaryStatRow(panelGo.transform, "Armor", "Toplam zırh");
            CreateSummaryStatRow(panelGo.transform, "Dps", "Toplam DPS");
            CreateSummaryStatRow(panelGo.transform, "CritChance", "Kritik şans");
            CreateSummaryStatRow(panelGo.transform, "CritDamage", "Kritik hasar");
            CreateSummaryStatRow(panelGo.transform, "StatBonus", "Stat bonusu");
            CreateSummaryStatRow(panelGo.transform, "HealChance", "İyileştirme şansı");
            CreateSummaryStatRow(panelGo.transform, "HealAmount", "İyileştirme miktarı");

            summaryPanel = panelGo.AddComponent<ArmySummaryPanelUI>();
            summaryPanel.Configure(
                power,
                panelGo.transform.Find("Health/Value")?.GetComponent<Text>(),
                panelGo.transform.Find("Armor/Value")?.GetComponent<Text>(),
                panelGo.transform.Find("Dps/Value")?.GetComponent<Text>(),
                panelGo.transform.Find("CritChance/Value")?.GetComponent<Text>(),
                panelGo.transform.Find("CritDamage/Value")?.GetComponent<Text>(),
                panelGo.transform.Find("StatBonus/Value")?.GetComponent<Text>(),
                panelGo.transform.Find("HealChance/Value")?.GetComponent<Text>(),
                panelGo.transform.Find("HealAmount/Value")?.GetComponent<Text>());
        }

        void CreateSummaryStatRow(Transform parent, string name, string label)
        {
            var row = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            row.GetComponent<LayoutElement>().preferredHeight = 38f;
            AutomationUIStyles.SetupImage(row.GetComponent<Image>(), AutomationUIStyles.CardBg);

            var h = row.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(12, 12, 6, 6);
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;

            var labelText = AutomationUIStyles.CreateText(row.transform, "Label", 17, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            labelText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            labelText.text = label;

            AutomationUIStyles.CreateText(row.transform, "Value", 18, TextAnchor.MiddleRight, Color.white, FontStyle.Bold)
                .gameObject.AddComponent<LayoutElement>().minWidth = 90f;
        }

        ArmyClassCard CreateCard(ArmyClassInfo info)
        {
            var card = new GameObject("Card_" + info.type, typeof(RectTransform), typeof(Image), typeof(Button));
            card.transform.SetParent(cardGrid, false);

            var cardBg = card.GetComponent<Image>();
            AutomationUIStyles.SetupImage(cardBg, AutomationUIStyles.CardBg);
            AutomationUIStyles.SetupButton(card, AutomationUIStyles.CardBg, AutomationUIStyles.CardBorder);

            var border = new GameObject("Border", typeof(RectTransform), typeof(Image));
            border.transform.SetParent(card.transform, false);
            border.transform.SetAsFirstSibling();
            var borderRect = border.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(borderRect);
            borderRect.offsetMin = new Vector2(2f, 2f);
            borderRect.offsetMax = new Vector2(-2f, -2f);
            AutomationUIStyles.SetupImage(border.GetComponent<Image>(), AutomationUIStyles.CardBorder);

            var layout = card.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.spacing = 6;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var portrait = new GameObject("Portrait", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            portrait.transform.SetParent(card.transform, false);
            var portraitLe = portrait.GetComponent<LayoutElement>();
            portraitLe.flexibleHeight = 1f;
            portraitLe.minHeight = 150f;
            var portraitBg = portrait.GetComponent<Image>();
            AutomationUIStyles.SetupImage(portraitBg, info.portraitColor);

            var icon = AutomationUIStyles.CreateText(portrait.transform, "Icon", 72, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(icon.GetComponent<RectTransform>());

            var accent = new GameObject("Accent", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            accent.transform.SetParent(card.transform, false);
            accent.GetComponent<LayoutElement>().preferredHeight = 3f;
            var accentImg = accent.GetComponent<Image>();
            AutomationUIStyles.SetupImage(accentImg, info.accentColor);

            var name = AutomationUIStyles.CreateText(card.transform, "Name", 24, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            name.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f;

            var summary = AutomationUIStyles.CreateText(card.transform, "Summary", 15, TextAnchor.MiddleCenter, AutomationUIStyles.Subtitle);
            summary.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;

            var tapHint = AutomationUIStyles.CreateText(card.transform, "TapHint", 14, TextAnchor.MiddleCenter, AutomationUIStyles.Gold);
            tapHint.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
            tapHint.text = "Detay için dokun";

            var cardComponent = card.AddComponent<ArmyClassCard>();
            cardComponent.Setup(info, cardBg, portraitBg, accentImg, icon, name, summary, card.GetComponent<Button>(), OnCardClicked);
            return cardComponent;
        }

        void OnCardClicked(ArmyClassType type)
        {
            if (classDetail == null)
                EnsureDetailOverlay(createIfMissing: false);

            classDetail?.Show(type);
        }

        void RefreshAll()
        {
            for (var i = 0; i < cards.Length; i++)
                cards[i]?.Refresh();

            summaryPanel?.Refresh();
        }

        static void DestroyImmediateSafe(GameObject go)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                UnityEngine.Object.DestroyImmediate(go);
            else
#endif
                UnityEngine.Object.Destroy(go);
        }
    }
}
