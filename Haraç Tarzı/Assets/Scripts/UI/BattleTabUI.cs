using IdleGame.Army;
using IdleGame.Battle;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class BattleTabUI : MonoBehaviour
    {
        [SerializeField] Text resourcesLabel;
        [SerializeField] Text stageTitleLabel;
        [SerializeField] Text stageSubtitleLabel;
        [SerializeField] Text enemyStatsLabel;
        [SerializeField] Text playerHpLabel;
        [SerializeField] Text enemyHpLabel;
        [SerializeField] Slider playerHpSlider;
        [SerializeField] Slider enemyHpSlider;
        [SerializeField] Text statusLabel;
        [SerializeField] Button prevStageButton;
        [SerializeField] Button nextStageButton;
        [SerializeField] Button fightButton;
        [SerializeField] Text fightButtonLabel;

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();
            WireFromHierarchy();

            if (prevStageButton != null)
                prevStageButton.onClick.AddListener(OnPrevStage);
            if (nextStageButton != null)
                nextStageButton.onClick.AddListener(OnNextStage);
            if (fightButton != null)
                fightButton.onClick.AddListener(OnFightClicked);

            RefreshStageInfo();
        }

        float resourcesRefreshTimer;

        void OnEnable()
        {
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged += RefreshStageInfo;
            if (BattleManager.Instance != null)
            {
                BattleManager.Instance.OnBattleTick += HandleBattleTick;
                BattleManager.Instance.OnBattleEnded += HandleBattleEnded;
            }

            if (BattleResourcesManager.Instance != null)
                BattleResourcesManager.Instance.OnResourcesChanged += RefreshStageInfo;

            if (ArmyRosterManager.Instance != null)
                ArmyRosterManager.Instance.OnRosterChanged += RefreshStageInfo;

            RefreshStageInfo();
        }

        void OnDisable()
        {
            if (CampaignManager.Instance != null)
                CampaignManager.Instance.OnCampaignChanged -= RefreshStageInfo;
            if (BattleManager.Instance != null)
            {
                BattleManager.Instance.OnBattleTick -= HandleBattleTick;
                BattleManager.Instance.OnBattleEnded -= HandleBattleEnded;
            }

            if (BattleResourcesManager.Instance != null)
                BattleResourcesManager.Instance.OnResourcesChanged -= RefreshStageInfo;

            if (ArmyRosterManager.Instance != null)
                ArmyRosterManager.Instance.OnRosterChanged -= RefreshStageInfo;
        }

        void Update()
        {
            if (!isActiveAndEnabled)
                return;

            resourcesRefreshTimer += Time.unscaledDeltaTime;
            if (resourcesRefreshTimer < 1f)
                return;

            resourcesRefreshTimer = 0f;
            RefreshResourcesLabel();
        }

        void OnDestroy()
        {
            if (prevStageButton != null)
                prevStageButton.onClick.RemoveListener(OnPrevStage);
            if (nextStageButton != null)
                nextStageButton.onClick.RemoveListener(OnNextStage);
            if (fightButton != null)
                fightButton.onClick.RemoveListener(OnFightClicked);
        }

        public void BuildNow()
        {
            if (transform.Find("Body") != null)
            {
                WireFromHierarchy();
                EnsureResourcesLabelExists();
                RefreshStageInfo();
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

            resourcesLabel = CreateLine(body.transform, "ResourcesLabel", 19, FontStyle.Normal, AutomationUIStyles.Subtitle, 36f);
            stageTitleLabel = CreateLine(body.transform, "StageTitle", 28, FontStyle.Bold, AutomationUIStyles.Gold, 40f);
            stageSubtitleLabel = CreateLine(body.transform, "StageSubtitle", 20, FontStyle.Normal, AutomationUIStyles.Subtitle, 32f);
            enemyStatsLabel = CreateLine(body.transform, "EnemyStats", 18, FontStyle.Normal, Color.white, 72f);

            playerHpLabel = CreateLine(body.transform, "PlayerHpLabel", 18, FontStyle.Normal, Color.white, 28f);
            playerHpSlider = CreateHpBar(body.transform, "PlayerHpBar");
            enemyHpLabel = CreateLine(body.transform, "EnemyHpLabel", 18, FontStyle.Normal, Color.white, 28f);
            enemyHpSlider = CreateHpBar(body.transform, "EnemyHpBar");

            statusLabel = CreateLine(body.transform, "Status", 17, FontStyle.Italic, AutomationUIStyles.Subtitle, 80f);
            statusLabel.alignment = TextAnchor.UpperLeft;

            var navRow = new GameObject("NavRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            navRow.transform.SetParent(body.transform, false);
            navRow.GetComponent<LayoutElement>().preferredHeight = 48f;
            var hlg = navRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            prevStageButton = CreateNavButton(navRow.transform, "PrevButton", "◀");
            nextStageButton = CreateNavButton(navRow.transform, "NextButton", "▶");
            fightButton = CreateActionButton(body.transform, "FightButton", "Savaş", out fightButtonLabel);

            WireFromHierarchy();
            EnsureResourcesLabelExists();
            RefreshStageInfo();
        }

        static Text CreateLine(Transform parent, string name, int size, FontStyle style, Color color, float height)
        {
            var text = AutomationUIStyles.CreateText(parent, name, size, TextAnchor.MiddleLeft, color, style);
            text.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
            return text;
        }

        static Slider CreateHpBar(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Slider), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = 28f;
            var slider = go.GetComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.interactable = false;

            var bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(go.transform, false);
            AutomationUIStyles.Stretch(bg.GetComponent<RectTransform>());
            AutomationUIStyles.SetupImage(bg.GetComponent<Image>(), AutomationUIStyles.ScrollBg);

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            AutomationUIStyles.Stretch(fillArea.GetComponent<RectTransform>());

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            AutomationUIStyles.Stretch(fill.GetComponent<RectTransform>());
            var fillImage = fill.GetComponent<Image>();
            AutomationUIStyles.SetupImage(fillImage, AutomationUIStyles.BuyReady);

            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.targetGraphic = fillImage;
            return slider;
        }

        static Button CreateNavButton(Transform parent, string name, string label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            AutomationUIStyles.SetupImage(image, AutomationUIStyles.OpenBtn);
            var button = AutomationUIStyles.SetupButton(go, AutomationUIStyles.OpenBtn, AutomationUIStyles.OpenBtn * 1.1f);
            var text = AutomationUIStyles.CreateText(go.transform, "Label", 22, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(text.GetComponent<RectTransform>());
            text.text = label;
            return button;
        }

        static Button CreateActionButton(Transform parent, string name, string label, out Text labelText)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = 52f;
            var image = go.GetComponent<Image>();
            AutomationUIStyles.SetupImage(image, AutomationUIStyles.BuyReady);
            var button = AutomationUIStyles.SetupButton(go, AutomationUIStyles.BuyReady, AutomationUIStyles.BuyReady * 1.08f);
            labelText = AutomationUIStyles.CreateText(go.transform, "Label", 24, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(labelText.GetComponent<RectTransform>());
            labelText.text = label;
            return button;
        }

        void EnsureResourcesLabelExists()
        {
            if (resourcesLabel != null)
                return;

            var body = transform.Find("Body");
            if (body == null)
                return;

            var existing = body.Find("ResourcesLabel");
            if (existing != null)
            {
                resourcesLabel = existing.GetComponent<Text>();
                return;
            }

            var go = AutomationUIStyles.CreateText(body, "ResourcesLabel", 19, TextAnchor.MiddleLeft,
                AutomationUIStyles.Subtitle, FontStyle.Normal);
            go.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;
            go.transform.SetSiblingIndex(0);
            resourcesLabel = go;
        }

        void WireFromHierarchy()
        {
            var body = transform.Find("Body");
            if (body == null)
                return;

            resourcesLabel ??= body.Find("ResourcesLabel")?.GetComponent<Text>();
            stageTitleLabel ??= body.Find("StageTitle")?.GetComponent<Text>();
            stageSubtitleLabel ??= body.Find("StageSubtitle")?.GetComponent<Text>();
            enemyStatsLabel ??= body.Find("EnemyStats")?.GetComponent<Text>();
            playerHpLabel ??= body.Find("PlayerHpLabel")?.GetComponent<Text>();
            enemyHpLabel ??= body.Find("EnemyHpLabel")?.GetComponent<Text>();
            playerHpSlider ??= body.Find("PlayerHpBar")?.GetComponent<Slider>();
            enemyHpSlider ??= body.Find("EnemyHpBar")?.GetComponent<Slider>();
            statusLabel ??= body.Find("Status")?.GetComponent<Text>();
            prevStageButton ??= body.Find("NavRow/PrevButton")?.GetComponent<Button>();
            nextStageButton ??= body.Find("NavRow/NextButton")?.GetComponent<Button>();
            fightButton ??= body.Find("FightButton")?.GetComponent<Button>();
            fightButtonLabel ??= body.Find("FightButton/Label")?.GetComponent<Text>();
        }

        void OnPrevStage()
        {
            var campaign = CampaignManager.Instance;
            if (campaign == null || BattleManager.Instance != null && BattleManager.Instance.IsBattleRunning)
                return;

            campaign.SelectedStage = Mathf.Max(1, campaign.SelectedStage - 1);
            IdleGameSaveManager.Instance?.SaveToDisk();
            RefreshStageInfo();
        }

        void OnNextStage()
        {
            var campaign = CampaignManager.Instance;
            if (campaign == null || BattleManager.Instance != null && BattleManager.Instance.IsBattleRunning)
                return;

            campaign.SelectedStage = Mathf.Min(campaign.NextStage, campaign.SelectedStage + 1);
            IdleGameSaveManager.Instance?.SaveToDisk();
            RefreshStageInfo();
        }

        void OnFightClicked()
        {
            var campaign = CampaignManager.Instance;
            var battle = BattleManager.Instance;
            if (campaign == null || battle == null)
                return;

            if (battle.IsBattleRunning)
            {
                battle.StopBattle();
                if (statusLabel != null)
                    statusLabel.text = "Savaş durduruldu.";
                RefreshFightButton();
                return;
            }

            var stage = campaign.SelectedStage;
            if (BattleResourcesManager.Instance != null &&
                !BattleResourcesManager.Instance.CanStartBattle(stage, out var blockReason))
            {
                if (statusLabel != null)
                    statusLabel.text = blockReason;
                RefreshFightButton();
                return;
            }

            if (!battle.TryStartBattle(stage))
            {
                if (statusLabel != null)
                    statusLabel.text = campaign.IsStageUnlocked(stage)
                        ? "Savaş başlatılamadı."
                        : "Bu aşamaya henüz ulaşılamıyor.";
                return;
            }

            ResetHpBarsToFull();
            if (statusLabel != null)
                statusLabel.text = "Savaş başladı…";
            RefreshFightButton();
        }

        void HandleBattleTick(BattleTickResult tick, BattleFighterState player, BattleFighterState enemy)
        {
            SetHpBar(playerHpSlider, playerHpLabel, "Ordu", player);
            SetHpBar(enemyHpSlider, enemyHpLabel, "Düşman", enemy);

            if (statusLabel == null)
                return;

            statusLabel.text = BattleCombatEngine.FormatTickStatusLine(tick);
        }

        void HandleBattleEnded(bool playerWon, int stage, double gold, int unlockedRow, int itemCards)
        {
            ResetHpBarsToFull();

            if (statusLabel != null)
            {
                if (playerWon)
                {
                    var msg = $"Aşama {stage} geçildi! +{NumberFormatUtility.Format(gold)} altın";
                    if (itemCards > 0)
                        msg += $" · +{itemCards} eşya kartı";
                    if (unlockedRow > 0)
                        msg += $" · {IdleRowDisplayNames.Get(unlockedRow)} açıldı!";
                    statusLabel.text = msg;
                }
                else
                {
                    var lives = BattleResourcesManager.Instance != null
                        ? BattleResourcesManager.Instance.Lives
                        : -1;
                    statusLabel.text = lives >= 0
                        ? $"Aşama {stage} kaybedildi. 1 can gitti — kalan: {lives}/5."
                        : $"Aşama {stage} kaybedildi. Ordunu güçlendir.";
                }
            }

            RefreshStageInfo();
        }

        void RefreshStageInfo()
        {
            var campaign = CampaignManager.Instance;
            if (campaign == null)
                return;

            var stage = campaign.SelectedStage;
            var info = CampaignCatalog.GetStage(stage);
            var playerStats = ArmyRosterManager.Instance != null
                ? ArmyRosterManager.Instance.GetTotalArmyStats()
                : default;

            if (stageTitleLabel != null)
            {
                stageTitleLabel.text = info.isBoss
                    ? $"★ BOSS — Aşama {stage}"
                    : $"Aşama {stage}";
            }

            if (stageSubtitleLabel != null)
            {
                var rewardLine = "Ödül: " + NumberFormatUtility.Format(info.goldReward) + " altın";
                if (campaign.IsStageUnlocked(stage) && !campaign.IsClearedStage(stage))
                    rewardLine += " · İlk geçiş: " + CardCurrencyEconomy.GetItemCardDropPreviewText();

                stageSubtitleLabel.text = info.isBoss
                    ? info.displayName + "  ·  " + rewardLine
                    : info.displayName + "  ·  " + rewardLine;
            }

            if (enemyStatsLabel != null)
                enemyStatsLabel.text = FormatEnemyStatsLine(info.enemyStats);

            if (playerHpLabel != null && !(BattleManager.Instance?.IsBattleRunning ?? false))
            {
                playerHpLabel.text =
                    $"Ordu — Can {NumberFormatUtility.Format(playerStats.health)} · " +
                    $"DPS {NumberFormatUtility.Format(playerStats.dps)}";
            }

            if (prevStageButton != null)
                prevStageButton.interactable = stage > 1 && !(BattleManager.Instance?.IsBattleRunning ?? false);

            if (nextStageButton != null)
                nextStageButton.interactable =
                    stage < campaign.NextStage && !(BattleManager.Instance?.IsBattleRunning ?? false);

            RefreshResourcesLabel();
            RefreshFightButton();
        }

        void RefreshResourcesLabel()
        {
            if (resourcesLabel == null)
                return;

            var resources = BattleResourcesManager.Instance;
            if (resources == null)
            {
                resourcesLabel.text = string.Empty;
                return;
            }

            var campaign = CampaignManager.Instance;
            var stage = campaign != null ? campaign.SelectedStage : 1;
            var needsEnergy = BattleResourcesManager.RequiresEnergyForStage(stage);

            var line = $"❤ Can {resources.Lives}/{BattleResourcesManager.MaxLives}";
            var nextLife = resources.GetTimeUntilNextLife();
            if (nextLife != null)
                line += " · Sonraki: " + BattleResourcesManager.FormatShortDuration(nextLife.Value);

            line += $"   ⚡ Enerji {resources.Energy}/{BattleResourcesManager.MaxEnergy}";
            if (needsEnergy)
                line += " (bu aşama 1 enerji)";
            else
                line += " · Yenileme gece 12";

            if (resources.Energy <= 0)
                line += " · " + BattleResourcesManager.FormatShortDuration(resources.GetTimeUntilMidnightLocal());

            resourcesLabel.text = line;
        }

        void RefreshFightButton()
        {
            if (fightButton == null)
                return;

            var battle = BattleManager.Instance;
            var campaign = CampaignManager.Instance;
            var running = battle != null && battle.IsBattleRunning;
            var stage = campaign != null ? campaign.SelectedStage : 1;
            var unlocked = campaign != null && campaign.IsStageUnlocked(stage);
            var canFight = unlocked &&
                           (BattleResourcesManager.Instance == null ||
                            BattleResourcesManager.Instance.CanStartBattle(stage, out _));

            fightButton.interactable = running || canFight;
            if (fightButtonLabel != null)
                fightButtonLabel.text = running ? "Durdur" : "Savaş";
        }

        void ResetHpBarsToFull()
        {
            if (playerHpSlider != null)
                playerHpSlider.value = 1f;
            if (enemyHpSlider != null)
                enemyHpSlider.value = 1f;
        }

        static void SetHpBar(Slider slider, Text label, string prefix, BattleFighterState fighter)
        {
            if (slider != null && fighter.maxHealth > 0d)
                slider.value = (float)(fighter.currentHealth / fighter.maxHealth);

            if (label != null)
            {
                label.text = $"{prefix}: {NumberFormatUtility.Format(fighter.currentHealth)} / " +
                             NumberFormatUtility.Format(fighter.maxHealth);
            }
        }

        static string FormatEnemyStatsLine(ArmyCombatStats stats)
        {
            var line =
                $"Can {NumberFormatUtility.Format(stats.health)} · " +
                $"DPS {NumberFormatUtility.Format(stats.dps)} · " +
                $"Zırh {NumberFormatUtility.Format(stats.armor)}";

            if (stats.critChance > 0.001f)
            {
                line += " · Krit " + ArmyStatsFormatter.FormatPercent(stats.critChance) +
                        " (+" + ArmyStatsFormatter.FormatPercent(stats.critDamageBonus) + ")";
            }

            if (stats.healChance > 0.001f)
            {
                line += " · İyileşme " + ArmyStatsFormatter.FormatPercent(stats.healChance) +
                        " +" + NumberFormatUtility.Format(stats.healAmount);
            }

            return line;
        }
    }
}
