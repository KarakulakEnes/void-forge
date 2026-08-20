using IdleGame.Battle;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace IdleGame.Units
{
    public class IncomeUnit : MonoBehaviour
    {
        [Header("Row")]
        [SerializeField] int rowNumber = 1;
        [SerializeField] IdleGameBalanceTable balanceTable;
        [SerializeField] bool applyBalanceFromTable = true;

        [Header("UI")]
        [SerializeField] Button collectButton;
        [SerializeField] Button upgradeButton;
        [SerializeField] Slider progressSlider;
        [SerializeField] Text levelLabel;
        [SerializeField] Text rowNameLabel;
        [SerializeField] Text rewardLabel;
        [SerializeField] Text upgradeCostLabel;

        [Header("Balance")]
        [SerializeField] int level;
        [SerializeField] RewardCurveType rewardCurve = RewardCurveType.LinearByLevel;
        [SerializeField] double baseReward = 1;
        [SerializeField] float rewardGrowth = 1.04f;
        [SerializeField] float baseCycleDuration = 2.5f;
        [FormerlySerializedAs("baseUpgradeCost")]
        [SerializeField] double unlockCost = 2.88;
        [SerializeField] double upgradeBase = 2.88;
        [SerializeField] float upgradeGrowth = 1.149f;

        float progress;
        bool isWorking;
        float lastSliderValue = -1f;
        bool gameplayCacheDirty = true;
        float cachedCycleDuration;
        double cachedReward;
        double cachedUpgradeCost;
        double cachedDisplayedReward;
        bool cachedAutomated;
        bool cachedInstantDisplay;
        string cachedLevelLabel;
        string cachedRowNameLabel;

        public int Level => level;
        public bool IsCampaignGateOpen =>
            rowNumber <= 1 || CampaignManager.Instance == null ||
            CampaignManager.Instance.IsRowUnlockedByCampaign(rowNumber);
        public int RowNumber => rowNumber;
        public bool IsUnlocked => level >= 1;
        public bool IsAutomated => cachedAutomated;
        public float CurrentCycleDuration => GetCachedCycleDuration();
        public double CurrentReward => GetCachedReward();
        public double UpgradeCost => GetCachedUpgradeCost();
        public double DisplayedReward => GetCachedDisplayedReward();
        public float SavedProgress => progress;
        public bool SavedIsWorking => isWorking;

        void OnValidate()
        {
            if (level < 0)
                level = 0;
            if (rowNumber < 1)
                rowNumber = 1;
            IdleUnitEconomy.ClampGrowth(ref rewardGrowth, ref upgradeGrowth);
            InvalidateGameplayCache();
        }

        void Awake()
        {
            if (applyBalanceFromTable)
                ApplyBalanceFromTable();

            EnsureCenterColumnLayout();

            collectButton.onClick.AddListener(OnCollectClicked);
            upgradeButton.onClick.AddListener(OnUpgradeClicked);
            InvalidateGameplayCache();
            RefreshStaticUi();
            RefreshAffordance(GetCurrentMoney());
        }

        void OnEnable()
        {
            if (IdleAutomationManager.Instance != null)
                IdleAutomationManager.Instance.OnAutomationChanged += HandleAutomationChanged;
            if (IdleRowSpeedManager.Instance != null)
                IdleRowSpeedManager.Instance.OnSpeedBonusesChanged += HandleSpeedBonusesChanged;
            if (PlayerLevelManager.Instance != null)
                PlayerLevelManager.Instance.OnLevelChanged += HandleLevelChanged;
            if (IdleUpgradeManager.Instance != null)
                IdleUpgradeManager.Instance.OnUpgradesChanged += HandleUpgradesChanged;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged += HandleMoneyChanged;
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged += HandleCampaignChanged;

            ReportRowLevel();
            InvalidateGameplayCache();
            RefreshStaticUi();
            RefreshAffordance(GetCurrentMoney());
        }

        void OnDisable()
        {
            if (IdleAutomationManager.Instance != null)
                IdleAutomationManager.Instance.OnAutomationChanged -= HandleAutomationChanged;
            if (IdleRowSpeedManager.Instance != null)
                IdleRowSpeedManager.Instance.OnSpeedBonusesChanged -= HandleSpeedBonusesChanged;
            if (PlayerLevelManager.Instance != null)
                PlayerLevelManager.Instance.OnLevelChanged -= HandleLevelChanged;
            if (IdleUpgradeManager.Instance != null)
                IdleUpgradeManager.Instance.OnUpgradesChanged -= HandleUpgradesChanged;
            if (CurrencyManager.Instance != null)
                CurrencyManager.Instance.OnMoneyChanged -= HandleMoneyChanged;
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged -= HandleCampaignChanged;
        }

        void Start()
        {
            ReportRowLevel();
            InvalidateGameplayCache();
            RefreshStaticUi();
            RefreshAffordance(GetCurrentMoney());
        }

        void HandleAutomationChanged() => OnGameplayRulesChanged();
        void HandleSpeedBonusesChanged() => OnGameplayRulesChanged();
        void HandleLevelChanged() => OnGameplayRulesChanged();

        void HandleUpgradesChanged() => OnGameplayRulesChanged();
        void HandleMoneyChanged(double money) => RefreshAffordance(money);
        void HandleCampaignChanged() => OnGameplayRulesChanged();

        void OnGameplayRulesChanged()
        {
            InvalidateGameplayCache();
            RefreshStaticUi();
            RefreshAffordance(GetCurrentMoney());
        }

        static double GetCurrentMoney()
        {
            return CurrencyManager.Instance != null ? CurrencyManager.Instance.Money : 0;
        }

        void ReportRowLevel()
        {
            IdleRowSpeedManager.Instance?.ReportRowLevel(rowNumber, level);
        }

        public void ApplyBalanceFromTable()
        {
            var table = balanceTable != null
                ? balanceTable
                : Resources.Load<IdleGameBalanceTable>("IdleGameBalance");

            if (table == null || !table.TryGetRow(rowNumber, out var entry))
                return;

            rewardCurve = entry.rewardCurve;
            baseReward = entry.baseReward;
            rewardGrowth = entry.rewardGrowth;
            unlockCost = entry.unlockCost;
            upgradeBase = entry.upgradeBase;
            upgradeGrowth = entry.upgradeGrowth;
            baseCycleDuration = entry.baseCycleDuration;
            IdleUnitEconomy.ClampGrowth(ref rewardGrowth, ref upgradeGrowth);
            InvalidateGameplayCache();
        }

        void OnDestroy()
        {
            if (collectButton != null)
                collectButton.onClick.RemoveListener(OnCollectClicked);
            if (upgradeButton != null)
                upgradeButton.onClick.RemoveListener(OnUpgradeClicked);
        }

        public void ApplySaveState(int savedLevel, float savedProgress, bool savedIsWorking)
        {
            level = Mathf.Max(0, savedLevel);
            progress = Mathf.Clamp01(savedProgress);
            isWorking = savedIsWorking && IsUnlocked;

            InvalidateGameplayCache();
            EnsureGameplayCache();

            if (isWorking && cachedInstantDisplay)
                SetProgressBarVisual(1f);
            else
                SetProgressBarVisual(progress);

            ReportRowLevel();
            RefreshStaticUi();
            RefreshAffordance(GetCurrentMoney());
            RefreshCollectButton();
        }

        public double SimulateOfflineSeconds(double elapsedSeconds)
        {
            if (!IsCampaignGateOpen || !IsUnlocked || elapsedSeconds <= 0)
                return 0;

            EnsureGameplayCache();
            var earned = 0d;

            if (cachedAutomated)
            {
                if (!isWorking)
                    isWorking = true;

                earned += AdvanceOfflineCycles(ref elapsedSeconds, continueAfterComplete: true);
            }
            else if (isWorking)
            {
                earned += AdvanceOfflineCycles(ref elapsedSeconds, continueAfterComplete: false);
            }

            if (isWorking && cachedInstantDisplay)
                SetProgressBarVisual(1f);
            else
                SetProgressBarVisual(progress);

            return earned * IdleUnitEconomy.OfflineEarningsMultiplier;
        }

        double AdvanceOfflineCycles(ref double elapsedSeconds, bool continueAfterComplete)
        {
            var earned = 0d;
            var duration = Mathf.Max(GetCachedCycleDuration(), 0.001f);
            var reward = GetCachedReward();

            while (elapsedSeconds > 0 && isWorking)
            {
                var remaining = (1f - progress) * duration;
                if (elapsedSeconds >= remaining)
                {
                    elapsedSeconds -= remaining;
                    earned += reward;

                    if (continueAfterComplete)
                    {
                        progress = 0f;
                        continue;
                    }

                    isWorking = false;
                    progress = 0f;
                    break;
                }

                progress += (float)(elapsedSeconds / duration);
                elapsedSeconds = 0;
            }

            return earned;
        }

        void Update()
        {
            if (!IsCampaignGateOpen || !IsUnlocked)
                return;

            EnsureGameplayCache();

            if (!isWorking && cachedAutomated)
                BeginCycle();

            if (!isWorking)
                return;

            if (cachedInstantDisplay)
            {
                UpdateInstantCycles(Time.deltaTime);
                return;
            }

            if (!AdvanceProgress(Time.deltaTime))
                return;

            CompleteCycle();
        }

        void UpdateInstantCycles(float deltaSeconds)
        {
            SetProgressBarVisual(1f);

            var duration = Mathf.Max(GetCachedCycleDuration(), 0.001f);
            progress += deltaSeconds / duration;

            var cycles = Mathf.FloorToInt(progress);
            if (cycles <= 0)
                return;

            if (cycles > IdleUnitEconomy.MaxCyclesPerFrame)
                cycles = IdleUnitEconomy.MaxCyclesPerFrame;

            progress -= cycles;
            CurrencyManager.Instance?.Add(GetCachedReward() * cycles);

            if (!cachedAutomated)
            {
                isWorking = false;
                progress = 0f;
                SetProgressBarVisual(0f);
                RefreshCollectButton();
            }
        }

        bool AdvanceProgress(float deltaSeconds)
        {
            var duration = Mathf.Max(GetCachedCycleDuration(), 0.001f);
            progress += deltaSeconds / duration;
            SetProgressBarVisual(progress);
            return progress >= 1f;
        }

        void OnCollectClicked()
        {
            if (!IsCampaignGateOpen || !IsUnlocked || isWorking || cachedAutomated)
                return;

            BeginCycle();
        }

        void BeginCycle()
        {
            EnsureGameplayCache();
            isWorking = true;
            progress = 0f;
            SetProgressBarVisual(cachedInstantDisplay ? 1f : 0f);
            RefreshCollectButton();
        }

        void OnUpgradeClicked()
        {
            if (!IsCampaignGateOpen)
                return;

            if (CurrencyManager.Instance == null || !CurrencyManager.Instance.TrySpend(GetCachedUpgradeCost()))
                return;

            level++;
            if (isWorking && !IsUnlocked)
            {
                isWorking = false;
                progress = 0f;
                SetProgressBarVisual(0f);
            }

            ReportRowLevel();
            InvalidateGameplayCache();
            RefreshStaticUi();
            RefreshAffordance(CurrencyManager.Instance.Money);
            RefreshCollectButton();
        }

        void CompleteCycle()
        {
            isWorking = false;
            progress = 0f;
            SetProgressBarVisual(0f);
            CurrencyManager.Instance?.Add(GetCachedReward());
            RefreshCollectButton();
        }

        void InvalidateGameplayCache()
        {
            gameplayCacheDirty = true;
        }

        void EnsureGameplayCache()
        {
            if (!gameplayCacheDirty)
                return;

            gameplayCacheDirty = false;

            cachedAutomated = IdleAutomationManager.Instance != null &&
                              IdleAutomationManager.Instance.IsAutomated(rowNumber);

            var globalHalvings = IdleRowSpeedManager.Instance != null
                ? IdleRowSpeedManager.Instance.GetGlobalHalvingCount()
                : 0;

            cachedCycleDuration = IdleUnitEconomy.CycleDurationAtLevel(
                baseCycleDuration,
                Mathf.Max(1, level),
                globalHalvings);

            cachedInstantDisplay = IsUnlocked &&
                                   cachedCycleDuration < IdleUnitEconomy.MinVisualCycleDuration;

            var multiplier = PlayerLevelManager.Instance != null
                ? PlayerLevelManager.Instance.EarningsMultiplier
                : 1d;

            var upgradeMultiplier = IdleUpgradeManager.Instance != null
                ? IdleUpgradeManager.Instance.GetIncomeMultiplierForRow(rowNumber)
                : 1d;

            cachedReward = IdleUnitEconomy.RewardAtLevel(rewardCurve, baseReward, rewardGrowth, level) *
                           multiplier * upgradeMultiplier;
            cachedDisplayedReward = IsUnlocked
                ? cachedReward
                : IdleUnitEconomy.RewardAtLevel(rewardCurve, baseReward, rewardGrowth, 1) *
                  multiplier * upgradeMultiplier;
            cachedUpgradeCost = IdleUnitEconomy.UpgradeCostForLevel(unlockCost, upgradeBase, upgradeGrowth, level);
        }

        float GetCachedCycleDuration()
        {
            EnsureGameplayCache();
            return cachedCycleDuration;
        }

        double GetCachedReward()
        {
            EnsureGameplayCache();
            return cachedReward;
        }

        double GetCachedUpgradeCost()
        {
            EnsureGameplayCache();
            return cachedUpgradeCost;
        }

        double GetCachedDisplayedReward()
        {
            EnsureGameplayCache();
            return cachedDisplayedReward;
        }

        void RefreshStaticUi()
        {
            EnsureGameplayCache();
            EnsureCenterColumnLayout();

            var rowName = IdleRowDisplayNames.Get(rowNumber);
            if (rowNameLabel != null)
            {
                if (cachedRowNameLabel != rowName)
                {
                    cachedRowNameLabel = rowName;
                    rowNameLabel.text = rowName;
                }

                rowNameLabel.color = IsCampaignGateOpen
                    ? new Color(0.82f, 0.87f, 0.95f, 1f)
                    : new Color(0.62f, 0.66f, 0.74f, 1f);
            }

            if (rewardLabel != null)
            {
                if (IsCampaignGateOpen)
                {
                    rewardLabel.fontSize = 28;
                    rewardLabel.fontStyle = FontStyle.Bold;
                    rewardLabel.color = IncomeBarTextColor;
                    rewardLabel.text = "+" + NumberFormatUtility.Format(cachedDisplayedReward);
                }
                else
                {
                    rewardLabel.fontSize = 16;
                    rewardLabel.fontStyle = FontStyle.Normal;
                    rewardLabel.color = new Color(0.78f, 0.82f, 0.9f, 1f);
                    rewardLabel.text = GetCampaignLockHint();
                }
            }

            if (upgradeCostLabel != null)
            {
                upgradeCostLabel.text = IsCampaignGateOpen
                    ? NumberFormatUtility.Format(cachedUpgradeCost)
                    : "🔒";
            }

            RefreshCollectButton();
        }

        static readonly Color IncomeBarTextColor = new(1f, 0.9f, 0.38f, 1f);

        string GetCampaignLockHint()
        {
            var required = CampaignManager.Instance != null
                ? CampaignManager.Instance.GetRequiredCampaignStageForRow(rowNumber)
                : CampaignCatalog.GetCampaignUnlockStageForRow(rowNumber);

            if (CampaignCatalog.TryGetBoss(required, out var boss))
                return "Sv " + required + "\n" + boss.bossName;

            return "Sv " + required;
        }

        void EnsureCenterColumnLayout()
        {
            var center = transform.Find("CenterColumn");
            if (center == null)
                return;

            var createdRowName = false;

            if (rowNameLabel == null)
            {
                var existing = center.Find("RowNameText");
                if (existing != null)
                    rowNameLabel = existing.GetComponent<Text>();
            }

            if (rowNameLabel == null)
            {
                var font = rewardLabel != null ? rewardLabel.font : null;
                rowNameLabel = CreateCenterText(center, "RowNameText", 20, font);
                createdRowName = true;
            }

            if (createdRowName)
                ApplyCenterTextRect(rowNameLabel, 0.54f, 1f);

            if (progressSlider != null)
                EnsureRewardLabelOnProgressBar();
        }

        void EnsureRewardLabelOnProgressBar()
        {
            if (rewardLabel == null || progressSlider == null)
                return;

            var rewardRect = rewardLabel.rectTransform;
            var barTransform = progressSlider.transform;
            if (rewardRect.parent != barTransform)
            {
                rewardRect.SetParent(barTransform, false);
                StretchRect(rewardRect);
                rewardLabel.alignment = TextAnchor.MiddleCenter;
                rewardLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
                rewardLabel.verticalOverflow = VerticalWrapMode.Truncate;
                rewardLabel.raycastTarget = false;
            }

            rewardRect.SetAsLastSibling();
        }

        static void StretchRect(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        static Text CreateCenterText(Transform center, string name, int fontSize, Font font)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(center, false);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.color = new Color(0.82f, 0.87f, 0.95f, 1f);
            return text;
        }

        static void ApplyCenterTextRect(Text text, float minY, float maxY)
        {
            if (text == null)
                return;

            var rect = text.rectTransform;
            rect.anchorMin = new Vector2(0f, minY);
            rect.anchorMax = new Vector2(1f, maxY);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
        }

        void RefreshAffordance(double money)
        {
            if (upgradeButton == null)
                return;

            EnsureGameplayCache();
            upgradeButton.interactable = IsCampaignGateOpen && money >= cachedUpgradeCost;
        }

        void SetProgressBarVisual(float value)
        {
            if (progressSlider == null)
                return;

            var clamped = Mathf.Clamp01(value);
            if (Mathf.Approximately(lastSliderValue, clamped))
                return;

            lastSliderValue = clamped;
            progressSlider.value = clamped;
        }

        void RefreshCollectButton()
        {
            if (collectButton == null)
                return;

            EnsureGameplayCache();

            string label;
            if (!IsCampaignGateOpen)
                label = "🔒";
            else if (cachedAutomated && IsUnlocked)
                label = "Sv\n" + level + " ⚙";
            else
                label = "Sv\n" + level;

            if (levelLabel != null && cachedLevelLabel != label)
            {
                cachedLevelLabel = label;
                levelLabel.text = label;
            }

            var canCollect = IsCampaignGateOpen && IsUnlocked && !isWorking;
            if (cachedAutomated && IsUnlocked)
            {
                if (collectButton.interactable)
                    collectButton.interactable = false;
                return;
            }

            if (collectButton.interactable != canCollect)
                collectButton.interactable = canCollect;
        }
    }
}
