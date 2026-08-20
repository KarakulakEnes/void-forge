using IdleGame.Army;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ArmyClassDetailUI : MonoBehaviour
    {
        const float WindowWidth = 720f;
        const float WindowHeight = 780f;

        [SerializeField] Button closeButton;
        [SerializeField] Image portraitBackground;
        [SerializeField] Text iconLabel;
        [SerializeField] Text nameLabel;
        [SerializeField] Text levelLabel;
        [SerializeField] Text roleLabel;
        [SerializeField] Transform statListParent;
        [SerializeField] Button upgradeButton;
        [SerializeField] Text upgradeButtonLabel;
        [SerializeField] Image upgradeButtonImage;
        [SerializeField] Transform equipmentListParent;

        readonly ArmyEquipmentRowUI[] equipmentRows = new ArmyEquipmentRowUI[ItemSlotTypeExtensions.Count];

        ArmyClassType currentType;

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();
            WireFromHierarchy();

            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);

            gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(Hide);
        }

        void OnEnable()
        {
            if (ArmyRosterManager.Instance != null)
                ArmyRosterManager.Instance.OnRosterChanged += OnRosterChanged;
            if (ArmyEquipmentManager.Instance != null)
                ArmyEquipmentManager.Instance.OnEquipmentChanged += OnEquipmentChanged;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged += OnMoneyChanged;
            ArmyUpgradeBatchSettings.OnChanged += OnUpgradeBatchChanged;
        }

        void OnDisable()
        {
            if (ArmyRosterManager.Instance != null)
                ArmyRosterManager.Instance.OnRosterChanged -= OnRosterChanged;
            if (ArmyEquipmentManager.Instance != null)
                ArmyEquipmentManager.Instance.OnEquipmentChanged -= OnEquipmentChanged;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged -= OnMoneyChanged;
            ArmyUpgradeBatchSettings.OnChanged -= OnUpgradeBatchChanged;
        }

        void OnUpgradeBatchChanged()
        {
            if (!isActiveAndEnabled)
                return;

            RefreshUpgradeButton(currentType);
            RefreshEquipmentRows(currentType);
        }

        void OnMoneyChanged(double _)
        {
            if (!isActiveAndEnabled)
                return;

            RefreshUpgradeButton(currentType);
            RefreshEquipmentRows(currentType);
        }

        void OnRosterChanged()
        {
            if (isActiveAndEnabled)
                Refresh(currentType);
        }

        void OnEquipmentChanged()
        {
            if (!isActiveAndEnabled)
                return;

            Refresh(currentType);
        }

        public void Show(ArmyClassType type)
        {
            EnsureEquipmentManager();
            EnsurePopupStructure();
            EnsureSideBySideBodyLayout();
            EnsureUpgradeMultiplierBar();
            EnsureEquipmentSection();
            WireFromHierarchy();
            currentType = type;
            gameObject.SetActive(true);
            Refresh(type);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        /// <summary>Editor: Window yoksa ekler. Mevcut RectTransform'a dokunmaz (küçük/bozuk layout hariç).</summary>
        public void BuildNow()
        {
            EnsurePopupStructure();
            EnsureSideBySideBodyLayout();
            EnsureEquipmentSection();
        }

        void EnsurePopupStructure()
        {
            var rect = (RectTransform)transform;
            var windowMissing = transform.Find("Window") == null;

            if (windowMissing || IsTinyCenteredLayout(rect))
                ApplyFullscreenAnchors(rect);

            EnsureOverlayImage();

            if (windowMissing)
                BuildWindow();

            EnsureSideBySideBodyLayout();
            EnsureUpgradeMultiplierBar();
            EnsureUpgradeFooter();
            WireFromHierarchy();

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(Hide);
                closeButton.onClick.AddListener(Hide);
            }
        }

        static bool IsTinyCenteredLayout(RectTransform rect)
        {
            if (rect.anchorMin != rect.anchorMax)
                return false;

            return rect.sizeDelta.x < 200f && rect.sizeDelta.y < 200f;
        }

        static void ApplyFullscreenAnchors(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        void EnsureOverlayImage()
        {
            var overlay = GetComponent<Image>();
            if (overlay == null)
                overlay = gameObject.AddComponent<Image>();

            AutomationUIStyles.SetupImage(overlay, AutomationUIStyles.Overlay);
            overlay.raycastTarget = true;
        }

        void WireFromHierarchy()
        {
            var window = transform.Find("Window");
            if (window == null)
                return;

            portraitBackground = window.Find("Header/Portrait")?.GetComponent<Image>();
            iconLabel = window.Find("Header/Portrait/Icon")?.GetComponent<Text>();
            nameLabel = window.Find("Header/Name")?.GetComponent<Text>();
            levelLabel = window.Find("Header/Level")?.GetComponent<Text>();
            roleLabel = window.Find("Header/Role")?.GetComponent<Text>();
            closeButton = window.Find("Header/CloseButton")?.GetComponent<Button>();
            var statsList = window.Find("Body/MainColumn/StatsList");
            statListParent = statsList != null ? statsList : window.Find("Body/MainColumn");
            if (statListParent == null)
                statListParent = window.Find("Body");

            upgradeButton = window.Find("Body/MainColumn/UpgradeFooter/UpgradeButton")?.GetComponent<Button>();
            upgradeButtonLabel = window.Find("Body/MainColumn/UpgradeFooter/UpgradeButton/Label")?.GetComponent<Text>();
            upgradeButtonImage = upgradeButton != null ? upgradeButton.GetComponent<Image>() : null;

            WireEquipmentRows();

            if (upgradeButton != null)
            {
                upgradeButton.onClick.RemoveListener(OnUpgradeClicked);
                upgradeButton.onClick.AddListener(OnUpgradeClicked);
            }
        }

        void OnUpgradeClicked()
        {
            var mult = ArmyUpgradeBatchSettings.Multiplier;
            if (ArmyRosterManager.Instance != null && ArmyRosterManager.Instance.TryUpgradeClass(currentType, mult))
                Refresh(currentType);
        }

        void Refresh(ArmyClassType type)
        {
            WireFromHierarchy();

            var info = ArmyClassCatalog.Get(type);
            var level = ArmyRosterManager.Instance != null
                ? ArmyRosterManager.Instance.GetClassLevel(type)
                : 1;
            var baseStats = ArmyClassStatsDatabase.GetBaseStats(type, level);
            var equipStats = ArmyEquipmentManager.Instance != null
                ? ArmyEquipmentManager.Instance.GetEquipmentStats(type)
                : default;
            var totalStats = baseStats + equipStats;

            if (portraitBackground != null)
                AutomationUIStyles.SetupImage(portraitBackground, info.portraitColor);

            if (iconLabel != null)
                iconLabel.text = info.iconGlyph;

            if (nameLabel != null)
                nameLabel.text = info.displayName;

            if (levelLabel != null)
                levelLabel.text = "Sv " + level;

            if (roleLabel != null)
                roleLabel.text = info.roleLabel;

            var statsTitle = transform.Find("Window/Body/MainColumn/StatsTitle")?.GetComponent<Text>();
            if (statsTitle != null)
                statsTitle.text = "Toplam statlar";

            RefreshStatRows(type, totalStats, equipStats);
            RefreshEquipmentRows(type);
            RefreshUpgradeButton(type);
        }

        void EnsureEquipmentManager()
        {
            if (ArmyEquipmentManager.Instance != null)
                return;

            var go = new GameObject("ArmyEquipmentManager");
            go.AddComponent<ArmyEquipmentManager>();
        }

        void RefreshEquipmentRows(ArmyClassType type)
        {
            EnsureEquipmentRowsPopulated();

            if (equipmentListParent != null)
                NormalizeEquipmentRows(equipmentListParent);

            for (var i = 0; i < equipmentRows.Length; i++)
            {
                if (equipmentRows[i] == null)
                    continue;

                equipmentRows[i].SetSlot(type, (ItemSlotType)i);
            }

            if (equipmentListParent is RectTransform listRect)
                LayoutRebuilder.ForceRebuildLayoutImmediate(listRect);
        }

        void RefreshUpgradeButton(ArmyClassType type)
        {
            if (upgradeButton == null)
                return;

            var roster = ArmyRosterManager.Instance;
            if (roster == null)
            {
                upgradeButton.interactable = false;
                return;
            }

            if (roster.IsMaxLevel(type))
            {
                if (upgradeButtonLabel != null)
                    upgradeButtonLabel.text = "Maksimum seviye";
                upgradeButton.interactable = false;
                if (upgradeButtonImage != null)
                    upgradeButtonImage.color = AutomationUIStyles.BuyOwned;
                return;
            }

            var mult = ArmyUpgradeBatchSettings.Multiplier;
            var canAfford = roster.CanAffordUpgrade(type, mult);
            if (upgradeButtonLabel != null)
            {
                var costText = NumberFormatUtility.Format(roster.GetUpgradeCost(type, mult));
                upgradeButtonLabel.text = mult > 1
                    ? "Yükselt x" + mult + " · " + costText
                    : "Yükselt · " + costText;
            }

            upgradeButton.interactable = canAfford;
            if (upgradeButtonImage != null)
                upgradeButtonImage.color = canAfford ? AutomationUIStyles.BuyReady : AutomationUIStyles.BuyLocked;
        }

        void EnsureSideBySideBodyLayout()
        {
            var window = transform.Find("Window") as RectTransform;
            var body = window != null ? window.Find("Body") : null;
            if (body == null)
                return;

            if (body.Find("MainColumn") == null || body.Find("EquipmentColumn") == null)
            {
                MigrateBodyToSideLayout(body);
            }
            else
            {
                SetupBodyHorizontalLayout(body);
            }

            RelocateEquipmentUnderColumn(body);
            ApplyBalancedColumnLayout(body);
            ApplyWindowSize(window);
            WireEquipmentRows();

            if (body is RectTransform bodyRect)
                LayoutRebuilder.ForceRebuildLayoutImmediate(bodyRect);
        }

        void WireEquipmentRows()
        {
            var list = FindEquipmentListTransform();
            if (list == null)
                return;

            equipmentListParent = list;
            var found = list.GetComponentsInChildren<ArmyEquipmentRowUI>(true);
            for (var i = 0; i < equipmentRows.Length; i++)
                equipmentRows[i] = null;

            for (var i = 0; i < found.Length && i < equipmentRows.Length; i++)
            {
                found[i].WireFromHierarchy();
                equipmentRows[i] = found[i];
            }
        }

        Transform FindEquipmentListTransform()
        {
            return transform.Find("Window/Body/EquipmentColumn/EquipmentList")
                   ?? transform.Find("Window/Body/EquipmentList");
        }

        void MigrateBodyToSideLayout(Transform body)
        {
            var mainCol = CreateLayoutColumn(body, "MainColumn", flexibleWidth: 1f, preferredWidth: 0f);
            var equipCol = CreateLayoutColumn(body, "EquipmentColumn", flexibleWidth: 1f, preferredWidth: 0f);

            var children = new Transform[body.childCount];
            for (var i = 0; i < children.Length; i++)
                children[i] = body.GetChild(i);

            foreach (var child in children)
            {
                if (child == mainCol || child == equipCol)
                    continue;

                if (child.name is "EquipmentTitle" or "EquipmentList")
                    child.SetParent(equipCol, false);
                else if (child.name is "StatsTitle" or "UpgradeFooter")
                    child.SetParent(mainCol, false);
                else if (child.GetComponent<ArmyStatRowUI>() != null)
                    child.SetParent(EnsureStatsList(mainCol), false);
                else
                    child.SetParent(mainCol, false);
            }

            SetupBodyHorizontalLayout(body);
        }

        static void SetupBodyHorizontalLayout(Transform body)
        {
            if (body == null)
                return;

            var go = body.gameObject;
            if (go == null)
                return;

            if (go.GetComponent<RectTransform>() == null)
                go.AddComponent<RectTransform>();

            RemoveLayoutGroupImmediate<VerticalLayoutGroup>(go);

            var hlg = go.GetComponent<HorizontalLayoutGroup>();
            if (hlg == null)
                hlg = go.AddComponent<HorizontalLayoutGroup>();

            if (hlg == null)
            {
                Debug.LogWarning("ArmyClassDetailUI: Body üzerine HorizontalLayoutGroup eklenemedi.");
                return;
            }

            hlg.spacing = 12;
            hlg.padding = new RectOffset(8, 8, 8, 8);
            hlg.childAlignment = TextAnchor.UpperLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
        }

        static void RemoveLayoutGroupImmediate<T>(GameObject go) where T : Behaviour
        {
            var group = go.GetComponent<T>();
            while (group != null)
            {
                Object.DestroyImmediate(group);
                group = go.GetComponent<T>();
            }
        }

        static Transform CreateLayoutColumn(Transform body, string name, float flexibleWidth, float preferredWidth)
        {
            var existing = body.Find(name);
            if (existing != null)
                return existing;

            var col = new GameObject(name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            col.transform.SetParent(body, false);

            var layout = col.GetComponent<LayoutElement>();
            layout.flexibleWidth = flexibleWidth;
            layout.flexibleHeight = 1f;
            if (preferredWidth > 0f)
                layout.preferredWidth = preferredWidth;

            var vlg = col.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 6;
            vlg.padding = new RectOffset(0, 0, 0, 0);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            return col.transform;
        }

        static Transform EnsureStatsList(Transform mainColumn)
        {
            var existing = mainColumn.Find("StatsList");
            if (existing != null)
                return existing;

            var statsList = new GameObject("StatsList", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            statsList.transform.SetParent(mainColumn, false);
            statsList.transform.SetSiblingIndex(1);

            var layout = statsList.GetComponent<LayoutElement>();
            layout.flexibleHeight = 1f;
            layout.flexibleWidth = 1f;
            layout.minHeight = 120f;

            var vlg = statsList.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 6;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            return statsList.transform;
        }

        static Transform GetEquipmentColumn(Transform body) =>
            body.Find("EquipmentColumn") ?? CreateLayoutColumn(body, "EquipmentColumn", 1f, 0f);

        static Transform GetMainColumn(Transform body) =>
            body.Find("MainColumn") ?? CreateLayoutColumn(body, "MainColumn", 1f, 0f);

        static void ApplyBalancedColumnLayout(Transform body)
        {
            var mainCol = body.Find("MainColumn");
            var equipCol = body.Find("EquipmentColumn");
            if (mainCol == null || equipCol == null)
                return;

            ConfigureColumnWidths(body);
            NormalizeListContainer(mainCol.Find("StatsList"));
            NormalizeListContainer(equipCol.Find("EquipmentList"));
            NormalizeEquipmentRows(equipCol.Find("EquipmentList"));
        }

        static void ConfigureColumn(Transform column, float flexibleWidth)
        {
            var layout = column.GetComponent<LayoutElement>();
            if (layout == null)
                layout = column.gameObject.AddComponent<LayoutElement>();

            layout.flexibleWidth = flexibleWidth;
            layout.flexibleHeight = 1f;
            layout.preferredWidth = -1f;
            layout.minWidth = 0f;
        }

        static void ConfigureColumnWidths(Transform body)
        {
            var mainCol = body.Find("MainColumn");
            var equipCol = body.Find("EquipmentColumn");
            if (mainCol != null)
                ConfigureColumn(mainCol, 1.05f);
            if (equipCol != null)
                ConfigureColumn(equipCol, 0.95f);
        }

        static void NormalizeListContainer(Transform list)
        {
            if (list == null)
                return;

            if (list is RectTransform rect)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = Vector2.zero;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }

            var layout = list.GetComponent<LayoutElement>();
            if (layout == null)
                layout = list.gameObject.AddComponent<LayoutElement>();

            layout.flexibleWidth = 1f;
            layout.flexibleHeight = 1f;
            layout.preferredWidth = -1f;
            layout.preferredHeight = -1f;
            layout.minWidth = 0f;
            layout.minHeight = 0f;
        }

        static void NormalizeEquipmentRows(Transform equipmentList)
        {
            if (equipmentList == null)
                return;

            foreach (var rowUi in equipmentList.GetComponentsInChildren<ArmyEquipmentRowUI>(true))
            {
                rowUi.SetCompact(true);
                rowUi.EnsureRowStructure();
                rowUi.NormalizeRowLayout();
            }
        }

        static void ApplyWindowSize(RectTransform window)
        {
            if (window == null)
                return;

            window.sizeDelta = new Vector2(WindowWidth, WindowHeight);
        }

        void RelocateEquipmentUnderColumn(Transform body)
        {
            var equipCol = body.Find("EquipmentColumn");
            if (equipCol == null)
                return;

            var list = body.Find("EquipmentList");
            if (list != null && list.parent != equipCol)
                list.SetParent(equipCol, false);

            if (equipCol.Find("EquipmentTitle") == null)
            {
                var equipTitle = AutomationUIStyles.CreateText(equipCol, "EquipmentTitle", 22, TextAnchor.MiddleLeft, AutomationUIStyles.Gold, FontStyle.Bold);
                equipTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
                equipTitle.text = "Ekipman";
                equipTitle.transform.SetAsFirstSibling();
            }
        }

        void EnsureEquipmentSection()
        {
            var body = transform.Find("Window/Body");
            if (body == null)
                return;

            var equipCol = GetEquipmentColumn(body);
            RelocateEquipmentUnderColumn(body);

            var list = FindEquipmentListTransform();
            if (list == null)
            {
                var equipListGo = new GameObject("EquipmentList", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
                equipListGo.transform.SetParent(equipCol, false);
                list = equipListGo.transform;
                var equipLayout = equipListGo.GetComponent<LayoutElement>();
                equipLayout.flexibleHeight = 1f;
                equipLayout.flexibleWidth = 1f;

                var equipVlg = equipListGo.GetComponent<VerticalLayoutGroup>();
                equipVlg.spacing = 4;
                equipVlg.childControlWidth = true;
                equipVlg.childControlHeight = true;
                equipVlg.childForceExpandWidth = true;
                equipVlg.childForceExpandHeight = false;
                equipVlg.childAlignment = TextAnchor.UpperCenter;
            }

            equipmentListParent = list;
            EnsureEquipmentRowsPopulated();
            WireEquipmentRows();
        }

        void EnsureEquipmentRowsPopulated()
        {
            if (equipmentListParent == null)
                return;

            var existing = equipmentListParent.GetComponentsInChildren<ArmyEquipmentRowUI>(true);
            for (var i = 0; i < ItemSlotTypeExtensions.Count; i++)
            {
                if (i < existing.Length)
                {
                    existing[i].WireFromHierarchy();
                    equipmentRows[i] = existing[i];
                    continue;
                }

                equipmentRows[i] = CreateEquipmentRow(equipmentListParent, compact: true);
            }
        }

        /// <summary>Editor menüsü: çarpan çubuğunu Window altına yazar (Hierarchy'de kalır).</summary>
        public void SetupUpgradeMultiplierBarInHierarchy()
        {
            EnsureUpgradeMultiplierBar();
        }

        void EnsureUpgradeMultiplierBar()
        {
            var window = transform.Find("Window");
            if (window == null)
                return;

            var bar = window.Find("UpgradeMultiplierBar");
            var misplaced = window.Find("Body/UpgradeMultiplierBar");
            if (bar == null && misplaced != null)
                bar = misplaced;

            if (bar == null)
            {
                var barGo = new GameObject("UpgradeMultiplierBar", typeof(RectTransform), typeof(LayoutElement));
                barGo.transform.SetParent(window, false);
                var header = window.Find("Header");
                barGo.transform.SetSiblingIndex(header != null ? header.GetSiblingIndex() + 1 : 0);
                bar = barGo.transform;
                barGo.AddComponent<ArmyUpgradeMultiplierBarUI>();
            }
            else if (bar.parent != window)
            {
                bar.SetParent(window, false);
                var header = window.Find("Header");
                bar.SetSiblingIndex(header != null ? header.GetSiblingIndex() + 1 : 0);
            }
            else if (bar.GetComponent<ArmyUpgradeMultiplierBarUI>() == null)
            {
                bar.gameObject.AddComponent<ArmyUpgradeMultiplierBarUI>();
            }

            ApplyUpgradeMultiplierBarLayout(bar as RectTransform, window);
            bar.GetComponent<ArmyUpgradeMultiplierBarUI>()?.EnsureBuilt();
        }

        static void ApplyUpgradeMultiplierBarLayout(RectTransform bar, Transform window)
        {
            if (bar == null || window == null)
                return;

            const float barHeight = 48f;
            const float gap = 6f;
            var headerHeight = 220f;
            if (window.Find("Header") is RectTransform headerRect && headerRect.sizeDelta.y > 1f)
                headerHeight = headerRect.sizeDelta.y;

            bar.anchorMin = new Vector2(0f, 1f);
            bar.anchorMax = new Vector2(1f, 1f);
            bar.pivot = new Vector2(0.5f, 1f);
            bar.anchoredPosition = new Vector2(0f, -headerHeight - gap);
            bar.sizeDelta = new Vector2(-32f, barHeight);

            var le = bar.GetComponent<LayoutElement>() ?? bar.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = barHeight;
            le.minHeight = barHeight;

            if (window.Find("Body") is RectTransform bodyRect)
                bodyRect.offsetMax = new Vector2(bodyRect.offsetMax.x, -(headerHeight + barHeight + gap * 2f));
        }

        void EnsureUpgradeFooter()
        {
            var body = transform.Find("Window/Body");
            if (body == null)
                return;

            var mainCol = GetMainColumn(body);
            if (mainCol.Find("UpgradeFooter") != null)
                return;

            var footer = new GameObject("UpgradeFooter", typeof(RectTransform), typeof(LayoutElement));
            footer.transform.SetParent(mainCol, false);
            footer.transform.SetAsLastSibling();
            footer.GetComponent<LayoutElement>().preferredHeight = 64f;
            footer.GetComponent<LayoutElement>().minHeight = 64f;

            var btnGo = new GameObject("UpgradeButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnGo.transform.SetParent(footer.transform, false);
            var btnRect = btnGo.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(btnRect);
            btnRect.offsetMin = new Vector2(4f, 4f);
            btnRect.offsetMax = new Vector2(-4f, -4f);

            upgradeButtonImage = btnGo.GetComponent<Image>();
            AutomationUIStyles.SetupImage(upgradeButtonImage, AutomationUIStyles.BuyReady);
            upgradeButton = AutomationUIStyles.SetupButton(btnGo, AutomationUIStyles.BuyReady, AutomationUIStyles.BuyReady * 1.1f);

            upgradeButtonLabel = AutomationUIStyles.CreateText(btnGo.transform, "Label", 22, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(upgradeButtonLabel.GetComponent<RectTransform>());
            upgradeButton.onClick.AddListener(OnUpgradeClicked);
        }

        void RefreshStatRows(ArmyClassType type, ArmyCombatStats total, ArmyCombatStats equipBonus)
        {
            EnsureStatRows();
            if (statListParent == null)
                return;

            var rows = statListParent.GetComponentsInChildren<ArmyStatRowUI>(false);
            var index = 0;

            if (type == ArmyClassType.Tank || type == ArmyClassType.Archer || type == ArmyClassType.Assassin)
            {
                SetRow(rows, index++, "Can", FormatStatWithBonus(total.health, equipBonus.health));
                SetRow(rows, index++, "Zırh", FormatStatWithBonus(total.armor, equipBonus.armor));
                SetRow(rows, index++, "DPS", FormatStatWithBonus(total.dps, equipBonus.dps));
            }

            if (type == ArmyClassType.Assassin)
            {
                SetRow(rows, index++, "Kritik şans", FormatPercentWithBonus(total.critChance, equipBonus.critChance));
                SetRow(rows, index++, "Kritik hasar", FormatSignedPercentWithBonus(total.critDamageBonus, equipBonus.critDamageBonus));
            }

            if (type == ArmyClassType.Support)
            {
                SetRow(rows, index++, "Ordu bonusu (Can/Zırh/DPS)", FormatSignedPercentWithBonus(total.statBonusPercent, equipBonus.statBonusPercent));
                SetRow(rows, index++, "İyileştirme şansı", FormatPercentWithBonus(total.healChance, equipBonus.healChance));
                SetRow(rows, index++, "İyileştirme miktarı", FormatStatWithBonus(total.healAmount, equipBonus.healAmount));
            }

            for (var i = index; i < rows.Length; i++)
                rows[i].gameObject.SetActive(false);
        }

        static string FormatStatWithBonus(double total, double bonus)
        {
            var text = ArmyStatsFormatter.FormatValue(total);
            return bonus > 0.01d ? text + " (+" + ArmyStatsFormatter.FormatValue(bonus) + ")" : text;
        }

        static string FormatPercentWithBonus(float total, float bonus)
        {
            var text = ArmyStatsFormatter.FormatPercent(total);
            return bonus > 0.0001f ? text + " (+" + ArmyStatsFormatter.FormatPercent(bonus) + ")" : text;
        }

        static string FormatSignedPercentWithBonus(float total, float bonus)
        {
            var text = ArmyStatsFormatter.FormatSignedPercent(total);
            return bonus > 0.0001f ? text + " (+" + ArmyStatsFormatter.FormatPercent(bonus) + ")" : text;
        }

        void EnsureStatRows()
        {
            if (statListParent == null)
            {
                var statsList = transform.Find("Window/Body/MainColumn/StatsList")
                              ?? transform.Find("Window/Body/MainColumn");
                if (statsList != null)
                    statListParent = statsList;
            }

            if (statListParent == null)
                return;

            var rows = statListParent.GetComponentsInChildren<ArmyStatRowUI>(false);
            const int requiredRows = 8;
            for (var i = rows.Length; i < requiredRows; i++)
                CreateStatRow(statListParent);
        }

        static void SetRow(ArmyStatRowUI[] rows, int index, string label, string value)
        {
            if (index >= rows.Length)
                return;

            rows[index].gameObject.SetActive(true);
            rows[index].Set(label, value);
        }

        void BuildWindow()
        {
            var window = new GameObject("Window", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(transform, false);
            var windowRect = window.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.pivot = new Vector2(0.5f, 0.5f);
            windowRect.sizeDelta = new Vector2(WindowWidth, WindowHeight);
            windowRect.anchoredPosition = Vector2.zero;
            AutomationUIStyles.SetupImage(window.GetComponent<Image>(), AutomationUIStyles.WindowBg);

            var header = new GameObject("Header", typeof(RectTransform), typeof(Image));
            header.transform.SetParent(window.transform, false);
            var headerRect = header.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 1);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.pivot = new Vector2(0.5f, 1);
            headerRect.sizeDelta = new Vector2(0, 220);
            AutomationUIStyles.SetupImage(header.GetComponent<Image>(), AutomationUIStyles.HeaderBg);

            var portrait = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
            portrait.transform.SetParent(header.transform, false);
            var portraitRect = portrait.GetComponent<RectTransform>();
            portraitRect.anchorMin = new Vector2(0.5f, 0.4f);
            portraitRect.anchorMax = new Vector2(0.5f, 0.4f);
            portraitRect.sizeDelta = new Vector2(140, 140);
            portraitBackground = portrait.GetComponent<Image>();

            iconLabel = AutomationUIStyles.CreateText(portrait.transform, "Icon", 64, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(iconLabel.GetComponent<RectTransform>());

            nameLabel = AutomationUIStyles.CreateText(header.transform, "Name", 32, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            var nameRect = nameLabel.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0.1f);
            nameRect.anchorMax = new Vector2(1, 0.28f);
            nameRect.offsetMin = new Vector2(16, 0);
            nameRect.offsetMax = new Vector2(-72, 0);

            levelLabel = AutomationUIStyles.CreateText(header.transform, "Level", 22, TextAnchor.MiddleRight, AutomationUIStyles.Gold, FontStyle.Bold);
            var levelRect = levelLabel.GetComponent<RectTransform>();
            levelRect.anchorMin = new Vector2(1, 0.1f);
            levelRect.anchorMax = new Vector2(1, 0.28f);
            levelRect.pivot = new Vector2(1, 0.5f);
            levelRect.sizeDelta = new Vector2(120, 36);
            levelRect.anchoredPosition = new Vector2(-56, 0);

            roleLabel = AutomationUIStyles.CreateText(header.transform, "Role", 18, TextAnchor.MiddleCenter, AutomationUIStyles.Subtitle);
            var roleRect = roleLabel.GetComponent<RectTransform>();
            roleRect.anchorMin = new Vector2(0, 0);
            roleRect.anchorMax = new Vector2(1, 0.1f);
            roleRect.offsetMin = new Vector2(16, 6);
            roleRect.offsetMax = new Vector2(-16, 0);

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

            var body = new GameObject("Body", typeof(RectTransform));
            body.transform.SetParent(window.transform, false);
            var bodyRect = body.GetComponent<RectTransform>();
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(16, 16);
            bodyRect.offsetMax = new Vector2(-16, -228);
            SetupBodyHorizontalLayout(body.transform);

            var mainCol = CreateLayoutColumn(body.transform, "MainColumn", 1f, 0f);
            var equipCol = CreateLayoutColumn(body.transform, "EquipmentColumn", 1f, 0f);

            var title = AutomationUIStyles.CreateText(mainCol, "StatsTitle", 24, TextAnchor.MiddleLeft, AutomationUIStyles.Gold, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;
            title.text = "Toplam statlar";

            var statsList = EnsureStatsList(mainCol);
            statListParent = statsList;
            for (var i = 0; i < 8; i++)
                CreateStatRow(statsList);

            var equipTitle = AutomationUIStyles.CreateText(equipCol, "EquipmentTitle", 22, TextAnchor.MiddleLeft, AutomationUIStyles.Gold, FontStyle.Bold);
            equipTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
            equipTitle.text = "Ekipman";

            var equipList = new GameObject("EquipmentList", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            equipList.transform.SetParent(equipCol, false);
            var equipLayout = equipList.GetComponent<LayoutElement>();
            equipLayout.flexibleHeight = 1f;
            equipLayout.flexibleWidth = 1f;
            var equipVlg = equipList.GetComponent<VerticalLayoutGroup>();
            equipVlg.spacing = 4;
            equipVlg.childControlWidth = true;
            equipVlg.childControlHeight = true;
            equipVlg.childForceExpandWidth = true;
            equipVlg.childForceExpandHeight = false;
            equipmentListParent = equipList.transform;

            for (var i = 0; i < ItemSlotTypeExtensions.Count; i++)
                equipmentRows[i] = CreateEquipmentRow(equipmentListParent, compact: true);

            EnsureUpgradeFooter();
            EnsureUpgradeMultiplierBar();
        }

        ArmyEquipmentRowUI CreateEquipmentRow(Transform parent, bool compact)
        {
            var row = new GameObject("EquipRow", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            AutomationUIStyles.SetupImage(row.GetComponent<Image>(), AutomationUIStyles.CardBg);

            var rowUi = row.AddComponent<ArmyEquipmentRowUI>();
            rowUi.SetCompact(compact);
            rowUi.EnsureRowStructure();
            rowUi.NormalizeRowLayout();
            return rowUi;
        }

        void CreateStatRow(Transform parent)
        {
            var row = new GameObject("StatRow", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            row.GetComponent<LayoutElement>().preferredHeight = 44f;
            AutomationUIStyles.SetupImage(row.GetComponent<Image>(), AutomationUIStyles.CardBg);

            var h = row.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(14, 14, 8, 8);
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;

            var label = AutomationUIStyles.CreateText(row.transform, "Label", 20, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            label.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var value = AutomationUIStyles.CreateText(row.transform, "Value", 22, TextAnchor.MiddleRight, Color.white, FontStyle.Bold);
            value.gameObject.AddComponent<LayoutElement>().minWidth = 120f;

            row.AddComponent<ArmyStatRowUI>().Bind(label, value);
        }
    }
}
