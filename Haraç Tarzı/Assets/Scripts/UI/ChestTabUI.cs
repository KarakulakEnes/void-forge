using System.Text;
using IdleGame.Army;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ChestTabUI : MonoBehaviour
    {
        [SerializeField] Text lastDropLabel;
        [SerializeField] ChestLastDropPanelUI lastDropPanel;
        [SerializeField] Text rarityTableLabel;
        [SerializeField] Button openButton;
        [SerializeField] Text openButtonLabel;
        [SerializeField] Image openButtonImage;
        [SerializeField] Button[] bulkOpenButtons = new Button[ArmyEquipmentManager.BulkOpenCounts.Length];
        [SerializeField] Text[] bulkOpenButtonLabels = new Text[ArmyEquipmentManager.BulkOpenCounts.Length];
        [SerializeField] Image[] bulkOpenButtonImages = new Image[ArmyEquipmentManager.BulkOpenCounts.Length];
        [SerializeField] Button upgradeChestButton;
        [SerializeField] Text upgradeChestButtonLabel;
        [SerializeField] Text upgradeChestButtonTitleLabel;
        [SerializeField] Text upgradeChestButtonCostLabel;
        [SerializeField] Image upgradeChestButtonImage;
        [SerializeField] ChestRarityPanelUI rarityPanel;
        [SerializeField] ChestDisplayUI chestDisplay;
        [SerializeField] bool autoOffsetBodyForSidebar;
        [SerializeField] bool tintButtonsByState;
        [SerializeField] bool useDynamicButtonLabels;

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();
            EnsureEquipmentManager();
            EnsureRaritySidebar();
            EnsureChestDisplay();
            WireFromHierarchy();
            EnsureBulkOpenRow();

            if (openButton != null)
                openButton.onClick.AddListener(() => OnOpenCountClicked(1));
            if (upgradeChestButton != null)
                upgradeChestButton.onClick.AddListener(OnUpgradeChestClicked);

            BindBulkOpenListeners();
            RefreshAll();
        }

        void OnEnable()
        {
            if (ArmyEquipmentManager.Instance != null)
            {
                ArmyEquipmentManager.Instance.OnChestChanged += RefreshAll;
                ArmyEquipmentManager.Instance.OnEquipmentChanged += RefreshAll;
                ArmyEquipmentManager.Instance.OnPendingReplace += OnPendingReplace;
            }

            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged += OnMoneyChanged;

            if (CardCurrencyManager.Instance != null)
                CardCurrencyManager.Instance.OnItemCardsChanged += OnItemCardsChanged;

            RefreshAll();
            TryShowReplacePopup();
        }

        void OnDisable()
        {
            if (ArmyEquipmentManager.Instance != null)
            {
                ArmyEquipmentManager.Instance.OnChestChanged -= RefreshAll;
                ArmyEquipmentManager.Instance.OnEquipmentChanged -= RefreshAll;
                ArmyEquipmentManager.Instance.OnPendingReplace -= OnPendingReplace;
            }

            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged -= OnMoneyChanged;

            if (CardCurrencyManager.Instance != null)
                CardCurrencyManager.Instance.OnItemCardsChanged -= OnItemCardsChanged;
        }

        void OnPendingReplace() => TryShowReplacePopup();

        void OnDestroy()
        {
            if (openButton != null)
                openButton.onClick.RemoveAllListeners();
            if (upgradeChestButton != null)
                upgradeChestButton.onClick.RemoveListener(OnUpgradeChestClicked);
            UnbindBulkOpenListeners();
        }

        void OnMoneyChanged(double _) => RefreshButtons();

        void OnItemCardsChanged(int _) => RefreshButtons();

        public void BuildNow()
        {
            AutomationUIStyles.Stretch((RectTransform)transform);
            EnsureRaritySidebar();

            if (transform.Find("Body") != null)
            {
                WireFromHierarchy();
                EnsureBulkOpenRow();
                BindBulkOpenListeners();
                RefreshAll();
                return;
            }

            var body = new GameObject("Body", typeof(RectTransform), typeof(VerticalLayoutGroup));
            body.transform.SetParent(transform, false);
            ApplyBodySidebarLayout(body.GetComponent<RectTransform>());
            var vlg = body.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 20, 20);
            vlg.spacing = 14;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var levelTextGo = AutomationUIStyles.CreateText(body.transform, "ChestLevelText", 26, TextAnchor.MiddleLeft, AutomationUIStyles.Gold, FontStyle.Bold);
            levelTextGo.gameObject.AddComponent<ChestLevelText>();
            levelTextGo.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            lastDropLabel = AutomationUIStyles.CreateText(body.transform, "LastDrop", 20, TextAnchor.UpperLeft, Color.white);
            lastDropLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 72f;

            openButton = CreateActionButton(body.transform, "OpenButton", out openButtonLabel, out openButtonImage, AutomationUIStyles.BuyReady);
            CreateBulkOpenRow(body.transform);

            upgradeChestButton = CreateActionButton(body.transform, "UpgradeChestButton", out upgradeChestButtonLabel, out upgradeChestButtonImage, AutomationUIStyles.OpenBtn);

            WireFromHierarchy();
            BindBulkOpenListeners();
            RefreshAll();
        }

        void EnsureRaritySidebar()
        {
            ChestAllRaritiesPopupUI.EnsureExists();

            var panelTr = transform.Find("ChestRarityPanel");
            if (panelTr == null)
            {
                var panelGo = new GameObject("ChestRarityPanel", typeof(RectTransform), typeof(ChestRarityPanelUI));
                panelGo.transform.SetParent(transform, false);
                panelGo.transform.SetAsFirstSibling();
                panelTr = panelGo.transform;
            }

            rarityPanel = panelTr.GetComponent<ChestRarityPanelUI>();
            if (rarityPanel == null)
                rarityPanel = panelTr.gameObject.AddComponent<ChestRarityPanelUI>();

            rarityPanel.BuildNow();

            var body = transform.Find("Body") as RectTransform;
            if (body != null && autoOffsetBodyForSidebar)
                ApplyBodySidebarLayout(body);

            HideLegacyRarityBlock();
        }

        void EnsureChestDisplay()
        {
            if (chestDisplay != null)
                return;

            var body = transform.Find("Body");
            if (body == null)
                return;

            var display = body.Find("ChestVisualArea/ChestDisplay")?.GetComponent<ChestDisplayUI>();
            if (display == null)
                display = body.Find("ChestDisplay")?.GetComponent<ChestDisplayUI>();

            if (display != null)
                chestDisplay = display;
        }

        static void ApplyBodySidebarLayout(RectTransform body)
        {
            if (body == null)
                return;

            body.anchorMin = Vector2.zero;
            body.anchorMax = Vector2.one;
            body.pivot = new Vector2(0.5f, 0.5f);
            body.offsetMin = new Vector2(ChestRarityPanelUI.SidebarWidth + 12f, 0f);
            body.offsetMax = Vector2.zero;
        }

        void HideLegacyRarityBlock()
        {
            var body = transform.Find("Body");
            if (body == null)
                return;

            var oddsTitle = body.Find("OddsTitle");
            if (oddsTitle != null)
                oddsTitle.gameObject.SetActive(false);

            var odds = body.Find("RarityOdds");
            if (odds != null)
                odds.gameObject.SetActive(false);
        }

        void EnsureBulkOpenRow()
        {
            var body = transform.Find("Body");
            if (body == null || body.Find("OpenBulkRow") != null)
                return;

            CreateBulkOpenRow(body);
            WireBulkFromHierarchy(body);
        }

        void CreateBulkOpenRow(Transform bodyParent)
        {
            var row = new GameObject("OpenBulkRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(bodyParent, false);
            row.GetComponent<LayoutElement>().preferredHeight = 48f;

            var hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            bulkOpenButtons = new Button[ArmyEquipmentManager.BulkOpenCounts.Length];
            bulkOpenButtonLabels = new Text[ArmyEquipmentManager.BulkOpenCounts.Length];
            bulkOpenButtonImages = new Image[ArmyEquipmentManager.BulkOpenCounts.Length];

            for (var i = 0; i < ArmyEquipmentManager.BulkOpenCounts.Length; i++)
            {
                var count = ArmyEquipmentManager.BulkOpenCounts[i];
                bulkOpenButtons[i] = CreateActionButton(
                    row.transform,
                    "OpenBulk_" + count,
                    out bulkOpenButtonLabels[i],
                    out bulkOpenButtonImages[i],
                    AutomationUIStyles.OpenBtn);
            }
        }

        static Button CreateActionButton(Transform parent, string name, out Text label, out Image image, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = 52f;
            image = go.GetComponent<Image>();
            AutomationUIStyles.SetupImage(image, color);
            var button = AutomationUIStyles.SetupButton(go, color, color * 1.08f);
            label = AutomationUIStyles.CreateText(go.transform, "Label", 22, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(label.GetComponent<RectTransform>());
            return button;
        }

        void BindBulkOpenListeners()
        {
            UnbindBulkOpenListeners();
            if (bulkOpenButtons == null)
                return;

            for (var i = 0; i < bulkOpenButtons.Length && i < ArmyEquipmentManager.BulkOpenCounts.Length; i++)
            {
                if (bulkOpenButtons[i] == null)
                    continue;

                var count = ArmyEquipmentManager.BulkOpenCounts[i];
                bulkOpenButtons[i].onClick.AddListener(() => OnOpenCountClicked(count));
            }
        }

        void UnbindBulkOpenListeners()
        {
            if (bulkOpenButtons == null)
                return;

            foreach (var button in bulkOpenButtons)
            {
                if (button != null)
                    button.onClick.RemoveAllListeners();
            }
        }

        void EnsureEquipmentManager()
        {
            if (ArmyEquipmentManager.Instance != null)
                return;

            var go = new GameObject("ArmyEquipmentManager");
            go.AddComponent<ArmyEquipmentManager>();
        }

        static void TryShowReplacePopup()
        {
            if (ArmyEquipmentManager.Instance == null || !ArmyEquipmentManager.Instance.HasPendingReplace)
                return;

            EnsureReplacePopupExists();
            ItemReplacePopupUI.Instance?.Show();
        }

        static void EnsureReplacePopupExists()
        {
            if (ItemReplacePopupUI.Instance != null)
                return;

            var canvas = GameObject.Find("IdleGameCanvas");
            if (canvas == null)
                return;

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            var popupRoot = root.Find("ItemReplacePopup");
            if (popupRoot == null)
            {
                var popupGo = new GameObject("ItemReplacePopup", typeof(RectTransform), typeof(ItemReplacePopupUI));
                popupGo.transform.SetParent(root, false);
                popupGo.transform.SetAsLastSibling();
                AutomationUIStyles.Stretch(popupGo.GetComponent<RectTransform>());
                popupRoot = popupGo.transform;
            }
            else if (popupRoot.GetComponent<ItemReplacePopupUI>() == null)
            {
                popupRoot.gameObject.AddComponent<ItemReplacePopupUI>();
            }
        }

        void WireFromHierarchy()
        {
            var body = transform.Find("Body");
            if (body == null)
                return;

            lastDropPanel ??= transform.Find("LastDropPanel")?.GetComponent<ChestLastDropPanelUI>();
            lastDropLabel ??= body.Find("LastDrop")?.GetComponent<Text>();
            rarityTableLabel ??= body.Find("RarityOdds")?.GetComponent<Text>();

            if (openButton == null)
            {
                openButton = body.Find("OpenButton")?.GetComponent<Button>();
                openButtonLabel = body.Find("OpenButton/Label")?.GetComponent<Text>();
                openButtonImage = body.Find("OpenButton")?.GetComponent<Image>();
            }

            WireBulkFromHierarchy(body);
            WireUpgradeFromHierarchy(body);

            rarityPanel ??= transform.Find("ChestRarityPanel")?.GetComponent<ChestRarityPanelUI>();
            chestDisplay ??= body.Find("ChestVisualArea/ChestDisplay")?.GetComponent<ChestDisplayUI>();
            if (chestDisplay == null)
                chestDisplay = body.Find("ChestDisplay")?.GetComponent<ChestDisplayUI>();
        }

        void WireUpgradeFromHierarchy(Transform body)
        {
            var btn = body.Find("UpgradeChestButton");
            if (btn == null)
                return;

            upgradeChestButton ??= btn.GetComponent<Button>();
            upgradeChestButtonImage ??= btn.GetComponent<Image>();
            upgradeChestButtonTitleLabel ??= btn.Find("Title")?.GetComponent<Text>();
            upgradeChestButtonCostLabel ??= btn.Find("Cost")?.GetComponent<Text>();
            upgradeChestButtonLabel ??= btn.Find("Label")?.GetComponent<Text>();
        }

        void WireBulkFromHierarchy(Transform body)
        {
            var row = body.Find("OpenBulkRow");
            if (row == null)
                return;

            if (bulkOpenButtons == null || bulkOpenButtons.Length != ArmyEquipmentManager.BulkOpenCounts.Length)
            {
                bulkOpenButtons = new Button[ArmyEquipmentManager.BulkOpenCounts.Length];
                bulkOpenButtonLabels = new Text[ArmyEquipmentManager.BulkOpenCounts.Length];
                bulkOpenButtonImages = new Image[ArmyEquipmentManager.BulkOpenCounts.Length];
            }

            for (var i = 0; i < ArmyEquipmentManager.BulkOpenCounts.Length; i++)
            {
                var count = ArmyEquipmentManager.BulkOpenCounts[i];
                var btnTr = row.Find("OpenBulk_" + count);
                if (btnTr == null)
                    continue;

                bulkOpenButtons[i] = btnTr.GetComponent<Button>();
                bulkOpenButtonLabels[i] = btnTr.Find("Label")?.GetComponent<Text>();
                bulkOpenButtonImages[i] = btnTr.GetComponent<Image>();
            }
        }

        void OnOpenCountClicked(int count)
        {
            var equipment = ArmyEquipmentManager.Instance;
            if (equipment == null)
                return;

            if (equipment.HasPendingReplace)
            {
                TryShowReplacePopup();
                RefreshButtons();
                return;
            }

            if (chestDisplay != null && chestDisplay.BlocksInteraction)
                return;

            if (chestDisplay != null)
            {
                chestDisplay.PlayOpen(() => ExecuteOpenChests(count));
                return;
            }

            ExecuteOpenChests(count);
        }

        void ExecuteOpenChests(int count)
        {
            var equipment = ArmyEquipmentManager.Instance;
            if (equipment == null)
                return;

            if (!equipment.TryOpenChests(count, out var result))
            {
                RefreshButtons();
                if (chestDisplay != null)
                    chestDisplay.ShowIdle();
                return;
            }

            ApplyOpenResult(result);
            TryShowReplacePopup();
            RefreshAll();
        }

        void ApplyOpenResult(ChestOpenBatchResult result)
        {
            if (result.openedCount <= 0)
                return;

            if (lastDropPanel != null)
            {
                lastDropPanel.ApplyBatchResult(result);
                return;
            }

            if (lastDropLabel == null)
                return;

            if (result.stoppedForReplace && result.lastRolled.IsValid)
            {
                SetLastDropItem(result.lastRolled, "Daha iyi eşya çıktı — karşılaştır:");
                return;
            }

            if (result.openedCount == 1 && result.lastRolled.IsValid && result.autoSoldCount == 0 && result.equippedCount == 1)
            {
                SetLastDropItem(result.lastRolled, "Boş slota takıldı:");
                return;
            }

            if (result.openedCount == 1 && result.autoSoldCount == 1)
            {
                SetLastDropItem(result.lastRolled, "Düşük nadirlik — otomatik satıldı:");
                if (result.autoSellGold > 0d)
                    lastDropLabel.text += " +" + NumberFormatUtility.Format(result.autoSellGold) + " altın";
                return;
            }

            var sb = new StringBuilder();
            sb.Append(result.openedCount);
            sb.Append(" sandık açıldı");
            if (result.autoSoldCount > 0)
            {
                sb.Append(" · ");
                sb.Append(result.autoSoldCount);
                sb.Append(" düşük nadirlik satıldı");
                if (result.autoSellGold > 0d)
                    sb.Append(" (+" + NumberFormatUtility.Format(result.autoSellGold) + " altın)");
            }

            if (result.equippedCount > 0)
            {
                sb.Append(" · ");
                sb.Append(result.equippedCount);
                sb.Append(" boş slota takıldı");
            }

            lastDropLabel.text = sb.ToString();
            lastDropLabel.color = Color.white;
        }

        void SetLastDropItem(ArmyItemInstance item, string prefix)
        {
            var className = ArmyClassCatalog.Get(item.classType).displayName;
            lastDropLabel.text = prefix + " " + className + " · " + item.GetDisplayName() +
                                 " (" + ItemSlotTypeExtensions.GetDisplayName(item.slot) + ")";
            lastDropLabel.color = ItemRarityCatalog.GetColor(item.rarity);
        }

        void OnUpgradeChestClicked()
        {
            ArmyEquipmentManager.Instance?.TryUpgradeChest();
            RefreshAll();
        }

        void RefreshAll()
        {
            var equipment = ArmyEquipmentManager.Instance;
            if (equipment == null)
                return;

            RefreshButtons();
            RefreshRarityDisplay(equipment.ChestLevel);
        }

        public static void RefreshOpenButtonStatic()
        {
            var chestUi = Object.FindAnyObjectByType<ChestTabUI>(FindObjectsInactive.Include);
            chestUi?.RefreshButtons();
        }

        public void RefreshButtons()
        {
            var equipment = ArmyEquipmentManager.Instance;
            if (equipment == null)
                return;

            var pending = equipment.HasPendingReplace;
            var cardCost = equipment.GetChestOpenItemCardCost();

            var canAffordSingle = equipment.CanAffordOpen(1);
            var canOpenSingle = canAffordSingle && !pending;
            var canPressSingle = canOpenSingle || pending;

            if (useDynamicButtonLabels && openButtonLabel != null)
            {
                openButtonLabel.text = pending
                    ? "Eşya seçimini tamamla"
                    : "×1 aç · " + cardCost + " kart";
            }

            if (openButton != null)
                openButton.interactable = canPressSingle;
            if (tintButtonsByState && openButtonImage != null)
                openButtonImage.color = canPressSingle
                    ? (pending ? AutomationUIStyles.OpenBtn : canAffordSingle ? AutomationUIStyles.BuyReady : AutomationUIStyles.BuyLocked)
                    : AutomationUIStyles.BuyLocked;

            if (bulkOpenButtons != null)
            {
                for (var i = 0; i < bulkOpenButtons.Length && i < ArmyEquipmentManager.BulkOpenCounts.Length; i++)
                {
                    var count = ArmyEquipmentManager.BulkOpenCounts[i];
                    var canBulk = !pending && equipment.CanAffordOpen(count);

                    if (useDynamicButtonLabels && bulkOpenButtonLabels != null && i < bulkOpenButtonLabels.Length && bulkOpenButtonLabels[i] != null)
                        bulkOpenButtonLabels[i].text = "×" + count;

                    if (bulkOpenButtons[i] != null)
                        bulkOpenButtons[i].interactable = canBulk;

                    if (tintButtonsByState && bulkOpenButtonImages != null && i < bulkOpenButtonImages.Length && bulkOpenButtonImages[i] != null)
                        bulkOpenButtonImages[i].color = canBulk ? AutomationUIStyles.OpenBtn : AutomationUIStyles.BuyLocked;
                }
            }

            var canUpgradeChest = equipment.CanAffordChestUpgrade();
            RefreshUpgradeButton(equipment, canUpgradeChest);
        }

        void RefreshUpgradeButton(ArmyEquipmentManager equipment, bool canUpgradeChest)
        {
            var costText = NumberFormatUtility.Format(equipment.GetChestUpgradeCost());

            if (upgradeChestButton != null)
                upgradeChestButton.interactable = canUpgradeChest;

            if (tintButtonsByState && upgradeChestButtonImage != null)
                upgradeChestButtonImage.color = canUpgradeChest ? AutomationUIStyles.OpenBtn : AutomationUIStyles.BuyLocked;

            if (upgradeChestButtonCostLabel != null)
                upgradeChestButtonCostLabel.text = costText;

            if (upgradeChestButtonTitleLabel != null)
                upgradeChestButtonTitleLabel.text = "Yükselt";

            if (upgradeChestButtonLabel != null)
                upgradeChestButtonLabel.text = "Yükselt";
        }

        void RefreshRarityDisplay(int chestLevel)
        {
            if (rarityPanel != null)
            {
                rarityPanel.Refresh(chestLevel);
                return;
            }

            RefreshRarityTable(chestLevel);
        }

        void RefreshRarityTable(int chestLevel)
        {
            if (rarityTableLabel == null)
                return;

            var weights = ChestRarityTable.GetWeights(chestLevel);
            var sb = new StringBuilder();
            for (var i = 0; i < weights.Length; i++)
            {
                if (!ChestRarityTable.IsListedWeight(weights[i]))
                    continue;

                var rarity = (ItemRarity)i;
                sb.Append(ItemRarityCatalog.GetDisplayName(rarity));
                sb.Append(": %");
                sb.Append(weights[i].ToString("0.0"));
                sb.Append('\n');
            }

            rarityTableLabel.text = sb.Length > 0 ? sb.ToString().TrimEnd() : "—";
        }
    }
}
