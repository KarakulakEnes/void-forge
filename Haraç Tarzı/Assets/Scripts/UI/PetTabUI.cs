using IdleGame.Army;
using IdleGame.Battle;
using IdleGame.Core;
using IdleGame.Pets;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class PetTabUI : MonoBehaviour
    {
        [SerializeField] Text lockLabel;
        [SerializeField] Text statusLabel;
        [SerializeField] Text petListLabel;
        [SerializeField] Button openChestButton;
        [SerializeField] Text openChestButtonLabel;
        [SerializeField] Image openChestButtonImage;
        [SerializeField] Button[] equipButtons = new Button[PetCatalog.Count];
        [SerializeField] Button[] levelButtons = new Button[PetCatalog.Count];
        [SerializeField] Button[] starButtons = new Button[PetCatalog.Count];

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();
            EnsurePetManager();
            WireFromHierarchy();

            BindButtonListeners();
            RefreshAll();
        }

        void OnEnable()
        {
            if (PetManager.Instance != null)
                PetManager.Instance.OnPetsChanged += RefreshAll;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged += OnMoneyChanged;
            if (CardCurrencyManager.Instance != null)
                CardCurrencyManager.Instance.OnPetCardsChanged += OnPetCardsChanged;
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged += RefreshAll;

            RefreshAll();
        }

        void OnDisable()
        {
            if (PetManager.Instance != null)
                PetManager.Instance.OnPetsChanged -= RefreshAll;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged -= OnMoneyChanged;
            if (CardCurrencyManager.Instance != null)
                CardCurrencyManager.Instance.OnPetCardsChanged -= OnPetCardsChanged;
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged -= RefreshAll;
        }

        void OnDestroy()
        {
            if (openChestButton != null)
                openChestButton.onClick.RemoveListener(OnOpenChestClicked);
        }

        void OnMoneyChanged(double _) => RefreshButtons();

        void OnPetCardsChanged(int _) => RefreshButtons();

        public void BuildNow()
        {
            if (transform.Find("Body") != null)
            {
                WireFromHierarchy();
                RefreshAll();
                return;
            }

            AutomationUIStyles.Stretch((RectTransform)transform);

            var body = new GameObject("Body", typeof(RectTransform), typeof(VerticalLayoutGroup));
            body.transform.SetParent(transform, false);
            AutomationUIStyles.Stretch(body.GetComponent<RectTransform>());
            var vlg = body.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 16, 16, 16);
            vlg.spacing = 10;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            lockLabel = CreateLine(body.transform, "LockLabel", 20, AutomationUIStyles.Subtitle, 48f);
            statusLabel = CreateLine(body.transform, "Status", 18, Color.white, 40f);
            openChestButton = CreateActionButton(body.transform, "OpenPetChest", "Pet sandığı aç", out openChestButtonLabel, out openChestButtonImage);

            petListLabel = CreateLine(body.transform, "PetList", 17, Color.white, 320f);
            petListLabel.alignment = TextAnchor.UpperLeft;

            var actionsRow = new GameObject("PetActions", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            actionsRow.transform.SetParent(body.transform, false);
            actionsRow.GetComponent<LayoutElement>().preferredHeight = 220f;
            var actionsVlg = actionsRow.GetComponent<VerticalLayoutGroup>();
            actionsVlg.spacing = 6;
            actionsVlg.childControlWidth = true;
            actionsVlg.childControlHeight = true;
            actionsVlg.childForceExpandWidth = true;

            equipButtons = new Button[PetCatalog.Count];
            levelButtons = new Button[PetCatalog.Count];
            starButtons = new Button[PetCatalog.Count];

            for (var i = 0; i < PetCatalog.Count; i++)
            {
                var row = new GameObject("PetRow_" + i, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                row.transform.SetParent(actionsRow.transform, false);
                row.GetComponent<LayoutElement>().preferredHeight = 44f;
                var hlg = row.GetComponent<HorizontalLayoutGroup>();
                hlg.spacing = 6;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = true;

                equipButtons[i] = CreateSmallButton(row.transform, "Equip", "Tak");
                levelButtons[i] = CreateSmallButton(row.transform, "Level", "Sv+");
                starButtons[i] = CreateSmallButton(row.transform, "Star", "★+");
            }

            WireFromHierarchy();
            BindButtonListeners();
            RefreshAll();
        }

        void BindButtonListeners()
        {
            if (openChestButton != null)
            {
                openChestButton.onClick.RemoveListener(OnOpenChestClicked);
                openChestButton.onClick.AddListener(OnOpenChestClicked);
            }

            for (var i = 0; i < PetCatalog.Count; i++)
            {
                var type = (PetType)i;
                if (equipButtons != null && i < equipButtons.Length && equipButtons[i] != null)
                {
                    equipButtons[i].onClick.RemoveAllListeners();
                    equipButtons[i].onClick.AddListener(() => OnEquipClicked(type));
                }

                if (levelButtons != null && i < levelButtons.Length && levelButtons[i] != null)
                {
                    levelButtons[i].onClick.RemoveAllListeners();
                    levelButtons[i].onClick.AddListener(() => OnLevelClicked(type));
                }

                if (starButtons != null && i < starButtons.Length && starButtons[i] != null)
                {
                    starButtons[i].onClick.RemoveAllListeners();
                    starButtons[i].onClick.AddListener(() => OnStarClicked(type));
                }
            }
        }

        static Text CreateLine(Transform parent, string name, int size, Color color, float height)
        {
            var text = AutomationUIStyles.CreateText(parent, name, size, TextAnchor.MiddleLeft, color);
            text.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
            return text;
        }

        static Button CreateActionButton(Transform parent, string name, string label, out Text labelText, out Image image)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = 52f;
            image = go.GetComponent<Image>();
            AutomationUIStyles.SetupImage(image, AutomationUIStyles.BuyReady);
            var button = AutomationUIStyles.SetupButton(go, AutomationUIStyles.BuyReady, AutomationUIStyles.BuyReady * 1.08f);
            labelText = AutomationUIStyles.CreateText(go.transform, "Label", 22, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(labelText.GetComponent<RectTransform>());
            labelText.text = label;
            return button;
        }

        static Button CreateSmallButton(Transform parent, string name, string label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().flexibleWidth = 1f;
            AutomationUIStyles.SetupImage(go.GetComponent<Image>(), AutomationUIStyles.OpenBtn);
            var button = AutomationUIStyles.SetupButton(go, AutomationUIStyles.OpenBtn, AutomationUIStyles.OpenBtn * 1.1f);
            var text = AutomationUIStyles.CreateText(go.transform, "Label", 15, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            var textRect = text.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(textRect);
            textRect.offsetMin = new Vector2(4f, 2f);
            textRect.offsetMax = new Vector2(-4f, -2f);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 11;
            text.resizeTextMaxSize = 15;
            text.text = label;
            return button;
        }

        void WireFromHierarchy()
        {
            var body = transform.Find("Body");
            if (body == null)
                return;

            lockLabel ??= body.Find("LockLabel")?.GetComponent<Text>();
            statusLabel ??= body.Find("Status")?.GetComponent<Text>();
            petListLabel ??= body.Find("PetList")?.GetComponent<Text>();
            openChestButton ??= body.Find("OpenPetChest")?.GetComponent<Button>();
            openChestButtonLabel ??= body.Find("OpenPetChest/Label")?.GetComponent<Text>();
            openChestButtonImage ??= body.Find("OpenPetChest")?.GetComponent<Image>();

            var actions = body.Find("PetActions");
            if (actions == null)
                return;

            if (equipButtons == null || equipButtons.Length != PetCatalog.Count)
                equipButtons = new Button[PetCatalog.Count];
            if (levelButtons == null || levelButtons.Length != PetCatalog.Count)
                levelButtons = new Button[PetCatalog.Count];
            if (starButtons == null || starButtons.Length != PetCatalog.Count)
                starButtons = new Button[PetCatalog.Count];

            for (var i = 0; i < PetCatalog.Count; i++)
            {
                var row = actions.Find("PetRow_" + i);
                if (row == null)
                    continue;

                equipButtons[i] ??= row.Find("Equip")?.GetComponent<Button>();
                levelButtons[i] ??= row.Find("Level")?.GetComponent<Button>();
                starButtons[i] ??= row.Find("Star")?.GetComponent<Button>();
            }
        }

        void OnOpenChestClicked()
        {
            var pets = PetManager.Instance;
            if (pets == null || !pets.IsFeatureUnlocked())
                return;

            if (!pets.TryOpenPetChest(out var roll))
            {
                RefreshButtons();
                return;
            }

            if (statusLabel != null)
            {
                var def = PetCatalog.Get((PetType)roll.petType);
                statusLabel.text = roll.isNewPet
                    ? "Yeni pet: " + def.displayName + "!"
                    : def.displayName + " +" + roll.shardsGained + " parça";
            }

            RefreshAll();
        }

        void OnEquipClicked(PetType type)
        {
            var pets = PetManager.Instance;
            if (pets == null)
                return;

            if (!pets.TryEquip(type))
            {
                if (statusLabel != null)
                    statusLabel.text = "Pet takılamadı (önce pet aç veya kilidi kaldır).";
                RefreshAll();
                return;
            }

            if (statusLabel != null)
                statusLabel.text = PetCatalog.Get(type).displayName + " takıldı — ordu sekmesinde bonusu kontrol et.";

            RefreshAll();
        }
        void OnLevelClicked(PetType type) => PetManager.Instance?.TryUpgradeLevel(type);
        void OnStarClicked(PetType type) => PetManager.Instance?.TryUpgradeStar(type);

        void RefreshAll()
        {
            RefreshLock();
            RefreshPetList();
            RefreshButtons();
        }

        void RefreshLock()
        {
            var pets = PetManager.Instance;
            if (lockLabel == null)
                return;

            if (pets == null || pets.IsFeatureUnlocked())
            {
                lockLabel.text = "Aşama " + PetCatalog.UnlockCampaignStage + "+ · Pet sandığı pahalıdır; parçalar yıldız atlatır.";
                return;
            }

            lockLabel.text = pets.GetLockReason();
        }

        void RefreshPetList()
        {
            if (petListLabel == null || PetManager.Instance == null)
                return;

            var equipped = PetManager.Instance.EquippedPetType;
            var sb = new System.Text.StringBuilder();

            for (var i = 0; i < PetCatalog.Count; i++)
            {
                var type = (PetType)i;
                var pet = PetManager.Instance.GetPet(type);
                var def = PetCatalog.Get(type);
                var special = pet.owned && pet.stars > 0
                    ? PetCatalog.GetSpecialStrength(type, pet.stars)
                    : 0f;

                sb.Append(def.displayName);
                if (!pet.owned)
                {
                    sb.Append(" — kilitli\n");
                    continue;
                }

                sb.Append(equipped == i ? " ★aktif" : "");
                sb.Append(" · Sv ").Append(pet.level);
                sb.Append(" · ").Append(pet.stars).Append('★');
                sb.Append(" · Parça ").Append(pet.shards);

                if (pet.stars < PetCatalog.MaxStars)
                {
                    var need = PetEconomy.GetShardsRequiredForNextStar(pet.stars);
                    sb.Append('/').Append(need);
                }

                sb.Append('\n');
                sb.Append("  ").Append(def.description).Append(": ");
                sb.Append(FormatSpecial(def.buffType, special)).Append('\n');
            }

            petListLabel.text = sb.ToString().TrimEnd();
        }

        static string FormatSpecial(PetBuffType buff, float value)
        {
            var pct = ArmyStatsFormatter.FormatPercent(value);
            return buff switch
            {
                PetBuffType.Combo => "Kombo " + pct,
                PetBuffType.Dodge => "Kaçınma " + pct,
                PetBuffType.HealthPercent => "Can +" + pct,
                PetBuffType.DpsPercent => "DPS +" + pct,
                PetBuffType.ArmorPercent => "Zırh +" + pct,
                _ => pct
            };
        }

        void RefreshButtons()
        {
            var pets = PetManager.Instance;
            var unlocked = pets != null && pets.IsFeatureUnlocked();

            if (openChestButton != null)
            {
                var canOpen = unlocked && pets.CanAffordPetChest();
                openChestButton.interactable = unlocked;
                if (openChestButtonImage != null)
                    openChestButtonImage.color = canOpen ? AutomationUIStyles.BuyReady : AutomationUIStyles.BuyLocked;
            }

            if (openChestButtonLabel != null && pets != null)
            {
                openChestButtonLabel.text = unlocked
                    ? "Pet sandığı · " + pets.GetPetChestOpenPetCardCost() + " pet kartı"
                    : "Kilitli";
            }

            for (var i = 0; i < PetCatalog.Count; i++)
            {
                var type = (PetType)i;
                var pet = pets != null ? pets.GetPet(type) : default;
                var hasPet = pet.owned;

                if (equipButtons != null && i < equipButtons.Length && equipButtons[i] != null)
                {
                    var isEquipped = hasPet && pets.EquippedPetType == i;
                    SetButtonLabel(equipButtons[i], isEquipped ? "★ Takılı" : "Tak");
                    equipButtons[i].interactable = unlocked && hasPet;
                }

                if (levelButtons != null && i < levelButtons.Length && levelButtons[i] != null)
                {
                    if (!unlocked || !hasPet)
                        SetButtonLabel(levelButtons[i], "Sv+");
                    else if (pet.IsMaxLevel)
                        SetButtonLabel(levelButtons[i], "Sv MAX");
                    else
                    {
                        var levelCost = PetEconomy.GetLevelUpgradeCost(type, pet.level);
                        SetButtonLabel(levelButtons[i], "Sv+ " + NumberFormatUtility.Format(levelCost));
                    }

                    var canLevel = unlocked && hasPet && !pet.IsMaxLevel &&
                                   CurrencyManager.Instance != null &&
                                   CurrencyManager.Instance.Money >= PetEconomy.GetLevelUpgradeCost(type, pet.level);
                    levelButtons[i].interactable = canLevel;
                }

                if (starButtons != null && i < starButtons.Length && starButtons[i] != null)
                {
                    var need = PetEconomy.GetShardsRequiredForNextStar(pet.stars);
                    if (!unlocked || !hasPet)
                        SetButtonLabel(starButtons[i], "★+");
                    else if (pet.IsMaxStars)
                        SetButtonLabel(starButtons[i], "★ MAX");
                    else if (need <= 0)
                        SetButtonLabel(starButtons[i], "★+");
                    else
                        SetButtonLabel(starButtons[i], "★+ " + need + " parça");

                    var canStar = unlocked && hasPet && !pet.IsMaxStars && pet.shards >= need && need > 0;
                    starButtons[i].interactable = canStar;
                }
            }
        }

        static void SetButtonLabel(Button button, string text)
        {
            if (button == null)
                return;

            var label = button.transform.Find("Label")?.GetComponent<Text>();
            if (label != null)
                label.text = text;
        }

        static void EnsurePetManager()
        {
            if (PetManager.Instance != null)
                return;

            var go = new GameObject("PetManager");
            go.AddComponent<PetManager>();
        }
    }
}
